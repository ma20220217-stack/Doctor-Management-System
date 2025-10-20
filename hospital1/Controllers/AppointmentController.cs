using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hospital1.Data;
using hospital1.Models;

namespace hospital1.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly hospital1Context _context;

        public AppointmentController(hospital1Context context)
        {
            _context = context;
        }

        // -------------------------------
        // عرض الأطباء مع البحث والفلترة (Book)
        // -------------------------------
        public async Task<IActionResult> Book(string? search, string? specialization, int page = 1)
        {
            int pageSize = 6;
            var query = _context.Doctors.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(d => d.Name.Contains(search));

            if (!string.IsNullOrEmpty(specialization))
                query = query.Where(d => d.Specialization.Contains(specialization));

            var doctors = await query
                .OrderBy(d => d.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(doctors);
        }

        // -------------------------------
        // صفحة إتمام الحجز (GET)
        // -------------------------------
        public async Task<IActionResult> Complete(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
                return NotFound();

            return View(doctor);
        }

        // -------------------------------
        // تأكيد الحجز (POST)
        // -------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int doctorId, string patientName, DateTime appointmentDate, TimeSpan appointmentTime)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor == null)
                return NotFound();

            if (string.IsNullOrEmpty(patientName))
            {
                ModelState.AddModelError("", "Patient name is required.");
                return View(doctor);
            }

            // تحقق من الأيام المسموحة (الأحد إلى الخميس)
            if (appointmentDate.DayOfWeek == DayOfWeek.Friday || appointmentDate.DayOfWeek == DayOfWeek.Saturday)
            {
                ModelState.AddModelError("", "Appointments are not available on Friday or Saturday.");
                return View(doctor);
            }

            // تحقق من التوقيت (8:00 AM – 5:00 PM)
            if (appointmentTime < new TimeSpan(8, 0, 0) || appointmentTime > new TimeSpan(17, 0, 0))
            {
                ModelState.AddModelError("", "Appointments must be between 08:00 AM and 05:00 PM.");
                return View(doctor);
            }

            // تأكد إن الوقت مش محجوز قبل كده
            bool isTaken = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDate.Date == appointmentDate.Date &&
                a.AppointmentTime == appointmentTime);

            if (isTaken)
            {
                ModelState.AddModelError("", "This time slot is already booked. Please select another one.");
                return View(doctor);
            }

            // إنشاء الحجز
            var appointment = new Appointment
            {
                DoctorId = doctorId,
                PatientName = patientName,
                AppointmentDate = appointmentDate,
                AppointmentTime = appointmentTime
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            ViewBag.Success = true;
            return View(doctor);
        }

        // -------------------------------
        // جلب المواعيد المحجوزة لدكتور في يوم معين (AJAX)
        // -------------------------------
        [HttpGet]
        public async Task<IActionResult> GetBookedTimes(int doctorId, DateTime date)
        {
            var times = await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date)
                .Select(a => a.AppointmentTime)
                .ToListAsync();

            var result = times.Select(t => t.ToString(@"hh\:mm")).ToList();
            return Json(result);
        }

        // -------------------------------
        // عرض جميع المواعيد المحجوزة
        // -------------------------------
        public async Task<IActionResult> ViewAll()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToListAsync();

            return View(appointments);
        }
    }
}

