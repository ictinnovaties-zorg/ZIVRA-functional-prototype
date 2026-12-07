import {
  useEffect,
  useRef,
  useState,
  useCallback,
  useMemo,
  useImperativeHandle,
  forwardRef,
} from "react";
import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import { GLTFLoader } from "three/examples/jsm/loaders/GLTFLoader.js";
import { BVHLoader } from "three/addons/loaders/BVHLoader.js";
import Slider from "@mui/material/Slider";

import { CompensationInterval } from "@/services/gamesession/CompensationService";
import {
  mergeCompensationSegments,
  isTimeInCompensation,
} from "../../utils/compensationUtils";
import { faCog } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useLocalStorage } from "@/hooks/useLocalStorage";

import type { BVH } from "three/examples/jsm/loaders/BVHLoader.js";
type BVHData = BVHViewerProps["bvhData"];

interface BVHViewerProps {
  bvhData: {
    hierarchy: string;
    frames: number[][];
    frameTime: number;
  };
  fixedSize?: boolean;
  sessionDuration?: number;
  compensations?: CompensationInterval[];
  onTimeUpdate?: (time: number) => void;
  onPlayStateChange?: (playing: boolean) => void;
  onPlaybackSpeedChange?: (speed: number) => void;
  onDurationResolved?: (duration: number) => void;
}

export interface BVHViewerHandle {
  jumpToTime: (time: number) => void;
  play: () => void;
  pause: () => void;
  setPlaybackSpeed: (speed: 0.5 | 1 | 1.5 | 2) => void;
  getDuration: () => number;
}

type CameraFocus = "upper_chest" | "lower_chest" | "abdomen";
type ViewerSettings = {
  showLegs: boolean;
  cameraFocus: CameraFocus;
  playbackSpeed: 0.5 | 1 | 1.5 | 2;
};

const CAMERA_POSITIONS: Record<CameraFocus, number> = {
  upper_chest: 1.5,
  lower_chest: 1.25,
  abdomen: 1,
};

function formatTime(totalSeconds: number) {
  const minutes = Math.floor(totalSeconds / 60);
  const seconds = totalSeconds % 60; // keep decimals
  return `${minutes}:${seconds.toFixed(2).padStart(5, "0")}`; // ss.ss
}

export const BVHViewer = forwardRef<BVHViewerHandle, BVHViewerProps>(
  (
    {
      bvhData,
      fixedSize = false,
      sessionDuration,
      compensations = [],
      onTimeUpdate,
      onPlayStateChange,
      onPlaybackSpeedChange,
      onDurationResolved,
    },
    ref,
  ) => {
    const mountRef = useRef<HTMLDivElement | null>(null);
    const [currentTime, setCurrentTime] = useState(0);
    const [totalTime, setTotalTime] = useState(0);
    const [error, setError] = useState<string | null>(null);
    const animationRef = useRef<number | null>(null);
    const lastUpdateRef = useRef<number>(0);
    const isPlayingRef = useRef<boolean>(true);
    const [playingUI, setPlayingUI] = useState(true);

    const currentTimeRef = useRef<number>(0);
    const isCompensatingRef = useRef<boolean>(false);
    const currentCompensationTypeRef = useRef<string | null>(null);
    const mergedSegmentsRef = useRef<CompensationInterval[]>([]);

    const [showSettings, setShowSettings] = useState(false);

      const [viewerSettings, setViewerSettings] = useLocalStorage<ViewerSettings>(
          "bvh_viewer_settings",
          { showLegs: false, cameraFocus: "upper_chest", playbackSpeed: 1 }
      );
      
      const playbackSpeedRef = useRef<0.5 | 1 | 1.5 | 2>(viewerSettings.playbackSpeed);

      useEffect(() => {
          playbackSpeedRef.current = viewerSettings.playbackSpeed;
      }, [viewerSettings.playbackSpeed]);

      useEffect(() => {
          onPlaybackSpeedChange?.(viewerSettings.playbackSpeed);
      }, [viewerSettings.playbackSpeed, onPlaybackSpeedChange]);

    const cameraRef = useRef<THREE.PerspectiveCamera | null>(null);
    const legsRef = useRef<THREE.Object3D[]>([]);
    const controlsRef = useRef<OrbitControls | null>(null);
    const cameraTargetYRef = useRef<number>(
      CAMERA_POSITIONS[viewerSettings.cameraFocus],
    );
    const cameraIsEasingRef = useRef<boolean>(false);

    const skinnedMeshesRef = useRef<THREE.SkinnedMesh[]>([]);
    const originalColorsRef = useRef<Map<THREE.SkinnedMesh, Uint8Array>>(
      new Map(),
    );

    const compensationBonesRef = useRef<Map<string, string[]>>(
        new Map([
          ["rightshoulder", ["rightshoulder"]],
          ["leftshoulder", ["leftshoulder"]],
        ]),
    );
    
    const jumpToTime = useCallback((time: number) => {
      if (bvhMixerRef.current && bvhResultRef.current?.clip) {
        const action = bvhMixerRef.current.existingAction(
          bvhResultRef.current.clip,
        );
        if (action) {
          action.time = time;
          bvhMixerRef.current.update(0);
          setCurrentTime(time);
          currentTimeRef.current = time;
        }
      }
    }, []);

    useImperativeHandle(ref, () => ({
      jumpToTime: (time: number) => { jumpToTime(time); },
      play:  () => { isPlayingRef.current = true;  setPlayingUI(true);  onPlayStateChange?.(true);  },
      pause: () => { isPlayingRef.current = false; setPlayingUI(false); onPlayStateChange?.(false); },
      setPlaybackSpeed: (speed: 0.5 | 1 | 1.5 | 2) => {
        setViewerSettings((prev) => ({ ...prev, playbackSpeed: speed }));
      },
      getDuration: () => bvhResultRef.current?.clip?.duration ?? 0, 
    }));

    // References for mixers and actions
    const gltfMixerRef = useRef<THREE.AnimationMixer | null>(null);
    const bvhMixerRef = useRef<THREE.AnimationMixer | null>(null);
    const bvhSkeletonHelperRef = useRef<THREE.SkeletonHelper | null>(null);
    const bvhResultRef = useRef<BVH | null>(null);

    // Keep a ref to onTimeUpdate so the animation loop (stale closure) always calls the latest version
    const onTimeUpdateRef = useRef(onTimeUpdate);
    useEffect(() => {
      onTimeUpdateRef.current = onTimeUpdate;
    });

    const updateCurrentTime = useCallback(
      (time: number) => {
        const now = performance.now();
        // Update UI max 20 times per second to save performance
        if (now - lastUpdateRef.current > 50) {
          setCurrentTime(time);
          currentTimeRef.current = time;
          onTimeUpdateRef.current?.(time);
          lastUpdateRef.current = now;
        }
      },
      [], // stable — uses ref instead of closure over onTimeUpdate
    );

    const mergedSegments = useMemo(() => {
      return mergeCompensationSegments(compensations);
    }, [compensations]);
    const visibleSegments = useMemo(
        () => mergedSegments.filter((s) => s.startTimeInSeconds < totalTime),
        [mergedSegments, totalTime]
    );
    const isCompensating = isTimeInCompensation(currentTime, visibleSegments);

    const currentCompensationType = useMemo(() => {
      const segment = mergedSegments.find(
        (seg) =>
          currentTime >= seg.startTimeInSeconds &&
          currentTime <= seg.endTimeInSeconds,
      );
      return segment?.bodypart || null;
    }, [currentTime, mergedSegments]);

    useEffect(() => {
      currentTimeRef.current = currentTime;
      isCompensatingRef.current = isCompensating;
      currentCompensationTypeRef.current = currentCompensationType;
      mergedSegmentsRef.current = mergedSegments;
    }, [
      currentTime,
      isCompensating,
      currentCompensationType,
      mergedSegments,
    ]);

      const handleSettingsChange = <K extends keyof ViewerSettings>(
          key: keyof ViewerSettings,
          value: ViewerSettings[K],
      ) => {
          setViewerSettings((prev) => ({ ...prev, [key]: value })); // use prev state

          if (key === "cameraFocus") {
              const newY = CAMERA_POSITIONS[value as CameraFocus];
              cameraTargetYRef.current = newY;
              cameraIsEasingRef.current = true;
          }

          if (key === "showLegs") {
              legsRef.current.forEach((leg) => {
                  leg.visible = value as boolean;
                  if (value) {
                      leg.scale.set(1, 1, 1);
                  } else {
                      leg.scale.set(0, 0, 0);
                  }
              });
          }
      };
      
    const easeInOutQuad = (t: number): number => {
      return t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t;
    };

    useEffect(() => {
      if (!mountRef.current) return;

      // ---------- Three.js scene setup ----------
      const scene = new THREE.Scene();
      scene.background = new THREE.Color(0xeeeeee);

      const camera = new THREE.PerspectiveCamera(
        45,
        fixedSize ? 2 : window.innerWidth / window.innerHeight,
        0.1,
        1000,
      );
      // Position camera to see the full human torso
      camera.position.set(0, 1.6, 1.6);
      cameraRef.current = camera;

      const renderer = new THREE.WebGLRenderer({ antialias: true });
      renderer.setPixelRatio(window.devicePixelRatio);

      const setRendererSize = () => {
        if (!mountRef.current) return;
        if (fixedSize) {
          const width = mountRef.current.clientWidth;
          const height = 400; // Adjusted height for better integration
          renderer.setSize(width, height);
          camera.aspect = width / height;
          camera.updateProjectionMatrix();
        } else {
          renderer.setSize(window.innerWidth, window.innerHeight);
          camera.aspect = window.innerWidth / window.innerHeight;
          camera.updateProjectionMatrix();
        }
      };
      setRendererSize();

      const resizeObserver = new ResizeObserver(() => {
        setRendererSize();
      });

      resizeObserver.observe(mountRef.current);

      // Attach renderer
      while (mountRef.current.firstChild)
        mountRef.current.removeChild(mountRef.current.firstChild);
      mountRef.current.appendChild(renderer.domElement);

      const controls = new OrbitControls(camera, renderer.domElement);
      const initialTargetY = CAMERA_POSITIONS[viewerSettings.cameraFocus];
      controls.target.set(0, initialTargetY, 0);
      controls.update();
      controlsRef.current = controls;

      scene.add(new THREE.GridHelper(10, 10));

      // Lights
      const hemiLight = new THREE.HemisphereLight(0xffffff, 0x444444, 1.0);
      hemiLight.position.set(0, 20, 0);
      scene.add(hemiLight);

      const dirLight = new THREE.DirectionalLight(0xffffff, 0.8);
      dirLight.position.set(5, 10, 7);
      scene.add(dirLight);

      // ---------- State / Loaders ----------
      const clock = new THREE.Clock();

      let modelRoot: THREE.Object3D | null = null; // The 3D Avatar (GLB)
      let boneMap: Record<string, THREE.Bone | null> = {};

      // --- Helpers ---
      function normalize(name: string) {
        return name
          .toLowerCase()
          .replace(/^mixamorig/, "")
          .replace(/[^a-z0-9]/g, "");
      }

      function isBone(obj: THREE.Object3D): obj is THREE.Bone {
        return (obj as THREE.Bone).isBone === true;
      }

      function isSkinnedMesh(obj: THREE.Object3D): obj is THREE.SkinnedMesh {
        return (obj as THREE.SkinnedMesh).isSkinnedMesh === true;
      }

      function collectModelBones(root: THREE.Object3D) {
        const map: { [k: string]: THREE.Bone } = {};
        root.traverse((c) => {
          if (isBone(c)) {
            const n = normalize(c.name);
            map[n] = c as THREE.Bone;
          } else if (isSkinnedMesh(c)) {
            const sk = (c as THREE.SkinnedMesh).skeleton;
            if (sk && sk.bones) {
              sk.bones.forEach((b) => {
                const n = normalize(b.name);
                if (!map[n]) map[n] = b;
              });
            }
          }
        });
        return map;
      }

      const mixamoAliases = [
        //bvh names --> model names
        ["hips", "hips"],
        ["spine", "spine"],
        ["chest", "spine1"],
        ["upperchest", "spine2"],
        ["neck", "neck"],
        ["head", "head"],

        // Right arm
        ["rightshoulder", "rightshoulder"],
        ["rightupperarm", "rightarm"],
        ["rightlowerarm", "rightforearm"],
        ["righthand", "righthand"],

        // Left arm
        ["leftshoulder", "leftshoulder"],
        ["leftupperarm", "leftarm"],
        ["leftlowerarm", "leftforearm"],
        ["lefthand", "lefthand"],

        // Left fingers
        ["leftindexproximal", "lefthandindex1"],
        ["leftindexintermediate", "lefthandindex2"],
        ["leftindexdistal", "lefthandindex3"],
        ["leftmiddleproximal", "lefthandmiddle1"],
        ["leftmiddleintermediate", "lefthandmiddle2"],
        ["leftmiddledistal", "lefthandmiddle3"],
        ["leftringproximal", "lefthandring1"],
        ["leftringintermediate", "lefthandring2"],
        ["leftringdistal", "lefthandring3"],
        ["leftpinkyproximal", "lefthandpinky1"],
        ["leftpinkyintermediate", "lefthandpinky2"],
        ["leftpinkydistal", "lefthandpinky3"],
        ["leftthumbproximal", "lefthandthumb1"],
        ["leftthumbintermediate", "lefthandthumb2"],
        ["leftthumbdistal", "lefthandthumb3"],

        // Right fingers
        ["rightthumbproximal", "righthandthumb1"],
        ["rightthumbintermediate", "righthandthumb2"],
        ["rightthumbdistal", "righthandthumb3"],
        ["rightindexproximal", "righthandindex1"],
        ["rightindexintermediate", "righthandindex2"],
        ["rightindexdistal", "righthandindex3"],
        ["rightmiddleproximal", "righthandmiddle1"],
        ["rightmiddleintermediate", "righthandmiddle2"],
        ["rightmiddledistal", "righthandmiddle3"],
        ["rightringproximal", "righthandring1"],
        ["rightringintermediate", "righthandring2"],
        ["rightringdistal", "righthandring3"],
        ["rightpinkyproximal", "righthandpinky1"],
        ["rightpinkyintermediate", "righthandpinky2"],
        ["rightpinkydistal", "righthandpinky3"],
      ];

      function rotate(x: number, y: number, z: number) {
        return new THREE.Euler(
          THREE.MathUtils.degToRad(x),
          THREE.MathUtils.degToRad(y),
          THREE.MathUtils.degToRad(z),
        );
      }

      const rightHandFingerRotation = rotate(180, -85, 0);
      const leftHandFingerRotation = rotate(0, 85, 0);

      const rotationOffsets: Record<string, THREE.Euler> = {
        rightshoulder: rotate(-90, 0, 90),
        leftshoulder: rotate(90, 0, -90),
        rightarm: rotate(0, 0, 180),
        rightforearm: rotate(-90, -90, 90),

        //right hand & fingers
        righthand: rightHandFingerRotation,
        righthandthumb1: rightHandFingerRotation,
        righthandthumb2: rightHandFingerRotation,
        righthandthumb3: rightHandFingerRotation,
        righthandindex1: rightHandFingerRotation,
        righthandindex2: rightHandFingerRotation,
        righthandindex3: rightHandFingerRotation,
        righthandmiddle1: rightHandFingerRotation,
        righthandmiddle2: rightHandFingerRotation,
        righthandmiddle3: rightHandFingerRotation,
        righthandring1: rightHandFingerRotation,
        righthandring2: rightHandFingerRotation,
        righthandring3: rightHandFingerRotation,
        righthandpinky1: rightHandFingerRotation,
        righthandpinky2: rightHandFingerRotation,
        righthandpinky3: rightHandFingerRotation,

        //left hand & fingers
        lefthand: leftHandFingerRotation,
        lefthandthumb1: leftHandFingerRotation,
        lefthandthumb2: leftHandFingerRotation,
        lefthandthumb3: leftHandFingerRotation,
        lefthandindex1: leftHandFingerRotation,
        lefthandindex2: leftHandFingerRotation,
        lefthandindex3: leftHandFingerRotation,
        lefthandmiddle1: leftHandFingerRotation,
        lefthandmiddle2: leftHandFingerRotation,
        lefthandmiddle3: leftHandFingerRotation,
        lefthandring1: leftHandFingerRotation,
        lefthandring2: leftHandFingerRotation,
        lefthandring3: leftHandFingerRotation,
        lefthandpinky1: leftHandFingerRotation,
        lefthandpinky2: leftHandFingerRotation,
        lefthandpinky3: leftHandFingerRotation,
      };

      function autoMap(bvhRoot: THREE.Object3D, modelRootObj: THREE.Object3D) {
        const modelMap = collectModelBones(modelRootObj);
        const map: Record<string, THREE.Bone | null> = {};
        const bones: THREE.Object3D[] = [];
        bvhRoot.traverse((c) => {
          if (isBone(c)) bones.push(c);
        });

        bones.forEach((b) => {
          const bn = normalize(b.name);
          let found: THREE.Bone | undefined = undefined;

          if (modelMap[bn]) found = modelMap[bn];

          if (!found) {
            for (const [bvhToken, glToken] of mixamoAliases) {
              if (bn.includes(bvhToken)) {
                const candidateKey = Object.keys(modelMap).find((k) =>
                  k.includes(glToken),
                );
                if (candidateKey) found = modelMap[candidateKey];
              }
            }
          }

          if (!found) {
            const sideless = bn.replace(
              /^(left|right)|(_left|_right)|(left$|right$)/g,
              "",
            );
            if (modelMap[sideless]) found = modelMap[sideless];
          }

          if (found) {
            const key = normalize(found.name);
            if (rotationOffsets[key]) {
              const q = new THREE.Quaternion().setFromEuler(
                rotationOffsets[key],
              );
              found.quaternion.multiply(q);
            }
          }
          map[b.name] = found || null;
        });

        boneMap = map;
        
        return map;
      }

      //vertex coloring for a skinned mesh
      function setupVertexColoring(mesh: THREE.SkinnedMesh) {
        const geometry = mesh.geometry;

        if (!geometry.getAttribute("color")) {
          const positionAttr = geometry.getAttribute("position");
          const colors = new Uint8Array(positionAttr.count * 4);
          colors.fill(255);
          const colorAttribute = new THREE.BufferAttribute(colors, 4, true);
          geometry.setAttribute("color", colorAttribute);
        }

        //store original colors
        const colorAttr = geometry.getAttribute("color");
        const originalColors = new Uint8Array(colorAttr.array as Uint8Array);
        originalColorsRef.current.set(mesh, originalColors);

        //update material to use vertex colors
        if (Array.isArray(mesh.material)) {
          mesh.material.forEach((mat) => {
            if (mat instanceof THREE.Material) {
              mat.vertexColors = true;
            }
          });
        } else if (mesh.material instanceof THREE.Material) {
          mesh.material.vertexColors = true;
        }
      }

      //color the vertices
      function colorBonesInMesh(
        mesh: THREE.SkinnedMesh,
        targetBoneNames: string[],
        color: THREE.Color,
        weightThreshold: number = 0.5,
      ) {
        const geometry = mesh.geometry;
        const skeleton = mesh.skeleton;

        if (!skeleton) return;

        const colorAttribute = geometry.getAttribute("color");
        if (!colorAttribute) return;

        const skinIndexAttr = geometry.getAttribute("skinIndex");
        const skinWeightAttr = geometry.getAttribute("skinWeight");

        if (!skinIndexAttr || !skinWeightAttr) return;

        const normalizedTargetNames = targetBoneNames.map((name) =>
          normalize(name),
        );

        const targetBoneIndices: number[] = [];
        skeleton.bones.forEach((bone, index) => {
          if (normalizedTargetNames.includes(normalize(bone.name))) {
            targetBoneIndices.push(index);
          }
        });

        //reset to original
        const originalColors = originalColorsRef.current.get(mesh);
        if (originalColors) {
          const colorArray = colorAttribute.array as Uint8Array;
          colorArray.set(originalColors);
        }

        const colorArray = colorAttribute.array as Uint8Array;

        const r = Math.round(color.r * 255);
        const g = Math.round(color.g * 255);
        const b = Math.round(color.b * 255);

        for (let i = 0; i < skinIndexAttr.count; i++) {
          const indices = [
            skinIndexAttr.getX(i),
            skinIndexAttr.getY(i),
            skinIndexAttr.getZ(i),
            skinIndexAttr.getW(i),
          ];
          const weights = [
            skinWeightAttr.getX(i),
            skinWeightAttr.getY(i),
            skinWeightAttr.getZ(i),
            skinWeightAttr.getW(i),
          ];

          let targetWeight = 0;
          for (let j = 0; j < 4; j++) {
            if (targetBoneIndices.includes(indices[j])) {
              targetWeight += weights[j];
            }
          }

          //ondly color if target bones have sufficient influence
          if (targetWeight >= weightThreshold) {
            colorArray[i * 4] = r;
            colorArray[i * 4 + 1] = g;
            colorArray[i * 4 + 2] = b;
            colorArray[i * 4 + 3] = 255;
          }
        }

        colorAttribute.needsUpdate = true;
      }

      function resetMeshColors(mesh: THREE.SkinnedMesh) {
        const geometry = mesh.geometry;
        const colorAttribute = geometry.getAttribute("color");

        if (colorAttribute && originalColorsRef.current.has(mesh)) {
          const originalColors = originalColorsRef.current.get(mesh)!;
          (colorAttribute.array as Uint8Array).set(originalColors);
          colorAttribute.needsUpdate = true;
        }
      }

      const gltfLoader = new GLTFLoader();
      gltfLoader.load(
        "/Ybot.glb",
        (gltf) => {
          modelRoot = gltf.scene;
          modelRoot.scale.set(1, 1, 1);
          modelRoot.position.set(0, 0, 0);

          modelRoot.traverse((child) => {
            if (isBone(child)) {
              const name = child.name.toLowerCase();
              if (name.includes("leftupleg") || name.includes("rightupleg")) {
                legsRef.current.push(child);
                child.visible = viewerSettings.showLegs;
                if (!viewerSettings.showLegs) {
                  child.scale.set(0, 0, 0);
                }
              }
            }
            //vertex coloring for all skinned meshes
            if (isSkinnedMesh(child)) {
              const skinnedMesh = child as THREE.SkinnedMesh;
              skinnedMeshesRef.current.push(skinnedMesh);
              setupVertexColoring(skinnedMesh);
            }
          });

          scene.add(modelRoot);

          scene.add(new THREE.SkeletonHelper(modelRoot));
          console.log("GLB loaded successfully.");
        },
        undefined,
        (err) => {
          console.warn(
            "Could not load 3D Avatar (Ybot.glb). Displaying raw skeleton instead.",
            err,
          );
        },
      );

      function buildBVHString(data: BVHData | null) {
        if (!data || !data.hierarchy || !data.frames) return null;
        const frameCount = data.frames.length;
        const frameTime = data.frameTime ?? 0.033333;

        const motionLines = data.frames.map((f: number[]) => f.join(" ")).join("\n");
        return `${data.hierarchy}
MOTION
Frames: ${frameCount}
Frame Time: ${frameTime}
${motionLines}`;
      }

      const bvhLoader = new BVHLoader();

      try {
        const bvhString = buildBVHString(bvhData);
        if (!bvhString) throw new Error("Invalid BVH data construction");

        const result = bvhLoader.parse(bvhString);
        bvhResultRef.current = result;

        const bvhSkeleton = result.skeleton.bones[0];
        scene.add(bvhSkeleton);

        bvhMixerRef.current = new THREE.AnimationMixer(bvhSkeleton);

        if (result.clip) {
          const action = bvhMixerRef.current.clipAction(result.clip);
          action.play();
          setTotalTime(result.clip.duration);
          onDurationResolved?.(result.clip.duration); 
        }

        const checkModel = setInterval(() => {
          if (modelRoot) {
            clearInterval(checkModel);
            gltfMixerRef.current = new THREE.AnimationMixer(modelRoot);

            autoMap(result.skeleton.bones[0], modelRoot);

            if (bvhSkeletonHelperRef.current)
              bvhSkeletonHelperRef.current.visible = false;
          }
        }, 500);

        // Stop checking after 10 seconds (give up on model)
        setTimeout(() => clearInterval(checkModel), 10000);
      } catch (e: unknown) {
        console.error("Error parsing BVH data:", e);

        if (e instanceof Error) {
          setError(e.message);
        } else {
          setError("Failed to process motion data.");
        }
      }

      // ---------- ANIMATION LOOP ----------
      const tmpQ = new THREE.Quaternion();
      const tmpQparent = new THREE.Quaternion();
      const tmpPos = new THREE.Vector3();

      function animate() {
        animationRef.current = requestAnimationFrame(animate);
        let delta = clock.getDelta();
        if (delta > 0.1) delta = 0.1;

        if (!isPlayingRef.current) delta = 0;
        delta *= playbackSpeedRef.current;

        if (bvhMixerRef.current && bvhResultRef.current) {
          bvhMixerRef.current.update(delta);

          const action = bvhMixerRef.current.existingAction(bvhResultRef.current.clip);
          if (action) {
            updateCurrentTime(action.time);
          }
        }

        if (bvhResultRef.current && modelRoot) {
          bvhResultRef.current.skeleton.bones.forEach((b: THREE.Object3D) => {
            const target = boneMap[b.name] as THREE.Bone | null | undefined;
            if (!target) return;

            b.getWorldQuaternion(tmpQ);

            const p = target.parent;
            if (p) {
              p.getWorldQuaternion(tmpQparent);
              tmpQparent.invert();
              tmpQ.multiplyQuaternions(tmpQparent, tmpQ);
            }

            const norm = normalize(target.name);
            if (rotationOffsets[norm]) {
              const offsetQ = new THREE.Quaternion().setFromEuler(
                rotationOffsets[norm],
              );
              tmpQ.multiply(offsetQ);
            }
            target.quaternion.copy(tmpQ);

            if (
              b.name.toLowerCase().includes("hips") ||
              b.name.toLowerCase() === "root"
            ) {
              b.getWorldPosition(tmpPos);

              if (modelRoot!.parent) {
                const local = tmpPos.clone();
                modelRoot!.parent!.worldToLocal(local);
                local.y = 0; // Lock to floor
                modelRoot!.position.copy(local);
              } else {
                modelRoot!.position.copy(tmpPos);
              }
            }
          });

          modelRoot.updateMatrixWorld(true);
        }

        const compensationType = currentCompensationTypeRef.current;
        const isCompensating = isCompensatingRef.current;

        skinnedMeshesRef.current.forEach((mesh) => {
          if (isCompensating && compensationType) {
            const normalizedType = compensationType.toLowerCase().replace(/[\s_]/g, "");

            const targetBones = compensationBonesRef.current.get(normalizedType);
            if (targetBones) {
              const brightRed = new THREE.Color(0xff0000);
              colorBonesInMesh(mesh, targetBones, brightRed, 0.3);
            }
          } else {
            resetMeshColors(mesh);
          }
        });
        if (cameraIsEasingRef.current && controlsRef.current) {
          const currentY = controlsRef.current.target.y;
          const targetY = cameraTargetYRef.current;
          const diff = Math.abs(targetY - currentY);

          if (diff > 0.001) {
            const easeSpeed = 0.12;
            const easedProgress = easeInOutQuad(Math.min(easeSpeed, 1));
            const newY = currentY + (targetY - currentY) * easedProgress;
            controlsRef.current.target.y = newY;
            controlsRef.current.update();
          } else {
            controlsRef.current.target.y = targetY;
            controlsRef.current.update();
            cameraIsEasingRef.current = false;
          }
        }
        renderer.render(scene, camera);
      }

      animate();

      // Resize handling
      const onResize = () => setRendererSize();
      window.addEventListener("resize", onResize);

      return () => {
        if (animationRef.current) cancelAnimationFrame(animationRef.current);
        window.removeEventListener("resize", onResize);
        renderer.dispose();
        scene.clear();
      };
    }, [bvhData, fixedSize, sessionDuration]);

    const handleSliderChange = (_event: Event, value: number | number[]) => {
      if (
        !Array.isArray(value) &&
        bvhMixerRef.current &&
        bvhResultRef.current?.clip
      ) {
        setCurrentTime(value);
        currentTimeRef.current = value;
        onTimeUpdate?.(value);
        const action = bvhMixerRef.current.existingAction(
          bvhResultRef.current.clip,
        );
        if (action) {
          action.time = value;
          bvhMixerRef.current.update(0);
        }
      }
    };

    const togglePlay = () => {
      const next = !isPlayingRef.current;
      isPlayingRef.current = next;
      setPlayingUI(next);
      onPlayStateChange?.(next);
    };

    return (
      <div className="flex flex-col w-full">
        {error && (
          <div className="bg-red-100 text-red-700 px-4 py-3 rounded-xl mb-4 text-center mx-4 mt-4">
            {error}
          </div>
        )}
        <div className="relative w-full">
          <button
            className="absolute top-2 right-2 z-10"
            onClick={() => setShowSettings(!showSettings)}
          >
            <FontAwesomeIcon icon={faCog} className="text-gray-600 text-lg" />
          </button>
          {/* Settings Panel */}
          {showSettings && (
            <div className="absolute top-12 right-2 z-20 bg-white rounded-lg shadow border border-gray-200 p-4 w-64">
              <div className="flex items-center justify-between mb-4">
                <h3 className="text-md font-bold text-gray-700">Settings</h3>
                <button
                  onClick={() => setShowSettings(false)}
                  className="text-gray-500 hover:text-gray-700 text-lg"
                  aria-label="Close settings"
                >
                  ×
                </button>
              </div>
              <div className="flex flex-col gap-4">
                {/* Show Legs Toggle */}
                <label className="flex items-center gap-2 cursor-pointer">
                  <input
                    type="checkbox"
                    checked={viewerSettings.showLegs}
                    onChange={(e) => handleSettingsChange("showLegs", e.target.checked)}
                    className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                  />
                  <span className="text-sm text-gray-600">Show legs</span>
                </label>

                {/* Camera Focus Dropdown */}
                <div className="flex flex-col gap-2">
                  <label className="text-sm font-medium text-gray-600">Camera focus</label>
                  <select
                    value={viewerSettings.cameraFocus}
                    onChange={(e) =>
                      handleSettingsChange("cameraFocus", e.target.value as CameraFocus)
                    }
                    className="px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#4C45FC] bg-white text-sm text-gray-700"
                  >
                    <option value="upper_chest">Upper chest</option>
                    <option value="lower_chest">Lower chest</option>
                    <option value="abdomen">Abdomen</option>
                  </select>
                </div>

                {/* Playback Speed Dropdown */}
                <div className="flex flex-col gap-2">
                  <label className="text-sm font-medium text-gray-600">
                    Playback speed
                  </label>
                  <select
                    value={viewerSettings.playbackSpeed}
                    onChange={(e) =>
                      handleSettingsChange(
                        "playbackSpeed",
                        Number(e.target.value) as 0.5 | 1 | 1.5 | 2,
                      )
                    }
                    className="px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#4C45FC] bg-white text-sm text-gray-700"
                  >
                    <option value={0.5}>0.5×</option>
                    <option value={1}>1×</option>
                    <option value={1.5}>1.5×</option>
                    <option value={2}>2×</option>
                  </select>
                </div>
              </div>
            </div>
          )}

          <div
            ref={mountRef}
            className="w-full bg-gray-100"
            style={
              fixedSize
                ? { width: "100%", height: "400px" }
                : { width: "100%", height: "100vh" }
            }
          />
        </div>
        {/* Controls Bar */}
        <div className="flex items-center gap-4 px-6 py-4 bg-white border-t border-gray-200">
          <button
            onClick={togglePlay}
            className={`px-6 py-2 rounded-full font-medium transition-colors ${playingUI
              ? "bg-red-500 hover:bg-red-600 text-white"
              : "bg-green-500 hover:bg-green-600 text-white"
              }`}
          >
            {playingUI ? "Pause" : "Play"}
          </button>

          <span className="text-sm font-mono min-w-[60px] text-right text-gray-700">
            {formatTime(currentTime)}
          </span>


          {/* --- MODIFIED SLIDER WRAPPER FOR US1 --- */}
          <div className="relative flex-1 flex items-center px-2">
            {/* 1. The Red Highlight Segments (Behind the slider) */}
            {totalTime > 0 &&
                visibleSegments.map((segment) => {
                const leftPercent =
                  (segment.startTimeInSeconds / totalTime) * 100;
                const widthPercent =
                  ((segment.endTimeInSeconds - segment.startTimeInSeconds) /
                    totalTime) *
                  100;

                return (
                  <div
                    key={`comp-${segment.startTimeInSeconds}`}
                    className="absolute h-2 bg-red-600 rounded-sm pointer-events-none"
                    style={{
                      left: `${leftPercent}%`,
                      width: `${widthPercent}%`,
                      top: "50%",
                      transform: "translateY(-50%)",
                      height: "6px",
                      opacity: 0.6,
                      zIndex: 3,
                    }}
                  />
                );
              })}

            {/* 2. The Slider (Playhead) */}
            <Slider
              value={currentTime}
              min={0}
              max={totalTime || 10}
              step={0.01}
              onChange={handleSliderChange}
              aria-labelledby="time-slider"
              className="flex-1"
              sx={{
                zIndex: 1,
                color: "#2563eb",
                "& .MuiSlider-thumb": {
                  width: 16,
                  height: 16,
                  backgroundColor: isCompensating ? "#dc2626" : "#2563eb",
                  zIndex: 2,
                },
              }}
            />
          </div>

          <span className="text-sm font-mono min-w-[60px] text-gray-700">
            {formatTime(totalTime)}
          </span>
        </div>
      </div>
    );
  },
);

export default BVHViewer;