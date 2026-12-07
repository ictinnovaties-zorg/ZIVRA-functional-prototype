using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using QSD_Client_plugin.communication;
using QSD_Client_plugin.models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QSD_Client_plugin.Services
{
    public class BvhService
    {
        private readonly ZivraApi<string> _zivraAPI;
        public WebSocketClient webSocketClient;

        private readonly Queue<float[]> _capturedFrames = new();
        public Guid? CurrentBvhId;


        public BvhService()
        {
            _zivraAPI = new ZivraApi<string>();
        }
        public async Task<Guid?> SendHierarchyToServer(string hierarchy, float frameTime, int exerciseId, string JwtToken)
        {
            var response = await _zivraAPI.CreateBvhFileEndpoint(hierarchy, frameTime,exerciseId, JwtToken);
            CurrentBvhId = response.bvhId;
            return CurrentBvhId;
        }
        public async Task<string?> SendFrameToServer(string frame)
        {
            if (CurrentBvhId == null)
            {
                Console.WriteLine("Cannot send frame because no BVH hierarchy has been registered yet.");
                return null;
            }

            if (webSocketClient == null)
            {
                Console.WriteLine("Cannot send frame because WebSocket client has not been provided.");
                return null;
            }

            UpdateFrames(frame);

            if (!EnsureConnection())
            {
                Console.WriteLine("WebSocket connection is unavailable. Frame will stay queued until connection is restored.");
                return null;
            }

            if (_capturedFrames.Count == 0)
            {
                return null;
            }

            var motionData = TransformMotiondata(CurrentBvhId);
            var motionString = JsonConvert.SerializeObject(motionData);

            webSocketClient.SendMessage("JSON Update", motionString);
            return motionString;
        }

        /// <summary>
        /// Converts frame into float array and adds it to the queue.
        /// </summary>
        private void UpdateFrames(string frame)
        {
            float[] frameData = frame.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(f => float.Parse(f, CultureInfo.InvariantCulture))
                                 .ToArray();

            _capturedFrames.Enqueue(frameData);
        }

        private object TransformMotiondata(Guid? guid)
        {
            if (_capturedFrames.Count == 0)
            {
                throw new InvalidOperationException("No frames available to transform.");
            }

            var motionDataJson = new
            {
                Id = guid,
                Frames = _capturedFrames.Dequeue(),
            };

            return motionDataJson;
        }

        private bool EnsureConnection()
        {
            if (webSocketClient == null)
            {
                return false;
            }

            if (webSocketClient.IsConnected)
            {
                return true;
            }

            webSocketClient.Connect();
            return webSocketClient.IsConnected;
        }
    }
}
