using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InvoiceMVC.Models
{
    public class Invoice
    {
        
        public int Id { get; set; }

        //paid or Pending
        public string Number { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }


        //Service Details
        public string Service { get; set; } = "";
        [Precision(16, 2)]
        public Decimal UnitPrice { get; set; }
        public int Quantity { get; set; }


        //Client Details
        public string ClientName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
    }
}
