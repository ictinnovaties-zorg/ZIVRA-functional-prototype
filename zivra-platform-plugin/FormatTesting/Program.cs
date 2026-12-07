using System.Diagnostics;
using QSD_Client_plugin;

var rootJoint = new Joint("Pelvis", "0.0 0.0 0.0", "6 Xposition Yposition Zposition Xrotation Yrotation Zrotation");
var leftLegJoint = new Joint("LeftLeg", "-2.0 -5.0 0.0", "3 Xrotation Yrotation Zrotation");
var leftFootJoint = new Joint("LeftFoot", "0.0 -10.0 0.0", "3 Xrotation Yrotation Zrotation");
var rightLegJoint = new Joint("RightLeg", "2.0 -5.0 0.0", "3 Xrotation Yrotation Zrotation");
var rightFootJoint = new Joint("RightFoot", "0.0 -10.0 0.0", "3 Xrotation Yrotation Zrotation");
var rightBigToeJoint = new Joint("RightBigToe", "0.0 -10.0 0.0", "3 Xrotation Yrotation Zrotation");

rootJoint.AddSubJoint(leftLegJoint);
leftLegJoint.AddSubJoint(leftFootJoint);
rootJoint.AddSubJoint(rightLegJoint);
rightLegJoint.AddSubJoint(rightFootJoint);
rightFootJoint.AddSubJoint(rightBigToeJoint); 

var allJoints = new List<Joint> { rootJoint, leftLegJoint, leftFootJoint, rightLegJoint, rightFootJoint, rightBigToeJoint };

var frames = new List<Frame>
{
    new (0, new List<double> { 0.0, 0.0, 1.4, 0.0, 0.9, 0.0 }),
    new (1, new List<double> { 0.5, 0.0, 0.0, 0.0, 5.0, 0.0 })
};

var motionData = new MotionData(2, 0.03333, frames);

var bvh = new BVH(rootJoint, motionData);

// Exporteer het BVH bestand
string bvhFileContent = bvh.ToBVHString();

Console.WriteLine(bvhFileContent);
