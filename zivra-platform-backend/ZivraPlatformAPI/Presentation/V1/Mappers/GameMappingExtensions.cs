using ZivraPlatformAPI.Models.DTO.Game;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Presentation.V1.Requests;

namespace ZivraPlatformAPI.Presentation.V1.Mappers;

public static class GameMappingExtensions
{
    public static AddGameDTO ToDTO(this AddGameRequestV1 request)
    {
        return new AddGameDTO
        {
            GameName = request.GameName,
            Publisher = request.Publisher,
            HighReferenceValue = request.HighReferenceValue,
            HighReferenceValueUnit = request.HighReferenceValueUnit,
            LowReferenceValue = request.LowReferenceValue,
            LowReferenceValueUnit = request.LowReferenceValueUnit,

            MetricDefinitions = request.MetricDefinitions
                .Select(m => new MetricDefinitionDTO
                {
                    Name = m.Name,
                    Type = (Models.Enum.MetricType)m.Type
                }).ToList(),

            TrackedBones = request.TrackedBones
                .Select(tb => new TrackedBoneDTO
                {
                    InGameBoneName = tb.InGameBoneName,
                    StandardizedBoneName = tb.StandardizedBoneName
                }).ToList()
        };
    }

    public static StartGameDTO ToDTO(this StartGameRequestV1 request)
    {
        return new StartGameDTO
        {
            gameid = request.gameid,
            Category = request.Category,
            Code = request.Code,
            Device = request.Device,
            BodySite = request.BodySite,

            GameName = request.GameName,
            Publisher = request.Publisher,
            LowReferenceValue = request.LowReferenceValue,
            LowReferenceValueUnit = request.LowReferenceValueUnit,
            HighReferenceValue = request.HighReferenceValue,
            HighReferenceValueUnit = request.HighReferenceValueUnit,

            MetricDefinitions = request.MetricDefinitions
                .Select(m => new MetricDefinition
                {
                    Name = m.Name,
                    Type = (Models.Enum.MetricType)m.Type
                }).ToList(),

            TrackedBones = request.TrackedBones
                .Select(b => new TrackedBone
                {
                    InGameBoneName = b.InGameBoneName,
                    StandardizedBoneName = b.StandardizedBoneName
                }).ToList()
        };
    }

    public static AddGameDTO ToAddGameDTO(this StartGameRequestV1 request)
        {
            return new AddGameDTO
            {
                GameName = request.GameName,
                Publisher = request.Publisher,
                LowReferenceValue = request.LowReferenceValue,
                LowReferenceValueUnit = request.LowReferenceValueUnit,
                HighReferenceValue = request.HighReferenceValue,
                HighReferenceValueUnit = request.HighReferenceValueUnit,

                MetricDefinitions = request.MetricDefinitions
                    .Select(m => new MetricDefinitionDTO
                    {
                        Name = m.Name,
                        Type = (MetricType)m.Type
                    }).ToList(),

                TrackedBones = request.TrackedBones
                    .Select(b => new TrackedBoneDTO
                    {
                        InGameBoneName = b.InGameBoneName,
                        StandardizedBoneName = b.StandardizedBoneName
                    }).ToList()
            };
        }
}
