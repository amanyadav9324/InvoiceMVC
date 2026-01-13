using InvoiceMVC.Models;
using InvoiceMVC.Services;
using Microsoft.AspNetCore.Mvc;


namespace InvoiceMVC.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly ApplicationDbContext context;

        public InvoiceController(ApplicationDbContext context)
        {
            this.context = context;
        } 

        //Create the Invoice 
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(InvoiceDto invoiceDto)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var invoice = new Invoice
            {
                Number = invoiceDto.Number,
                Status = invoiceDto.Status,
                IssueDate = invoiceDto.IssueDate,
                DueDate = invoiceDto.DueDate,

                Service = invoiceDto.Service,
                UnitPrice = invoiceDto.UnitPrice,
                Quantity = invoiceDto.Quantity,

                ClientName = invoiceDto.ClientName,
                Email = invoiceDto.Email,
                Phone = invoiceDto.Phone,
                Address = invoiceDto.Address ?? "",
            };

            context.Invoices.Add(invoice);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        //Edit the invoice 
        public IActionResult Edit(int id)
        {

            var invoice = context.Invoices.Find(id);
            if (invoice == null)
            {
                return RedirectToAction("Index");
            }

            var invoiceDto = new InvoiceDto
            {
                Number = invoice.Number,
                Status = invoice.Status,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,

                Service = invoice.Service,
                UnitPrice = invoice.UnitPrice,
                Quantity = invoice.Quantity,

                ClientName = invoice.ClientName,
                Email = invoice.Email,
                Phone = invoice.Phone,
                Address = invoice.Address ?? "",
            };

            ViewBag.InvoiceID = invoice.Id;

            return View(invoiceDto);
        }

        [HttpPost]
        public IActionResult Edit(int id, InvoiceDto invoiceDto)
        {

            var invoice = context.Invoices.Find(id);
            if (invoice == null)
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            
            invoice.Number = invoiceDto.Number;
            invoice.Status = invoiceDto.Status;
            invoice.IssueDate = invoiceDto.IssueDate;
            invoice.DueDate = invoiceDto.DueDate;

            invoice.Service = invoiceDto.Service;
            invoice.UnitPrice = invoiceDto.UnitPrice;
            invoice.Quantity = invoiceDto.Quantity;

            invoice.ClientName = invoiceDto.ClientName;
            invoice.Email = invoiceDto.Email;
            invoice.Phone = invoiceDto.Phone;
            invoice.Address = invoiceDto.Address ?? "";

            context.SaveChanges();

            return RedirectToAction("Index");
        }

        //Delete the Invoice
        public IActionResult Delete(int id)
        {
            var invoice = context.Invoices.Find(id);
            if (invoice != null)
            {
                context.Invoices.Remove(invoice);
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        //View the Invoice
        public IActionResult View(int id)
        {
            var invoice = context.Invoices.Find(id);
            if (invoice == null)
            {
                return RedirectToAction("Index");
            }

            var invoiceDto = new InvoiceDto
            {
                Number = invoice.Number,
                Status = invoice.Status,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,

                Service = invoice.Service,
                UnitPrice = invoice.UnitPrice,
                Quantity = invoice.Quantity,

                ClientName = invoice.ClientName,
                Email = invoice.Email,
                Phone = invoice.Phone,
                Address = invoice.Address,
            };

            return View(invoiceDto);
        }

        // Search filter
        public IActionResult Index(string search = "", int page = 1)
        {
            int pageSize = 10;
            var query = context.Invoices.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(i =>
                    i.ClientName.Contains(search) ||
                    i.Number.Contains(search) ||
                    i.Status.Contains(search));
            }

            int totalInvoices = query.Count();
            var invoices = query
                .OrderByDescending(i => i.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pagination setup
            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalInvoices / (double)pageSize);

            return View(invoices);
        }

    }
}
