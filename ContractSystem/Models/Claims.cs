using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractSystem.Models
{
    public class Claims
    {
        [Key]
        [Required]
        public int LecturerID { get; set; }  // Not auto-incremented

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Surname { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal HourlyRate { get; set; }

        [Required]
        public decimal HoursWorked { get; set; }

        [Required]
        [StringLength(100)]
        public string ClaimName { get; set; }

        //upload files
        [NotMapped]
        public IFormFile? ClaimFile { get; set; }

        [StringLength(255)]
        public string? AttachFile { get; set; }

    }
}
