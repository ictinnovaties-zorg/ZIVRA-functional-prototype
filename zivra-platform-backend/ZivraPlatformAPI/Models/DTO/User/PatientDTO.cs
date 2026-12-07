namespace ZivraPlatformAPI.Models.DTO.User
{
    public class PatientDTO
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsTreatmentPaused { get; set; }
    }
}
