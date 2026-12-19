namespace ClinicManagmentSystem.Entities
{
    public class BaseEntities<T>
    {
        public T id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now; 
    }
}
