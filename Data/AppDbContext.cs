using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.Data
{
    public class AppDbContext : DbContext 
    {
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionMedicament> PrescriptionMedicaments { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PrescriptionMedicament>().HasKey(pm => new { pm.IdPrescription, pm.IdMedicament });

            var doctors = new List<Doctor>
            {
                new ()
                {
                    IdDoctor = 1,
                    FirstName = "Jan",
                    LastName = "Kowalski",
                    Email = "jan.kowalski@przychodnia.pl"
                },
                new ()
                {
                    IdDoctor = 2,
                    FirstName = "Anna",
                    LastName = "Nowak",
                    Email = "anna.nowak@przychodnia.pl"
                }
            };

            var patients = new List<Patient>
            {
                new ()
                {
                    IdPatient = 1,
                    FirstName = "Tomasz",
                    LastName = "Wojcik",
                    Birthdate = new DateTime(1990, 5, 12)
                },
                new ()
                {
                    IdPatient = 2,
                    FirstName = "Katarzyna",
                    LastName = "Zielinska",
                    Birthdate = new DateTime(1985, 11, 23)
                }
            };

            var medicaments = new List<Medicament>
            {
                new ()
                {
                    IdMedicament = 1,
                    Name = "Ibuprom",
                    Description = "Przeciwbolowy",
                    Type = "Kapsulki"
                },
                new ()
                {
                    IdMedicament = 2,
                    Name = "Amotaks",
                    Description = "Antybiotyk",
                    Type = "Syrop"
                },
                new ()
                {
                    IdMedicament = 3,
                    Name = "Witamina C",
                    Description = "Suplement",
                    Type = "Tabletki"
                }
            };

            var prescriptions = new List<Prescription>
            {
                new ()
                {
                    IdPrescription = 1,
                    Date = new DateTime(2026, 2, 10),
                    DueDate = new DateTime(2026, 3, 10), 
                    IdDoctor = 1,
                    IdPatient = 1
                },
                new ()
                {
                    IdPrescription = 2,
                    Date = new DateTime(2025, 1, 10),
                    DueDate = new DateTime(2025, 2, 10), 
                    IdDoctor = 2,
                    IdPatient = 2
                },
                new ()
                {
                    IdPrescription = 3,
                    Date = new DateTime(2026, 2, 15),
                    DueDate = new DateTime(2026, 3, 15), 
                    IdDoctor = 1,
                    IdPatient = 2
                }
            };

            var prescriptionMedicaments = new List<PrescriptionMedicament>
            {
                new ()
                {
                    IdPrescription = 1,
                    IdMedicament = 1,
                    Dose = 2,
                    Details = "Dwa razy dziennie"
                },
                new ()
                {
                    IdPrescription = 1,
                    IdMedicament = 2,
                    Dose = 1,
                    Details = "Rano po jedzeniu"
                },
                new ()
                {
                    IdPrescription = 2,
                    IdMedicament = 3,
                    Dose = 1,
                    Details = "Jedna tabletka dziennie"
                },
                new ()
                {
                    IdPrescription = 3,
                    IdMedicament = 1,
                    Dose = 1,
                    Details = "Doraznie w razie bolu"
                }
            };

            modelBuilder.Entity<Doctor>().HasData(doctors);
            modelBuilder.Entity<Patient>().HasData(patients);
            modelBuilder.Entity<Prescription>().HasData(prescriptions);
            modelBuilder.Entity<Medicament>().HasData(medicaments);
            modelBuilder.Entity<PrescriptionMedicament>().HasData(prescriptionMedicaments);
        }
    }
}
