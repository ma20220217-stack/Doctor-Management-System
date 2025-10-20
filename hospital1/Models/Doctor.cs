namespace hospital1.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}

