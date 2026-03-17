using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace CMSFrontend.Models
{
    public class QueueEntry
    {
        public string Id { get; set; }
        public string AppointmentId { get; set; }

        [JsonPropertyName("patientName")]
        public string PatientName { get; set; }

        public int TokenNumber { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("doctorId")]
        public string DoctorId { get; set; }
    }

    public class QueueUpdateRequest
    {
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class DoctorQueueItem
    {
        public string Id { get; set; }
        public string AppointmentId { get; set; }
        public string PatientName { get; set; }
        public int TokenNumber { get; set; }
        public string Status { get; set; }
    }
}
