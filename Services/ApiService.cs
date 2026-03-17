using CMSFrontend.Models;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;


namespace CMSFrontend.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string BaseUrl = "https://cmsback.sampaarsh.cloud";

        public ApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/auth/login", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(responseContent);
                    return loginResponse;
                }

                throw new Exception($"Login failed: {responseContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Login error: {ex.Message}", ex);
            }
        }

        public async Task<List<Appointment>> GetMyAppointmentsAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("/appointments/my");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var appointments = JsonConvert.DeserializeObject<List<Appointment>>(content);
                    return appointments ?? new List<Appointment>();
                }

                throw new Exception($"Failed to get appointments: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting appointments: {ex.Message}", ex);
            }
        }

        public async Task<Appointment> GetAppointmentAsync(string appointmentId)
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync($"/appointments/{appointmentId}");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var appointment = JsonConvert.DeserializeObject<Appointment>(content);
                    return appointment;
                }

                throw new Exception($"Failed to get appointment: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting appointment: {ex.Message}", ex);
            }
        }

        public async Task<Appointment> BookAppointmentAsync(BookAppointmentRequest request)
        {
            try
            {
                SetAuthorizationHeader();
                var content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/appointments", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var appointment = JsonConvert.DeserializeObject<Appointment>(responseContent);
                    return appointment;
                }

                throw new Exception($"Failed to book appointment: {responseContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error booking appointment: {ex.Message}", ex);
            }
        }

        public async Task<List<QueueEntry>> GetDailyQueueAsync(string date)
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync($"/queue?date={date}");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var queue = JsonConvert.DeserializeObject<List<QueueEntry>>(content);
                    return queue ?? new List<QueueEntry>();
                }

                throw new Exception($"Failed to get queue: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting queue: {ex.Message}", ex);
            }
        }

        public async Task<bool> UpdateQueueStatusAsync(string queueId, QueueUpdateRequest request)
        {
            try
            {
                SetAuthorizationHeader();
                var content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PatchAsync($"/queue/{queueId}", content);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to update queue: {responseContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating queue: {ex.Message}", ex);
            }
        }

        public async Task<List<DoctorQueueItem>> GetDoctorQueueAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("/doctor/queue");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var queue = JsonConvert.DeserializeObject<List<DoctorQueueItem>>(content);
                    return queue ?? new List<DoctorQueueItem>();
                }

                throw new Exception($"Failed to get doctor queue: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting doctor queue: {ex.Message}", ex);
            }
        }

        public async Task<bool> AddPrescriptionAsync(string appointmentId, AddPrescriptionRequest request)
        {
            SetAuthorizationHeader();

            var response = await _httpClient.PostAsJsonAsync(
                $"/prescriptions/{appointmentId}",
                request
            );

            if (response.IsSuccessStatusCode)
                return true;

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to add prescription: {error}");
        }

        public async Task<bool> AddReportAsync(string appointmentId, AddReportRequest request)
        {
            SetAuthorizationHeader();

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"/reports/{appointmentId}", content);

            if (response.IsSuccessStatusCode)
                return true;

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to add report: {error}");
        }

        public async Task<List<Prescription>> GetMyPrescriptionsAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("/prescriptions/my");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var prescriptions = JsonConvert.DeserializeObject<List<Prescription>>(content);
                    return prescriptions ?? new List<Prescription>();
                }

                throw new Exception($"Failed to get prescriptions: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting prescriptions: {ex.Message}", ex);
            }
        }

        public async Task<List<Report>> GetMyReportsAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("/reports/my");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var reports = JsonConvert.DeserializeObject<List<Report>>(content);
                    return reports ?? new List<Report>();
                }

                throw new Exception($"Failed to get reports: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting reports: {ex.Message}", ex);
            }
        }

        public async Task<ClinicInfo> GetClinicInfoAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("/admin/clinic");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var clinicInfo = JsonConvert.DeserializeObject<ClinicInfo>(content);
                    return clinicInfo;
                }

                throw new Exception($"Failed to get clinic info: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting clinic info: {ex.Message}", ex);
            }
        }

        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                SetAuthorizationHeader();
                var response = await _httpClient.GetAsync("/admin/users");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var users = JsonConvert.DeserializeObject<List<User>>(content);
                    return users ?? new List<User>();
                }

                throw new Exception($"Failed to get users: {content}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting users: {ex.Message}", ex);
            }
        }

        public async Task<User> CreateUserAsync(AdminCreateUserRequest request)
        {
            try
            {
                SetAuthorizationHeader();

                var response = await _httpClient.PostAsJsonAsync("/admin/users", request);

                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var user = System.Text.Json.JsonSerializer.Deserialize<User>(responseContent);
                    return user;
                }

                throw new Exception($"Failed to create user: {responseContent}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating user: {ex.Message}", ex);
            }
        }

        public void SetToken(string token)
        {
            if (_httpContextAccessor?.HttpContext?.Session != null)
            {
                _httpContextAccessor.HttpContext.Session.SetString("AuthToken", token);
            }
        }

        public string GetToken()
        {
            if (_httpContextAccessor?.HttpContext?.Session != null)
            {
                return _httpContextAccessor.HttpContext.Session.GetString("AuthToken");
            }
            return null;
        }

        public void ClearToken()
        {
            if (_httpContextAccessor?.HttpContext?.Session != null)
            {
                _httpContextAccessor.HttpContext.Session.Remove("AuthToken");
            }
        }

        private void SetAuthorizationHeader()
        {
            var token = GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}
