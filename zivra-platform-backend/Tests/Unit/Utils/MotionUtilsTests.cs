using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Utils;

namespace Tests;

public class MotionUtilsTests
{
    BvhFileHeader bvhHeader;

    [SetUp]
    public void Setup()
    {
        var projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var filePath = Path.Combine(projectDirectory, @"MockData/BvhHeader.txt");

        var bvhFileHeader = File.ReadAllText(filePath);
        bvhHeader = new BvhFileHeader(bvhFileHeader); 
    }
/*
    [Test]
    [TestCase('z', "LeftUpLeg", 9)]
    [TestCase('x', "LeftUpLeg", 10)]
    [TestCase('y', "LeftUpLeg", 11)]
    [TestCase('z', "Neck", 285)]
    [TestCase('x', "Neck", 286)]
    [TestCase('y', "Neck", 287)]

    public void GetBoneFrameIndexPasses(char axis, string boneName, int expectedIndex)
    {
        int index = MotionUtils.getBoneFrameIndex(axis, boneName, bvhHeader);

        Assert.That(index, Is.EqualTo(expectedIndex));
    }*/
}
