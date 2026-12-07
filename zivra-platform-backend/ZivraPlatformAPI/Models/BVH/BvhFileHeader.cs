using _24s1_qsd_server.Exceptions;
using _24s1_qsd_server.Exceptions.BvhFile;
using System.Text.RegularExpressions;

namespace ZivraPlatformAPI.Models.BVH
{
    public class BvhFileHeader
    {
        public string Data { get; set; }

        public BvhFileHeader(string data)
        {
            // Validate header
           
            if (string.IsNullOrWhiteSpace(data) || !data.StartsWith("HIERARCHY"))
            {
                throw new BvhFileBadHeaderException();
            }

            var rootNodeRegex = new Regex(@"ROOT\s+[\S\s]+\s*{");
            if (!rootNodeRegex.IsMatch(data))
            {
                throw new BvhFileBadHeaderException();
            }

            var jointRegex = new Regex(@"OFFSET\s+[+-]?\d+(\.\d+)?\s+[+-]?\d+(\.\d+)?\s+[+-]?\d+(\.\d+)?\s*CHANNELS\s+[+-]?\d+(\.\d+)?(\s+[+-]?\d+(\.\d+)?)*\s+[A-Za-z]+");
            if (!jointRegex.IsMatch(data))
            {
                throw new BvhFileBadHeaderException();
            }

            if (!data.Contains("MOTION"))
            {
                throw new BvhFileBadHeaderException();
            }

            var motionRegex = new Regex(@"MOTION\s*Frames:\s*\d+\s*Frame Time:\s*[0-9]*\.?[0-9]+");
            if (!motionRegex.IsMatch(data))
            {
                throw new BvhFileBadHeaderException();
            }

            Data = data;
        }
    }
}
