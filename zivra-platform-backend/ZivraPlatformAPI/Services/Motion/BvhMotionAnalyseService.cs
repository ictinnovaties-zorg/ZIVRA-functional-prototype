using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.DTOs;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Motion;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Utils;
using static Azure.Core.HttpHeader;
using static Fhir.Metrics.Metric;

namespace ZivraPlatformAPI.Services.Motion
{
    public partial class BvhMotionAnalyseService(IBvhFileStorageService bvhFileService,
        ILiveService liveService,
        GameManager gameManager,
        List<MotionAnalysisConfig> configs,
        int gameId)
    {
        private readonly IBvhFileStorageService _bvhFileService = bvhFileService;
        private readonly ILiveService _liveService = liveService;
        private readonly GameManager _gameManager = gameManager;
        private readonly int _gameId = gameId;
        private List<MotionAnalysisConfig> _configs = configs;

        //For analyzing a complete bvhfile
        public void AnalyzeBvh(Guid bvhid)
        {
            BvhFile bvhfile = _bvhFileService.GetSingle(bvhid);
            var frames = bvhfile.GetFrames();
            BvhFileHeader header = bvhfile.GetHeader();
            SetBvhBoneNames();
            _configs = MotionUtils.SetBoneIndexMotionAnalysisConfig(_configs, header, frames[1]);
            foreach (var frame in frames)
            {
                //skip first frame
                if (frame.Count == 0)
                {
                    continue;
                }
                FramesUpdateDTO framesUpdateDTO = AnalyzeBvhFrame(frame, header);
                _liveService.InformLiveRecipients(bvhid, framesUpdateDTO.Frames, framesUpdateDTO.Result);
            }
        }

        //TODO: Optimize so that the indexes of the bonenames are saved and are also saved on the liveService session.
        //For analyzing an individual frame.
        public FramesUpdateDTO AnalyzeBvhFrame(List<float> frame, BvhFileHeader header)
        {
            var motionData = new FramesUpdateDTO();
            var factory = new MotionAnalyzerFactory();

            foreach (var config in _configs)
            {
                var analyzer = factory.GetAnalyzer(config.MotionType);
                float value = analyzer.Analyze([.. config.Bones.Select(bone => bone.BvhFileIndex)], frame, header);

                motionData.Result.Add(new MotionResult
                {
                    MotionType = config.MotionType,
                    BoneNames = [.. config.Bones.Select(bone => bone.StandardizedBoneName +" "+ bone.RotationAxis)],
                    Value = value
                });
            }

            motionData.Frames = [.. frame];
            return motionData;
        }

        /// <summary>
        /// Converts the standardized tracked bone names to the bone names used in the bvhfile.
        /// </summary>
        public void SetBvhBoneNames()
        {
            List<GameTrackedBone> gameTrackedBones = _gameManager.GetTrackedBonesAsync(_gameId).Result;

            foreach(var config in _configs)
            {
                foreach (var bone in config.Bones)
                {
                    var trackedBone = gameTrackedBones.FirstOrDefault(b => b.StandardizedBoneName == bone.StandardizedBoneName);
                    if (trackedBone != null)
                    {
                        bone.BvhBoneName = trackedBone.InGameBoneName;
                    }
                    else
                    {
                        throw new ArgumentException($"Tracked bone {bone.StandardizedBoneName} not found.");
                    }
                }
            }
        }
    }
}
