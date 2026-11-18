using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using TabCanvas.Data;
using TabCanvas.Model;

namespace TabCanvas.Services
{
    public class BillService(ApplicationDbContext context)
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<Bill>> GetAllBillsAsync(string userId)
        {
            return await _context.Bills
                            .Include(b => b.LineItems)
                            .Where(b => b.CreatorUserID == userId)
                            .OrderByDescending(b => b.CreatedDate)
                            .ToListAsync();
        }

        public async Task<Bill?> GetBillByIDAsync(int id)
        {
            return await _context.Bills
                            .Include(b => b.LineItems)
                            .FirstOrDefaultAsync(b => b.BillId == id);
        }

        public async Task CreateBillAsync(Bill bill)
        {
            _context.Bills.Add(bill);
            await _context.SaveChangesAsync();
        }

        // Methods needed for managing items on the BillDetails page:
        public async Task AddLineItemAsync(LineItem item)
        {
            _context.lineItems.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteLineItemAsync(int lineItemId)
        {
            var item = await _context.lineItems.FindAsync(lineItemId);
            if (item != null)
            {
                _context.lineItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}