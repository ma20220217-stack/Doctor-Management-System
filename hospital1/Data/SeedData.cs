using hospital1.Models;
using Microsoft.EntityFrameworkCore;

namespace hospital1.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new hospital1Context(
                serviceProvider.GetRequiredService<DbContextOptions<hospital1Context>>()))
            {
                //لو فيه دكاترة بالفعل، متعملش حاجة
                //if (context.Doctors.Any())
                //{
                //    return;
                //}

                //context.Doctors.AddRange(
                //    new Doctor
                //    {
                //        Name = "Dr. Moustafa Abdelaliem",
                //        Specialization = "Cardiology",
                //        ImageUrl = "wwwroot/images/doctors/doc1.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Jessy Emad",
                //        Specialization = "Dermatology",
                //        ImageUrl = "/images/doctors/doc2.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Sylvia Victor",
                //        Specialization = "Neurology",
                //        ImageUrl = "/images/doctors/doc3.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Ahmed Khattab",
                //        Specialization = "Pediatrics",
                //        ImageUrl = "/images/doctors/doc4.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Kareem Hany",
                //        Specialization = "Orthopedics",
                //        ImageUrl = "/images/doctors/doc5.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Heba Gamal",
                //        Specialization = "Ophthalmology",
                //        ImageUrl = "/images/doctors/doc6.jpg"
                //    },
                //new Doctor
                //{
                //    Name = "Dr. Moustafa Abdelaliem",
                //    Specialization = "Cardiology",
                //    ImageUrl = "wwwroot/images/doctors/doc1.jpg"
                //},
                //    new Doctor
                //    {
                //        Name = "Dr. Jessy Emad",
                //        Specialization = "Dermatology",
                //        ImageUrl = "/images/doctors/doc2.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Sylvia Victor",
                //        Specialization = "Neurology",
                //        ImageUrl = "/images/doctors/doc3.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Ahmed Khattab",
                //        Specialization = "Pediatrics",
                //        ImageUrl = "/images/doctors/doc4.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Kareem Hany",
                //        Specialization = "Orthopedics",
                //        ImageUrl = "/images/doctors/doc5.jpg"
                //    },
                //    new Doctor
                //    {
                //        Name = "Dr. Heba Gamal",
                //        Specialization = "Ophthalmology",
                //        ImageUrl = "/images/doctors/doc6.jpg"
                //    }

                //); 
                context.Doctors.AddRange(
    new Doctor
    {
        Name = "Dr. Moustafa Abdelaliem",
        Specialization = "Cardiology",
        ImageUrl = "/images/doctors/doc1.jpg"
    },
    new Doctor
    {
        Name = "Dr. Jessy Emad",
        Specialization = "Dermatology",
        ImageUrl = "/images/doctors/doc2.jpg"
    },
    new Doctor
    {
        Name = "Dr. Sylvia Victor",
        Specialization = "Neurology",
        ImageUrl = "/images/doctors/doc3.jpg"
    },
    new Doctor
    {
        Name = "Dr. Ahmed Khattab",
        Specialization = "Pediatrics",
        ImageUrl = "/images/doctors/doc4.jpg"
    },
    new Doctor
    {
        Name = "Dr. Kareem Hany",
        Specialization = "Orthopedics",
        ImageUrl = "/images/doctors/doc5.jpg"
    },
    new Doctor
    {
        Name = "Dr. Heba Gamal",
        Specialization = "Ophthalmology",
        ImageUrl = "/images/doctors/doc6.jpg"
    },
        new Doctor
        {
            Name = "Dr. Moustafa Abdelaliem",
            Specialization = "Cardiology",
            ImageUrl = "/images/doctors/doc1.jpg"
        },
    new Doctor
    {
        Name = "Dr. Jessy Emad",
        Specialization = "Dermatology",
        ImageUrl = "/images/doctors/doc2.jpg"
    },
    new Doctor
    {
        Name = "Dr. Sylvia Victor",
        Specialization = "Neurology",
        ImageUrl = "/images/doctors/doc3.jpg"
    },
    new Doctor
    {
        Name = "Dr. Ahmed Khattab",
        Specialization = "Pediatrics",
        ImageUrl = "/images/doctors/doc4.jpg"
    },
    new Doctor
    {
        Name = "Dr. Kareem Hany",
        Specialization = "Orthopedics",
        ImageUrl = "/images/doctors/doc5.jpg"
    },
    new Doctor
    {
        Name = "Dr. Heba Gamal",
        Specialization = "Ophthalmology",
        ImageUrl = "/images/doctors/doc6.jpg"
    }
);

                context.SaveChanges();
            }
        }
    }
}