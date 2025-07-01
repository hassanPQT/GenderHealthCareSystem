using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
    public interface IResultRepository
    {
        //Task<IEnumerable<TestResult>> GetAllResultsAsync();
        //Task<TestResult> GetResultByIdAsync(Guid id);
        //Task AddResultAsync(TestResult result);
        //Task UpdateResultAsync(TestResult result);
        //Task DeleteResultAsync(Guid id);
        Task<IEnumerable<TestResult>> GetResultsByBookingIdAsync(Guid bookingId);
        Task DeleteByBookingIdAsync(Guid bookingId);
        Task AddTestResultAsync(IEnumerable<TestResult> results);
    }
}
