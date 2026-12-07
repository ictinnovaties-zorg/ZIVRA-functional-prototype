using ZivraPlatformAPI.Models.BVH;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;

namespace ZivraPlatformAPI.Models.BVH
{
    public abstract class BvhFile
    {
        protected BvhFileHeader header;

        protected BvhFile(BvhFileHeader header) { this.header = header; }

        abstract public BvhFileHeader GetHeader();

        abstract public void AddFrame(string frameData);

        abstract public List<List<float>> GetFrames();

        abstract override public string ToString();
    }
}
