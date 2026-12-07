using _24s1_qsd_server.Exceptions;
using _24s1_qsd_server.Exceptions.BvhFile;
using ZivraPlatformAPI.Interfaces;
using ZivraPlatformAPI.Models.BVH;
using System.Linq;
using System.Text.RegularExpressions;

namespace ZivraPlatformAPI.Models.BVH
{
    public class BvhFileImplementation : BvhFile
    {
        protected List<List<float>> frames = [];

        public BvhFileImplementation(BvhFileHeader header) : base(header) { }

        override public void AddFrame(string frameData)
        {
            var frameValues = frameData
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(value => float.Parse(value, System.Globalization.CultureInfo.InvariantCulture))
                .ToList();

            lock (framesLock)
            {
                frames.Add(frameValues);
            }


            header.Data = System.Text.RegularExpressions.Regex.Replace(header.Data, @"Frames:\s*(\d+)", match =>
            {
                int currentFrameCount = int.Parse(match.Groups[1].Value);
                return $"Frames: {currentFrameCount + 1}";
            });
        }

        private readonly object framesLock = new object();

        override public string ToString()
        {
            lock (framesLock)
            {
                var formattedFrames = frames
                    .Select(frame => string.Join(" ", frame.Select(f =>
                        f == 0 ? "0" : f.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture))));
                return header.Data + '\n' + string.Join('\n', formattedFrames);
            }
        }

        override public List<List<float>> GetFrames()
        {
            return frames;
        }

        override public BvhFileHeader GetHeader()
        {
            return header;
        }

        static public BvhFile FromFile(string file)
        {
            file = file.TrimEnd('\r', '\n', ' ');
            var lines = file.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            var frameDataRegex = new Regex(@"^Frame Time:\s+[0-9]*[.,]?[0-9]+$");
            int frameStartIndex = Array.FindIndex(lines, frameDataRegex.IsMatch) + 1;

            BvhFileHeader header = new BvhFileHeader(string.Join('\n', lines.Take(frameStartIndex)));
            List<string> frames = lines.Skip(frameStartIndex).ToList();

            BvhFile bvhFile = new BvhFileImplementation(header);
            frames.ForEach(frame => bvhFile.AddFrame(frame));

            return bvhFile;
        }
    }
}
