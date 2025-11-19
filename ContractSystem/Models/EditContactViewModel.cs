using System.ComponentModel.DataAnnotations;

namespace ContractSystem.Models
{
    public class EditContactViewModel
    {
        public int LecturerID { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

    }
}