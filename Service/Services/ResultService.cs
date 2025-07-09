using BussinessObject;
using Repository.IRepositories;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _resultRepository;
        public ResultService(IResultRepository resultRepository)
        {
            _resultRepository = resultRepository;
        }
        public async Task<IEnumerable<TestResult>> GetResultsByBookingIdAsync(Guid bookingId)
        {
            return await _resultRepository.GetResultsByBookingIdAsync(bookingId);
        }
        public Task DeleteByBookingIdAsync(Guid bookingId)
        {
            return _resultRepository.DeleteByBookingIdAsync(bookingId);
        }
        public Task AddTestResultAsync(IEnumerable<TestResult> results)
        {
            return _resultRepository.AddTestResultAsync(results);
        }
    }
}
