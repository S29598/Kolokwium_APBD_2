using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Models
{
    [Table("PrescriptionMedicament")]
    [PrimaryKey(nameof(IdPrescription), nameof(IdMedicament))]
    public class PrescriptionMedicament
    {
       public int IdPrescription { get; set; }
       [ForeignKey(nameof(IdPrescription))]
       public Prescription Prescription { get; set; }

       public int IdMedicament { get; set; }
       [ForeignKey(nameof(IdMedicament))]
       public Medicament Medicament { get; set; }

       public int Dose { get; set; }

       [Required]
       [MaxLength(100)]
       public string Details { get; set; }
    }
}
