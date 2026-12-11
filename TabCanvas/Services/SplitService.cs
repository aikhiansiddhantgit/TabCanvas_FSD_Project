using Microsoft.EntityFrameworkCore;
using TabCanvas.Data;
using TabCanvas.Model;

namespace TabCanvas.Services
{
    public class SplitService(ApplicationDbContext context)
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<List<ParticipantAllocation>> GetAllocationsByBillIdAsync(int billId)
        {
            return await _context.ParticipantAllocations
                .Include(a => a.NudgeLogs.OrderByDescending(n => n.SentAt))
                .Where(a => a.BillId == billId)
                .OrderBy(a => a.Id)
                .ToListAsync();
        }

        public async Task AddAllocationAsync(ParticipantAllocation allocation)
        {
            _context.ParticipantAllocations.Add(allocation);
            await _context.SaveChangesAsync();
        }

        public async Task TogglePaidStatusAsync(int allocationId)
        {
            var allocation = await _context.ParticipantAllocations.FindAsync(allocationId);
            if (allocation != null)
            {
                allocation.IsPaid = !allocation.IsPaid;
                allocation.PaidDate = allocation.IsPaid ? DateTime.UtcNow : null;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAllocationAsync(int allocationId)
        {
            var allocation = await _context.ParticipantAllocations.FindAsync(allocationId);
            if (allocation != null)
            {
                _context.ParticipantAllocations.Remove(allocation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task LogNudgeAsync(int allocationId, string note = "Friendly reminder to settle share")
        {
            var log = new NudgeLog
            {
                ParticipantAllocationId = allocationId,
                SentAt = DateTime.UtcNow,
                Note = note
            };

            _context.NudgeLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task SettleAllAllocationsAsync(int billId)
        {
            var items = await _context.ParticipantAllocations
                .Where(a => a.BillId == billId && !a.IsPaid)
                .ToListAsync();

            foreach (var item in items)
            {
                item.IsPaid = true;
                item.PaidDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }
    }
}