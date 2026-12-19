namespace ClinicManagmentSystem.Entities
{
    public class Clinic : BaseEntities<int>
    {
        //public int id { get; set; }    from baase 
        public string Name { get; set; } 
        public string Specialty { get; set; } 
        public string Location { get; set; } 
        public string Phone { get; set; }
        public bool IsActive { get; set; } = true;

        //relation
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
