using BussinessObject;
using Microsoft.EntityFrameworkCore;
using Repository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class ResultRepository : IResultRepository
    {
        private readonly AppDbContext _context;
        public ResultRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task DeleteByBookingIdAsync(Guid bookingId)
        {
            var results = _context.TestResults.Where(r => r.TestBookingId == bookingId);
            _context.TestResults.RemoveRange(results);
            return _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TestResult>> GetResultsByBookingIdAsync(Guid bookingId)
        {
            return await _context.TestResults
                .Where(r => r.TestBookingId == bookingId)
                .ToListAsync();
        }

        public async Task AddTestResultAsync(IEnumerable<TestResult> results)
        {
            await _context.TestResults.AddRangeAsync(results);
            await _context.SaveChangesAsync();
        }
    }
}
