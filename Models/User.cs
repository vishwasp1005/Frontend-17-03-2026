using System.Text.Json.Serialization;

namespace CMSFrontend.Models
{
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string ClinicId { get; set; }
    }

    public class AdminCreateUserRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }

        [JsonPropertyName("role")]
        public string Role { get; set; }
    }

    public class ClinicInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int TotalUsers { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalReceptionists { get; set; }
        public int TotalPatients { get; set; }
    }
}
