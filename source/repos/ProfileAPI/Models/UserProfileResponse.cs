namespace ProfileAPI.Models
{
    public class UserProfileResponse
    {
        public string Status { get; set; } = null!;
        public User user { get; set; } = null!;
        public string Timestamp { get; set; } = null!;
        public string Fact { get; set; } = null!;
    }   
}
