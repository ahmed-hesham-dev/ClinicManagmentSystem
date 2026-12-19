using System.Text.Json.Serialization;

namespace ClinicManagmentSystem.Entities
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DoctorTitle
    {
        Consultant,
        Specialist,
        Resident
    }
}
