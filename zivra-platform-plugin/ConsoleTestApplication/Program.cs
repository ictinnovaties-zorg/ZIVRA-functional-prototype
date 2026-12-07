using Newtonsoft.Json;
using QSD_Client_plugin.communication;
using QSD_Client_plugin.Enums;
using QSD_Client_plugin.models;
using QSD_Client_plugin.Models;
using System.Drawing;
using QSD_Client_plugin.Enums;
using QSD_Client_plugin.Models.Adapters.Hands;
using QSD_Client_plugin.Models.Dto;
using QSD_Client_plugin.Services;

/*
var left = "Left";
var test = new XRHandsAdapter();
Console.WriteLine(JsonConvert.SerializeObject(test.GetRoot(QSD_Client_plugin.Enums.HandTypes.Left)));

*/

ZivraClient zivraClient = new ZivraClient(new Guid(), new Guid(), "default/path");
await zivraClient.Login("guusnijhuis2714@gmail.com", "Password10!");

var startGameDTO = new StartGameDTO(
    gameName: "VR",
    publisher: "Guus Nijhuis",
    lowReferenceValue: "10",
    lowReferenceValueUnit: "Jumps",
    highReferenceValue: "20",
    highReferenceValueUnit: "Jumps",
    metricDefinitions: new List<MetricDefinitionDTO>
    {
        new MetricDefinitionDTO
        {
            Name = "Balloons Popped",
            Type = MetricType.Integer,
        }
    },
    trackedBones: new List<TrackedBone>
    {
        new TrackedBone("Head", BvhNames.Head),
        new TrackedBone("LeftHand", BvhNames.Left_Hand),
        new TrackedBone("RightHand", BvhNames.Right_Hand),
        new TrackedBone("LeftFoot", BvhNames.Left_Foot),
        new TrackedBone("RightFoot", BvhNames.Right_Foot)
    }
)
{
    GameId = 99,
    Category = "VR",
    Code = "VR",
    Device = "Oculus Quest 2",
    BodySite = "Head"
};

try
{
    await zivraClient.StartGame(startGameDTO);
}
catch (Exception ex)
{
    Console.WriteLine($"Error starting game: {ex.Message}");
}
