namespace ClinicManagmentSystem.DTOs
{
    public class ClinicDto
    {
        public int id { get; set; }
        public string Name { get; set; } = null;
        public string Specialty { get; set; } = null;
        public string Location { get; set; } = null;
        public string phone { get; set; } = null;
        public bool IsActive { get; set; }
    }
}
