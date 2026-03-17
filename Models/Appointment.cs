using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CMSFrontend.Models
{
    public class Appointment
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public Prescription Prescription { get; set; }
        public Report Report { get; set; }
    }



    public class BookAppointmentRequest
    {
        [JsonProperty("appointmentDate")]
        public string AppointmentDate { get; set; }

        [JsonProperty("timeSlot")]
        public string TimeSlot { get; set; }
    }

    public class BookAppointmentViewModel
    {
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; }
    }

    public class Prescription
    {
        public string Id { get; set; }
        public string AppointmentId { get; set; }
        public List<PrescriptionMedicine> Medicines { get; set; }
        public string Notes { get; set; }
    }

    public class PrescriptionMedicine
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("dosage")]
        public string Dosage { get; set; }

        [JsonPropertyName("duration")]
        public string Duration { get; set; }
    }

    public class AddPrescriptionRequest
    {
        [Required]
        [JsonPropertyName("medicines")]
        public List<PrescriptionMedicine> Medicines { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class Report
    {
        public string Id { get; set; }
        public string AppointmentId { get; set; }

        [JsonPropertyName("diagnosis")]
        public string Diagnosis { get; set; }

        [JsonPropertyName("testRecommended")]
        public string TestRecommended { get; set; }

        [JsonPropertyName("remarks")]
        public string Remarks { get; set; }
    }

    public class AddReportRequest
    {
        [Newtonsoft.Json.JsonIgnore]
        public string AppointmentId { get; set; }

        [JsonProperty("diagnosis")]
        public string Diagnosis { get; set; }

        [JsonProperty("testRecommended")]
        public string TestRecommended { get; set; }

        [JsonProperty("remarks")]
        public string Remarks { get; set; }
    }
}
