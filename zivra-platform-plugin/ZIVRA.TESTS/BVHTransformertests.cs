//using Newtonsoft.Json;
//using QSD_Client_plugin.Enums;
//using QSD_Client_plugin.models;
//using QSD_Client_plugin.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Numerics;
//using System.Text;
//using System.Threading.Tasks;

//namespace ZIVRA.TESTS
//{
//    public class BVHTransformertests
//    {
//        private Joint CreateSampleJointHierarchy()
//        {
//            Joint rootJoint = new Joint(BvhNames.Neck, new QSD_Client_plugin.Models.Vector(1, 1, 1), new QSD_Client_plugin.Models.Quaternion(1, 1, 1));
//            rootJoint.AddSubJoint(new Joint(BvhNames.Left_Shoulder, new QSD_Client_plugin.Models.Vector(1, 1, 1), new QSD_Client_plugin.Models.Quaternion(1, 1, 1)));

//            return rootJoint;
//        }

//        [Fact]
//        public void Transform_ShouldReturnValidBVHString()
//        {
//            var rootJoint = CreateSampleJointHierarchy();
//            var transformer = new BvhTransformer(rootJoint);

//            var result = transformer.Transform();

//            Assert.Contains("HIERARCHY", result);
//            Assert.Contains("MOTION", result);
//            Assert.Contains("Frames: 0", result);
//        }


//        [Fact]
//        public void Update_ShouldAddFrameData()
//        {
//            var rootJoint = CreateSampleJointHierarchy();
//            var transformer = new BvhTransformer(rootJoint);
//            transformer.Update();

//            Assert.True(transformer.IsReadyToExport());
//        }

//        [Fact]
//        public void IsReadyToExport_ShouldReturnFalseForNoFrames()
//        {
//            var rootJoint = CreateSampleJointHierarchy();
//            var transformer = new BvhTransformer(rootJoint);
//            var result = transformer.IsReadyToExport();

//            Assert.False(result);
//        }

//        [Fact]
//        public void IsReadyToExport_ShouldReturnTrueForSufficientFrames()
//        {
//            var rootJoint = CreateSampleJointHierarchy();
//            var transformer = new BvhTransformer(rootJoint);
//            transformer.Update();
//            var result = transformer.IsReadyToExport();

//            Assert.True(result);
//        }
//    }
//}
