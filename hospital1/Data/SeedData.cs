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
                context.Database.Migrate();

                context.Doctors.RemoveRange(context.Doctors);
                context.Appointments.RemoveRange(context.Appointments);
                context.SaveChanges();


                context.Doctors.AddRange(
                  
                    new Doctor { Name = "Dr. Moustafa Abdelaliem", Specialization = "Internal Medicine", ImageUrl = "doc4.jpg" },
                    new Doctor { Name = "Dr. Jessy Emad", Specialization = "Ophthalmology", ImageUrl = "doc8.jpg" },
                    new Doctor { Name = "Dr. Ahmed Khaled", Specialization = "Orthopedics", ImageUrl = "doc5.jpg" },
                    new Doctor { Name = "Dr. Sylvia Victor", Specialization = "Otolaryngology", ImageUrl = "doc9.jpg" },
                    new Doctor { Name = "Dr. Ahmed Khattab", Specialization = "Internal Medicine", ImageUrl = "doc5.jpg" },
                    new Doctor { Name = "Dr. Kareem Hany", Specialization = "Dermatology", ImageUrl = "doc1.jpg" },
                    new Doctor { Name = "Dr. Heba Gamal", Specialization = "Otolaryngology", ImageUrl = "doc11.jpg" },
                    new Doctor { Name = "Dr. Nadia", Specialization = "Neurology", ImageUrl = "doc3.jpg" },
                    new Doctor { Name = "Dr. Hala", Specialization = "Ophthalmology", ImageUrl = "doc2.jpg" },
                    new Doctor { Name = "Dr. Sara", Specialization = "Cardiology", ImageUrl = "doc5.jpg" },
                    new Doctor { Name = "Dr. Mohamed Ali", Specialization = "Pediatrics", ImageUrl = "doc1.jpg" },
                    new Doctor { Name = "Dr. Rania Samir", Specialization = "Gynecology", ImageUrl = "doc2.jpg" },
                    new Doctor { Name = "Dr. Omar Hassan", Specialization = "Surgery", ImageUrl = "doc4.jpg" },
                    new Doctor { Name = "Dr. Laila Mahmoud", Specialization = "Psychiatry", ImageUrl = "doc3.jpg" },
                    new Doctor { Name = "Dr. Youssef Ahmed", Specialization = "Urology", ImageUrl = "doc5.jpg" },
                    new Doctor { Name = "Dr. Nourhan Said", Specialization = "Dentistry", ImageUrl = "doc2.jpg" },
                    new Doctor { Name = "Dr. Karim Samy", Specialization = "Radiology", ImageUrl = "doc4.jpg" },
                    new Doctor { Name = "Dr. Fatma Ibrahim", Specialization = "Endocrinology", ImageUrl = "doc1.jpg" }
                );

                context.SaveChanges();
               
            }
        }
    }
}