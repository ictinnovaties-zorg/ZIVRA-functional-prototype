namespace ZivraPlatformAPI.Models.Entity
{
    public class GameTrackedBone
    {
        public int Id { get; set; }
        public Game Game { get; set; }
        public string InGameBoneName { get; set; }
        public string StandardizedBoneName { get; set; }
    }
}
