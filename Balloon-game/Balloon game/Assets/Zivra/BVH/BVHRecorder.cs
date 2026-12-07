using QSD_Client_plugin.Models;
using QSD_Client_plugin.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif
using Quaternion = UnityEngine.Quaternion;

public class BVHRecorder : MonoBehaviour
{
    [Header("Recorder Settings")]
    [Tooltip("The bone rotations will be recorded this many times per second.")]
    public float frameRate = 60.0f;

    [Header("Local Storage Settings")]
    [Tooltip("Save a copy of the BVH file locally?")]
    public bool saveLocalCopy = true;
    [Tooltip("Name prefix for the file.")]
    public string fileNamePrefix = "QuestSession_";
    [Tooltip("Folder path for Editor recording (PC). Ignored on Quest.")]
    public string editorSavePath = @"C:\bvh";

    [Header("Advanced Settings")]
    [Tooltip("When this option is enabled, only humanoid bones will be targeted.")]
    public bool enforceHumanoidBones = false;
    [Tooltip("Rename humanoid bones to standard bone names.")]
    public bool renameBones = false;
    [Tooltip("Catch up on dropped frames.")]
    public bool catchUp = true;

    [Header("Motion Target")]
    [Tooltip("Avatar for motion capture.")]
    public Animator targetAvatar = null;
    [Tooltip("Root bone (usually hips).")]
    public Transform rootBone = null;
    [Tooltip("List of bones to record.")]
    public List<Transform> bones;

    [Header("Informational")]
    [Tooltip("Current frame count.")]
    public int frameNumber = 0;
    public bool isRecording = false;

    [Header("Debug Auto-Save")]
    [Tooltip("Enable auto-saving every few seconds to test file writing.")]
    public bool debugAutoSave = true;
    [Tooltip("Interval in seconds between auto-saves.")]
    public float autoSaveInterval = 1.0f;
    private float nextSaveTime = 0f;

    [Header("Recorder Settings")]
    [Tooltip("Delay in seconds before capturing motion to avoid initial T-Pose.")]
    public float startRecordingDelay = 0.5f; // 0.5 seconds wait
    private float recordingStartTime = 0f;

    //[header("scale settings")]
    //[tooltip("global scale multiplier. set to 0.01 to divide by 100.")]
    //public float globalscale = 1.0f;

    private Vector3 basePosition;
    private Vector3 offsetScale;
    private bool lowPrecision = false;
    private SkelTree skel = null;
    private List<SkelTree> boneOrder = null;
    private string hierarchy;
    private float lastFrame;
    private bool first = false;
    private List<string> frames = null;
    private Dictionary<Transform, string> boneMap;
    private bool hasSaved = false; // Prevents double saving
    // --- INCREMENTAL SAVE VARIABLES ---
    private string currentFilePath = ""; // Stores the path of the current session file
    private int savedFrameCount = 0;     // How many frames have we written so far?
    private long framesHeaderPosition = -1; // Byte position of the frame count in the file

    class SkelTree
    {
        public String name;
        public Transform transform;
        public List<SkelTree> children;

        public SkelTree(Transform bone, Dictionary<Transform, string> boneMap)
        {
            name = bone.gameObject.name;
            if (boneMap != null)
            {
                if (boneMap.ContainsKey(bone))
                {
                    name = boneMap[bone];
                }
                else if (boneMap.ContainsValue(name))
                {
                    name = name + "_";
                }
            }
            transform = bone;
            children = new List<SkelTree>();
        }
    }

    public BvhService bvhService;
    public ZivraClient zivraClient;
    public int exerciseId;

    public async Task InitializeRecording()
    {
        Debug.Log("=== Starting BVH Recording Initialization ===");

        if (bones == null || bones.Count == 0)
        {
            Debug.Log("Getting bones...");
            getBones();
            Debug.Log($"Found {bones.Count} bones");
        }

        Debug.Log("Building skeleton...");
        buildSkeleton();

        Debug.Log("Generating hierarchy...");
        genHierarchy();

        // Check for NaN in hierarchy
        if (hierarchy.Contains("NaN"))
        {
            Debug.LogError("WARNING: Hierarchy contains NaN values!");
        }

        bvhService = new BvhService();
        if (zivraClient != null)
        {
            await EnsureWebSocketConnectionAsync();
            bvhService.webSocketClient = zivraClient._webSocketClient;
            float frameTime = 1f / frameRate;
            Debug.Log($"Sending hierarchy to server. FrameTime: {frameTime}, ExerciseId: {exerciseId}");
            await bvhService.SendHierarchyToServer(hierarchy, frameTime, exerciseId, zivraClient.JwtToken);
        }

        recordingStartTime = Time.time + startRecordingDelay;

        isRecording = true;
        hasSaved = false;
        Debug.Log("=== BVH Recording Initialization Complete ===");
    }

    private async void Start()
    {
        // --- ADDED: Request Android permissions explicitly at launch ---
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
        {
            Debug.Log("[BVH] Requesting External Storage Write Permission...");
            Permission.RequestUserPermission(Permission.ExternalStorageWrite);
        }
#endif

        // Optional: Initialize automatically for testing without pressing buttons
        await InitializeRecording();
        nextSaveTime = Time.time + autoSaveInterval;
    }

    void Update()
    {
        // Only run if recording is initialized and active
        if (isRecording)
        {
            if (Time.time < recordingStartTime)
            {
                // We update lastFrame to ensure we don't capture a huge jump once we start
                lastFrame = Time.time;
                return;
            }
            // 1. Capture the motion (calls your existing logic)
            Record();

            // 2. Check if it's time to auto-save (Debug feature)
            if (debugAutoSave && Time.time > nextSaveTime)
            {
                Debug.Log($"[BVH] Auto-save triggered at {Time.time}");
                SaveBvhToDisk();
                nextSaveTime = Time.time + autoSaveInterval;
            }
        }
    }

    public void Record()
    {
        // Safety check: do not record if not initialized
        if (!isRecording || frames == null || hierarchy == "")
        {
            return;
        }

        if (first || lastFrame + 1f / frameRate <= Time.time)
        {
            if (catchUp)
            {
                lastFrame = lastFrame + 1f / frameRate;
            }
            else
            {
                lastFrame = Time.time;
            }
            captureFrame();
            first = false;
        }
    }

    /// <summary>
    /// Stops recording and triggers the file save.
    /// Can be called manually or automatically via OnDestroy.
    /// </summary>
    public void StopAndSaveRecording()
    {
        if (hasSaved) return; // Prevent double saving

        isRecording = false;

        if (saveLocalCopy)
        {
            SaveBvhToDisk();
        }
        hasSaved = true;
    }

    private void SaveBvhToDisk()
    {
        if (frames == null || frames.Count == 0) return;

        // 1. Determine file path (only once per session)
        if (string.IsNullOrEmpty(currentFilePath))
        {
            // Timestamp format: Day-Month-Year-Hour-Minute-Second
            string timestamp = DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss");
            string filename = $"{fileNamePrefix}{timestamp}.bvh";
            string directoryPath;

#if UNITY_EDITOR
            directoryPath = editorSavePath;
#else
            directoryPath = "/sdcard/Download";
#endif
            // Ensure directory exists
            if (!Directory.Exists(directoryPath) && directoryPath != "/sdcard/Download")
            {
                Directory.CreateDirectory(directoryPath);
            }

            currentFilePath = Path.Combine(directoryPath, filename);
            savedFrameCount = 0;
        }

        try
        {
            // Open FileStream with ReadWrite access to allow seeking (moving cursor)
            using (FileStream fs = new FileStream(currentFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read))
            using (StreamWriter writer = new StreamWriter(fs))
            {
                // --- PART A: INITIALIZE FILE (First Write) ---
                if (savedFrameCount == 0)
                {
                    // Write Hierarchy
                    writer.Write(hierarchy);

                    // Ensure newline after hierarchy if missing
                    if (!hierarchy.EndsWith("\n")) writer.WriteLine();

                    writer.WriteLine("MOTION");

                    // Write "Frames: " label
                    writer.Write("Frames: ");

                    // CRITICAL: Flush buffer to disk to get the exact byte position
                    writer.Flush();

                    // Save the byte position where the number starts
                    framesHeaderPosition = fs.Position;

                    // Write a placeholder (8 digits of zeros)
                    // We use 8 digits to reserve enough space for the number to grow
                    writer.WriteLine("00000000");

                    // Write Frame Time
                    float frameTime = 1.0f / frameRate;
                    writer.WriteLine($"Frame Time: {frameTime.ToString("F6", CultureInfo.InvariantCulture)}");

                    // CRITICAL: Flush again to ensure the header is fully written before we add data
                    writer.Flush();
                }

                // --- PART B: UPDATE FRAME COUNT (Overwrite the zeros) ---
                if (framesHeaderPosition != -1)
                {
                    // CRITICAL: Flush any pending data before moving the cursor
                    writer.Flush();

                    // Jump back to the "Frames: " value position
                    fs.Seek(framesHeaderPosition, SeekOrigin.Begin);

                    // Format the current frame count to exactly 8 digits (padding with zeros)
                    // Example: "3925" becomes "00003925"
                    string countStr = frames.Count.ToString().PadLeft(8, '0');

                    // Overwrite the old value
                    writer.Write(countStr);

                    // CRITICAL: Flush immediately to apply the change to the header
                    writer.Flush();
                }

                // --- PART C: APPEND NEW FRAMES (Add to end) ---

                // Jump to the absolute end of the file
                fs.Seek(0, SeekOrigin.End);

                // Write only the new frames since the last save
                for (int i = savedFrameCount; i < frames.Count; i++)
                {
                    writer.Write(frames[i]);
                }

                // Final flush to ensure data is safe
                writer.Flush();

                // Update internal counter
                int newFramesWritten = frames.Count - savedFrameCount;
                savedFrameCount = frames.Count;

                Debug.Log($"[BVH] Header updated to {frames.Count} frames. Appended {newFramesWritten} new lines.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[BVH] Write Error: {e.Message}");
            currentFilePath = ""; // Reset path on error to force new file creation
        }
    }

    // Automatically saves when the game stops or object is destroyed
    private void OnDestroy()
    {
        if (isRecording && !hasSaved)
        {
            Debug.Log("[BVH] OnDestroy triggered: Saving recording...");
            StopAndSaveRecording();
        }
    }

    // ... STATIC HELPERS AND MATH FUNCTIONS BELOW ...

    public static void populateBoneMap(out Dictionary<Transform, string> boneMap, Animator targetAvatar)
    {
        if (!targetAvatar.avatar.isHuman)
        {
            throw new InvalidOperationException("Enforce humanoid bones and rename bones can only be used with humanoid avatars.");
        }

        Dictionary<string, int> usedNames = new Dictionary<string, int>();
        RuntimeAnimatorController rac = targetAvatar.runtimeAnimatorController;
        targetAvatar.runtimeAnimatorController = null;
        boneMap = new Dictionary<Transform, string>();
        HumanBodyBones[] bones = (HumanBodyBones[])Enum.GetValues(typeof(HumanBodyBones));
        foreach (HumanBodyBones bone in bones)
        {
            if (bone < 0 || bone >= HumanBodyBones.LastBone)
            {
                continue;
            }
            Transform bodyBone = targetAvatar.GetBoneTransform(bone);
            if (bodyBone != null && bone != HumanBodyBones.LastBone)
            {
                if (usedNames.ContainsKey(bone.ToString()))
                {
                    throw new InvalidOperationException("Multiple bones were assigned to the same standard bone name.");
                }
                else
                {
                    boneMap.Add(bodyBone, bone.ToString());
                    usedNames.Add(bone.ToString(), 1);
                }
            }
        }
        targetAvatar.runtimeAnimatorController = rac;
    }

    public static Transform getRootBone(Animator avatar, List<Transform> bones)
    {
        List<Component> meshes = new List<Component>(avatar.GetComponents<SkinnedMeshRenderer>());
        meshes.AddRange(avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true));

        Transform root = null;
        if (bones == null)
        {
            foreach (SkinnedMeshRenderer smr in meshes)
            {
                if (root == null && smr.bones.Length > 0)
                {
                    root = smr.bones[0];
                }
                foreach (Transform bone in smr.bones)
                {
                    if (root.IsChildOf(bone) && bone != root)
                    {
                        root = bone;
                    }
                }
            }
        }
        else
        {
            foreach (Transform bone in bones)
            {
                if (root == null)
                {
                    root = bone;
                }
                if (root.IsChildOf(bone) && bone != root)
                {
                    root = bone;
                }
            }
        }
        if (root != null && (root.name.Contains("Wrist") || root.name.Contains("Hand")))
        {
            root = root.parent.parent.parent;
        }
        return root;
    }

    private void getTargetAvatar()
    {
        if (targetAvatar == null)
        {
            targetAvatar = GetComponent<Animator>();
        }
        if (targetAvatar == null)
        {
            throw new InvalidOperationException("No target avatar set.");
        }
    }

    public void getBones()
    {
        getTargetAvatar();

        if (enforceHumanoidBones)
        {
            populateBoneMap(out boneMap, targetAvatar);
        }

        List<Component> meshes = new List<Component>(targetAvatar.GetComponents<SkinnedMeshRenderer>());
        meshes.AddRange(targetAvatar.GetComponentsInChildren<SkinnedMeshRenderer>(true));

        HashSet<Transform> boneSet = new HashSet<Transform>();

        foreach (SkinnedMeshRenderer smr in meshes)
        {
            foreach (Transform bone in smr.bones)
            {
                if (rootBone == null || (bone.IsChildOf(rootBone) && bone != rootBone))
                {
                    // Filter out ghost bones (Twist, Def, End) to prevent visual glitches
                    string boneName = bone.name;

                    if (boneName.Contains("Twist") ||
                        boneName.EndsWith("Def") ||
                        boneName.EndsWith("End"))
                    {
                        continue; // Skip this bone
                    }

                    if (enforceHumanoidBones)
                    {
                        if (boneMap.ContainsKey(bone))
                        {
                            boneSet.Add(bone);
                        }
                    }
                    else
                    {
                        boneSet.Add(bone);
                    }
                }
            }
        }

        bones = boneSet.OrderBy(bone => bone.name).ToList();
    }

    public void cleanupBones()
    {
        List<Transform> clean = new List<Transform>();
        for (int i = 0; i < bones.Count; i++)
        {
            if (bones[i] != null)
            {
                clean.Add(bones[i]);
            }
        }
        bones = clean;
    }

    private static Queue<Transform> getChildren(Transform parent)
    {
        Queue<Transform> children = new Queue<Transform>();
        for (int i = 0; i < parent.childCount; i++)
        {
            children.Enqueue(parent.GetChild(i));
        }
        return children;
    }

    private static bool hasBone(HashSet<Transform> boneSet, Transform bone)
    {
        bool result = false;
        foreach (Transform other in boneSet)
        {
            if (bone == other)
            {
                boneSet.Remove(bone);
                return true;
            }
            else
            {
                if (other.IsChildOf(bone))
                {
                    result = true;
                }
            }
        }
        return result;
    }

    public void buildSkeleton()
    {
        getTargetAvatar();

        cleanupBones();
        if (bones.Count == 0)
        {
            throw new InvalidOperationException("Bones list is empty.");
        }
        if (rootBone == null)
        {
            rootBone = getRootBone(targetAvatar, bones);
        }
        if (rootBone == null)
        {
            throw new InvalidOperationException("No root bone found.");
        }

        if (enforceHumanoidBones)
        {
            populateBoneMap(out boneMap, targetAvatar);
        }
        else
        {
            boneMap = null;
        }

        basePosition = targetAvatar.transform.position;

        HashSet<Transform> boneSet = new HashSet<Transform>(bones);
        skel = new SkelTree(rootBone, boneMap);

        Queue<SkelTree> queue = new Queue<SkelTree>();
        queue.Enqueue(skel);

        while (queue.Any())
        {
            SkelTree bone = queue.Dequeue();
            Queue<Transform> children = getChildren(bone.transform);
            foreach (Transform child in children)
            {
                // --- LEG REMOVER START ---
                // Exclude Legs from hierarchy
                string childName = child.name;
                if (childName == "Left_UpperLeg" || childName == "Right_UpperLeg")
                {
                    continue;
                }
                // --- LEG REMOVER END ---

                if (hasBone(boneSet, child))
                {
                    SkelTree childBone = new SkelTree(child, boneMap);
                    queue.Enqueue(childBone);
                    bone.children.Add(childBone);
                }
            }
        }
    }

    private static string tabs(int n)
    {
        string tabs = "";
        for (int i = 0; i < n; i++)
        {
            tabs += "\t";
        }
        return tabs;
    }

    private string getOffset(Vector3 offset)
    {
        // Sanitize invalid values to prevent JSON/BVH errors
        if (float.IsNaN(offset.x) || float.IsNaN(offset.y) || float.IsNaN(offset.z) ||
            float.IsInfinity(offset.x) || float.IsInfinity(offset.y) || float.IsInfinity(offset.z))
        {
            Debug.LogWarning($"Invalid offset detected: {offset}, using zero vector");
            offset = Vector3.zero;
        }

        offset = Vector3.Scale(offset, offsetScale);
        Vector3 offset2 = new Vector3(-offset.x, offset.y, offset.z);

        if (lowPrecision)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0: 0.00;-0.00}\t{1: 0.00;-0.00}\t{2: 0.00;-0.00}", offset2.x, offset2.y, offset2.z);
        }
        else
        {
            return string.Format(CultureInfo.InvariantCulture, "{0: 0.000000;-0.000000}\t{1: 0.000000;-0.000000}\t{2: 0.000000;-0.000000}", offset2.x, offset2.y, offset2.z);
        }
    }

    Vector3 manualEuler(float a, float b, float c, float d, float e)
    {
        Vector3 euler = new Vector3();
        euler.z = Mathf.Atan2(a, b) * Mathf.Rad2Deg;
        euler.x = Mathf.Asin(Mathf.Clamp(c, -1f, 1f)) * Mathf.Rad2Deg;
        euler.y = Mathf.Atan2(d, e) * Mathf.Rad2Deg;
        return euler;
    }

    Vector3 eulerZXY(Vector4 q)
    {
        return manualEuler(-2 * (q.x * q.y - q.w * q.z),
                           q.w * q.w - q.x * q.x + q.y * q.y - q.z * q.z,
                           2 * (q.y * q.z + q.w * q.x),
                          -2 * (q.x * q.z - q.w * q.y),
                           q.w * q.w - q.x * q.x - q.y * q.y + q.z * q.z);
    }

    private string getRotation(Quaternion rot)
    {
        Vector4 rot2 = new Vector4(rot.x, -rot.y, -rot.z, rot.w).normalized;
        Vector3 angles = eulerZXY(rot2);

        // Sanitize float values (prevent NaN)
        float angleZ = SanitizeFloat(wrapAngle(angles.z));
        float angleX = SanitizeFloat(wrapAngle(angles.x));
        float angleY = SanitizeFloat(wrapAngle(angles.y));

        if (lowPrecision)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0: 0.00;-0.00}\t{1: 0.00;-0.00}\t{2: 0.00;-0.00}", angleZ, angleX, angleY);
        }
        else
        {
            return string.Format(CultureInfo.InvariantCulture, "{0: 0.000000;-0.000000}\t{1: 0.000000;-0.000000}\t{2: 0.000000;-0.000000}", angleZ, angleX, angleY);
        }
    }

    /// <summary>
    /// Checks if a float is NaN or Infinity and returns 0 instead.
    /// </summary>
    private float SanitizeFloat(float f)
    {
        if (float.IsNaN(f) || float.IsInfinity(f))
        {
            return 0.0f;
        }
        return f;
    }

    private float wrapAngle(float a)
    {
        if (a > 180f)
        {
            return a - 360f;
        }
        if (a < -180f)
        {
            return 360f + a;
        }
        return a;
    }

    private string genJoint(int level, SkelTree bone)
    {
        Quaternion rot = bone.transform.localRotation;
        bone.transform.localRotation = Quaternion.identity;

        Vector3 offset = bone.transform.localPosition;

        string result = tabs(level) + "JOINT " + bone.name + "\n" +
                            tabs(level) + "{\n" +
                            tabs(level) + "\tOFFSET\t" + getOffset(offset) + "\n" +
                            tabs(level) + "\tCHANNELS 3 Zrotation Xrotation Yrotation\n";
        boneOrder.Add(bone);

        if (bone.children.Any())
        {
            foreach (SkelTree child in bone.children)
            {
                result += genJoint(level + 1, child);
            }
        }
        else
        {
            // Generate a small offset for End Sites to make them visible in Blender
            Vector3 endSiteOffset = bone.transform.localPosition.magnitude > 0 ?
                                    bone.transform.localPosition.normalized * 0.1f :
                                    new Vector3(0.1f, 0, 0);

            result += tabs(level + 1) + "End Site\n" +
                          tabs(level + 1) + "{\n" +
                          tabs(level + 1) + "\tOFFSET\t" + getOffset(endSiteOffset) + "\n" +
                          tabs(level + 1) + "}\n";
        }

        result += tabs(level) + "}\n";
        bone.transform.localRotation = rot;

        return result;
    }

    public void genHierarchy()
    {
        getTargetAvatar();

        if (skel == null)
        {
            throw new InvalidOperationException("Skeleton not initialized.");
        }

        offsetScale = new Vector3(
            1f / Mathf.Max(0.001f, targetAvatar.transform.localScale.x)/* * globalScale*/,
            1f / Mathf.Max(0.001f, targetAvatar.transform.localScale.y)/* * globalScale*/,
            1f / Mathf.Max(0.001f, targetAvatar.transform.localScale.z)/* * globalScale*/
        );

        Quaternion rot = skel.transform.rotation;
        skel.transform.rotation = Quaternion.identity;
        boneOrder = new List<SkelTree>() { skel };
        hierarchy = "HIERARCHY\nROOT " + skel.name + "\n{\n\tOFFSET\t0.00\t0.00\t0.00\n\tCHANNELS 6 Xposition Yposition Zposition Zrotation Xrotation Yrotation\n";

        if (skel.children.Any())
        {
            foreach (SkelTree child in skel.children)
            {
                hierarchy += genJoint(1, child);
            }
        }
        else
        {
            hierarchy += "\tEnd Site\n\t{\n\t\tOFFSET\t1.0\t0.0\t0.0\n\t}\n";
        }

        hierarchy += "}\n";
        skel.transform.rotation = rot;

        frames = new List<string>();
        lastFrame = Time.time;
        first = true;
    }

    public void captureFrame()
    {
        if (frames == null || hierarchy == "")
        {
            throw new InvalidOperationException("Hierarchy not initialized.");
        }

        StringBuilder sb = new StringBuilder();
        sb.Append(getOffset(skel.transform.position - basePosition));

        foreach (SkelTree bone in boneOrder)
        {
            sb.Append("\t");
            if (bone == skel)
            {
                sb.Append(getRotation(bone.transform.rotation));
            }
            else
            {
                sb.Append(getRotation(bone.transform.localRotation));
            }
        }
        sb.Append("\n");

        if (bvhService != null && bvhService.CurrentBvhId != null)
        {
            _ = bvhService.SendFrameToServer(sb.ToString());
        }

        frames.Add(sb.ToString());
        frameNumber++;
    }

    public void clearCapture()
    {
        if (frames != null)
        {
            frames.Clear();
        }
        frameNumber = 0;
        isRecording = false;
        hasSaved = false;
    }

    private async Task EnsureWebSocketConnectionAsync()
    {
        if (zivraClient?._webSocketClient == null)
        {
            Debug.LogWarning("ZivraClient or its WebSocketClient is missing; cannot ensure WebSocket connection.");
            return;
        }

        if (zivraClient._webSocketClient.IsConnected)
        {
            return;
        }

        zivraClient._webSocketClient.Connect();

        const int maxAttempts = 20;
        const int delayMs = 200;
        var attempt = 0;

        while (!zivraClient._webSocketClient.IsConnected && attempt < maxAttempts)
        {
            await Task.Delay(delayMs);
            attempt++;
        }

        if (!zivraClient._webSocketClient.IsConnected)
        {
            Debug.LogError("Unable to establish WebSocket connection after multiple attempts.");
        }
    }
}