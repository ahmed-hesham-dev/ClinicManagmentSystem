namespace ClinicManagmentSystem.Entities
{
    public class Doctor:BaseEntities<int>
    {
        //public int id { get; set; }  from super
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }

        // relationShip
        public int ClinicId { get; set; } //FK
        public Clinic Clinic { get; set; } = null!;


    }
}
