namespace CMSFrontend.Models
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public UserInfo User { get; set; }
    }

    public class UserInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string ClinicCode { get; set; }
    }
}
