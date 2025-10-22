using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractSystem.Models
{
    public class Claims
    {
        [Key]
        [Required(ErrorMessage = "Lecturer ID is required")]
        public int LecturerID { get; set; }  // Not auto-incremented

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name cannot contain numbers or special characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Surname cannot contain numbers or special characters")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [DataType(DataType.Currency)]
        public decimal HourlyRate { get; set; }

        [Required(ErrorMessage = "Hours worked is required")]
        public decimal HoursWorked { get; set; }

        [Required(ErrorMessage = "Claim name is required")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Claim name cannot contain numbers or special characters")]
        public string ClaimName { get; set; }

        //upload files
        [NotMapped]
        [MaxFileSize(10 * 1024 * 1024)]
        public IFormFile? ClaimFile { get; set; }

        [StringLength(255)]
        public string? AttachFile { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

    }
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;
        public MaxFileSizeAttribute(int maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null && file.Length > _maxFileSize)
            {
                return new ValidationResult($"File size cannot exceed {_maxFileSize / (1024 * 1024)} MB.");
            }
            return ValidationResult.Success;
        }
    }
}
