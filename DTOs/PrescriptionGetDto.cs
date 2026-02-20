namespace WebApplication3.DTOs
{
    public class PrescriptionGetDto
    {
        public int IdPrescription { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDate { get; set; }
        public string PatientFullName { get; set; }
        public string DoctorFullName { get; set; }
        public ICollection<MedicamentGetDto> Medicaments { get; set; } = new List<MedicamentGetDto>();
    }
}
