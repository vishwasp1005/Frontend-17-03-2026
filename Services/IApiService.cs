using CMSFrontend.Models;

namespace CMSFrontend.Services
{
    public interface IApiService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<List<Appointment>> GetMyAppointmentsAsync();
        Task<Appointment> GetAppointmentAsync(string appointmentId);
        Task<Appointment> BookAppointmentAsync(BookAppointmentRequest request);
        Task<List<QueueEntry>> GetDailyQueueAsync(string date);
        Task<bool> UpdateQueueStatusAsync(string queueId, QueueUpdateRequest request);
        Task<List<DoctorQueueItem>> GetDoctorQueueAsync();
        Task<bool> AddPrescriptionAsync(string appointmentId, AddPrescriptionRequest request);
        Task<bool> AddReportAsync(string appointmentId, AddReportRequest request);
        Task<List<Prescription>> GetMyPrescriptionsAsync();
        Task<List<Report>> GetMyReportsAsync();
        Task<ClinicInfo> GetClinicInfoAsync();
        Task<List<User>> GetUsersAsync();
        Task<User> CreateUserAsync(AdminCreateUserRequest request);
        void SetToken(string token);
        string GetToken();
        void ClearToken();
    }
}
