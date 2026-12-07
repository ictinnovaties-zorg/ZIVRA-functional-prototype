//using QSD_Client_plugin.Enums;
//using QSD_Client_plugin.Models.Adapters.Hands;

//namespace ZIVRA.TESTS
//{
//    public class AdapterTest
//    {
//        private XrBodyHandsAdapter _adapter = new XrBodyHandsAdapter();

        
//        [Fact]
//        public void GetRoot_ShouldReturnWristJoint()
//        { 
//            var root = _adapter.GetRoot(HandTypes.Left);

//            Assert.NotNull(root);
//            Assert.Equal(BvhNames.Left_Wrist, root.Name);
//        }

//        [Fact]
//        public void GetJoint_ValidId_ShouldReturnCorrectJoint()
//        {
//            var root = _adapter.GetRoot(HandTypes.Left);

//            QSD_Client_plugin.Models.Joint joint = _adapter.GetJoint("ThumbTip");


//            Assert.NotNull(joint);
//            Assert.Equal(BvhNames.Left_Thumb_Tip, joint.Name);
//        }

//        [Fact]
//        public void GetJoint_InvalidId_ShouldThrowKeyNotFoundException()
//        {
//            var ex = Assert.Throws<KeyNotFoundException>(() => _adapter.GetJoint("InvalidID"));
//            Assert.Equal("Joint with ID 'InvalidID' not found.", ex.Message);
//        }

//        [Fact]
//        public void GetJoints_ShouldReturnAllJoints()
//        {
//            var root = _adapter.GetRoot(HandTypes.Left);

//            var joints = _adapter.joints;

//            Assert.NotNull(joints);
//            Assert.True(joints.ContainsKey("Wrist"));
//            Assert.True(joints.ContainsKey("ThumbTip"));
//            Assert.Equal(BvhNames.Left_Wrist, joints["Wrist"].Name);
//        }

//        [Fact]
//        public void CreateRoot_ShouldPopulateAllFingerJoints()
//        {
//            var root = _adapter.GetRoot(HandTypes.Left);
//            var joints = _adapter.joints;

//            Assert.Equal(25, joints.Count); 

//            Assert.True(joints.ContainsKey("ThumbTip"));
//            Assert.Equal(BvhNames.Left_Thumb_Tip, joints["ThumbTip"].Name);

//            Assert.True(joints.ContainsKey("IndexTip"));
//            Assert.Equal(BvhNames.Left_Index_Tip, joints["IndexTip"].Name);

//            Assert.True(joints.ContainsKey("MiddleTip"));
//            Assert.Equal(BvhNames.Left_Middle_Tip, joints["MiddleTip"].Name);
//        }
//    }
//}

