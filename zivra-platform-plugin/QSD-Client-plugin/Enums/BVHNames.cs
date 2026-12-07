namespace QSD_Client_plugin.Enums;

/// <summary>
/// Enum to represent the names of the joints in the BVH format.
/// </summary>
public enum BvhNames
{
    // Head
    Head,
    Neck,

    // Spine
    Spine_Base, // Pelvis
    Spine_Mid,
    Spine_Upper,
    Spine_Top, // Near the neck

    // Shoulders
    Left_Shoulder,
    Right_Shoulder,

    // Arms (Left)
    Left_Clavicle,
    Left_UpperArm,
    Left_Elbow, // Humeroulnar joint
    Left_Forearm, // Radius and ulna
    Left_Wrist,
    Left_Hand,

    // Thumb joints
    Left_Thumb_Base,
    Left_Thumb_MCP,
    Left_Thumb_IP,
    Left_Thumb_Tip,

    Right_Thumb_Base,
    Right_Thumb_MCP,
    Right_Thumb_IP,
    Right_Thumb_Tip,

    // Index finger joints
    Left_Index_Base,
    Left_Index_MCP,
    Left_Index_PIP,
    Left_Index_DIP,
    Left_Index_Tip,

    Right_Index_Base,
    Right_Index_MCP,
    Right_Index_PIP,
    Right_Index_DIP,
    Right_Index_Tip,

    // Middle finger joints
    Left_Middle_Base,
    Left_Middle_MCP,
    Left_Middle_PIP,
    Left_Middle_DIP,
    Left_Middle_Tip,

    Right_Middle_Base,
    Right_Middle_MCP,
    Right_Middle_PIP,
    Right_Middle_DIP,
    Right_Middle_Tip,

    // Ring finger joints
    Left_Ring_Base,
    Left_Ring_MCP,
    Left_Ring_PIP,
    Left_Ring_DIP,
    Left_Ring_Tip,

    Right_Ring_Base,
    Right_Ring_MCP,
    Right_Ring_PIP,
    Right_Ring_DIP,
    Right_Ring_Tip,

    // Pinky finger joints
    Left_Pinky_Base,
    Left_Pinky_MCP,
    Left_Pinky_PIP,
    Left_Pinky_DIP,
    Left_Pinky_Tip,

    Right_Pinky_Base,
    Right_Pinky_MCP,
    Right_Pinky_PIP,
    Right_Pinky_DIP,
    Right_Pinky_Tip,

    // Arms (Right)
    Right_Clavicle,
    Right_UpperArm,
    Right_Elbow,
    Right_Forearm,
    Right_Wrist,
    Right_Hand,

    // Hips
    Left_Hip,
    Right_Hip,

    // Legs (Left)
    Left_UpperLeg, // Femur
    Left_Knee, // Tibiofemoral joint
    Left_LowerLeg, // Tibia and fibula
    Left_Ankle, // Talocrural joint
    Left_Foot,
    Left_Toe,

    // Legs (Right)
    Right_UpperLeg,
    Right_Knee,
    Right_LowerLeg,
    Right_Ankle,
    Right_Foot,
    Right_Toe
}