using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractSystem.Models
{
    public class Claims
    {
        [Key]
        [Required(ErrorMessage = "Lecturer ID is required")]
        [Display(Name = "Lecturer ID")]
        public int LecturerID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name cannot contain numbers or special characters")]
        [Display(Name = "First Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Surname cannot contain numbers or special characters")]
        [Display(Name = "Last Name")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [DataType(DataType.Currency)]
        [Range(0.01, 1000, ErrorMessage = "Hourly rate must be between 0.01 and 1000")]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        [Required(ErrorMessage = "Hours worked is required")]
        [Range(20, 100, ErrorMessage = "Hours worked must be between 20 and 100 (monthly max)")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        // Auto-calculation
        [Display(Name = "Total Amount")]
        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Claim name is required")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Claim name cannot contain numbers or special characters")]
        [Display(Name = "Claim Name")]
        public string ClaimName { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        // Upload files
        [NotMapped]
        [MaxFileSize(10 * 1024 * 1024)]
        [AllowedExtensions(new string[] { ".pdf", ".doc", ".docx", ".jpg", ".png" })]
        [Display(Name = "Supporting Document")]
        public IFormFile? ClaimFile { get; set; }

        [StringLength(255)]
        public string? AttachFile { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [Display(Name = "Submission Date")]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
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

    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;
        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName);
                if (!_extensions.Contains(extension.ToLower()))
                {
                    return new ValidationResult($"Allowed file types: {string.Join(", ", _extensions)}");
                }
            }
            return ValidationResult.Success;
        }
    }
}