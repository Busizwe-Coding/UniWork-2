using Microsoft.AspNetCore.Mvc;

namespace ContractSystem.Models
{
    public class InvoiceViewModel
    {
        public int LecturerID { get; set; }
        public string FullName { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string ClaimName { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
