namespace QSD_Client_plugin.Models.Dto;

public class FramesDto
{
    public FramesDto(Guid BVH, List<List<string>> motions)
    {
        this.BVH = BVH;
        FrameData = motions;
    }

    public Guid BVH { get; set; }
    public List<List<string>> FrameData { get; set; }
}