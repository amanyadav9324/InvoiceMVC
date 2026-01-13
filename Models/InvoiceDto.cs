using System.ComponentModel.DataAnnotations;

namespace InvoiceMVC.Models
{
    public class InvoiceDto
    {
        [Required]
        public string Number { get; set; }
        [Required]
        public string Status { get; set; } = "";
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }


        //Service Details
        [Required]
        public string Service { get; set; } = "";
        [Required,Display(Name = "Unit Price")]
        public Decimal UnitPrice { get; set; }
        [Required]
        public int Quantity { get; set; }


        //Client Details
        [Required, Display(Name = "Client Name")]
        public string ClientName { get; set; } = "";
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        [Required, Phone]
        public string Phone { get; set; } = "";
        public string? Address { get; set; }
    }
}
