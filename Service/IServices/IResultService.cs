using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface IResultService
    {
        //Task<IEnumerable<TestResult>> GetAllResultsAsync();
        //Task<BussinessObject.TestResult> GetResultByIdAsync(Guid id);
        //Task AddResultAsync(TestResult result);
        //Task UpdateResultAsync(TestResult result);
        //Task DeleteResultAsync(Guid id);
        Task<IEnumerable<TestResult>> GetResultsByBookingIdAsync(Guid bookingId);
        Task DeleteByBookingIdAsync(Guid bookingId);
        Task AddTestResultAsync(IEnumerable<TestResult> results);
    }
}
