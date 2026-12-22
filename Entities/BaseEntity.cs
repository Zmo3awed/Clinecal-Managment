namespace Clinecal_Managment.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; } = default!;
        public int IsDeleted { get; set; }



    }
}
