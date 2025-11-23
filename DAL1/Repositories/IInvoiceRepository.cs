using InvoiceMVC.DAL.Models;
using InvoiceMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InvoiceMVC.DAL.Repositories
{
    public interface IInvoiceRepository
    {
        Task<List<Invoice>> GetAllAsync();
        Task<Invoice> GetByIdAsync(int id);
        Task AddAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
        Task DeleteAsync(int id);
    }
}
