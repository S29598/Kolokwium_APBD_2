using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.DTOs;

namespace WebApplication3.Services
{
    public interface IDbService 
    {
        Task<PrescriptionGetDto> GetPrescriptionWithMedicamentsAsync(int idPrescription);
    }

    public class DbService(AppDbContext data) : IDbService
    {
        public async Task<PrescriptionGetDto> GetPrescriptionWithMedicamentsAsync(int idPrescription) 
        {
            var prescription = await data.Prescriptions
                .Where(p => p.IdPrescription == idPrescription)
                .Select(p => new PrescriptionGetDto
                {
                    IdPrescription = p.IdPrescription,
                    Date = p.Date,
                    DueDate = p.DueDate,
                    PatientFullName = p.Patient.FirstName + " " + p.Patient.LastName,
                    DoctorFullName = p.Doctor.FirstName + " " + p.Doctor.LastName,
                    Medicaments = p.PrescriptionMedicaments
                        .OrderBy(pm => pm.Medicament.Name)
                        .Select(pm => new MedicamentGetDto
                        {
                            Name = pm.Medicament.Name,
                            Dose = pm.Dose,
                            Details = pm.Details
                        }).ToList()
                }).FirstOrDefaultAsync();

            if (prescription == null)
                throw new Exception($"Prescription with id : {idPrescription} does not exist in the database.");

            return prescription;
        }
    }
}
