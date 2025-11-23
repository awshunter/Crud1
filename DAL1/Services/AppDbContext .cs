using InvoiceMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace InvoiceMVC.Services
{
    public class ApplicatonDbContext : DbContext
    {
        public ApplicatonDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Invoice> Invoices { get; set; } = null!;
    }
}
