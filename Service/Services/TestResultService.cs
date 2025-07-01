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
    public class TestResultService : ITestResultService
    {
        private readonly ITestResultRepository _testResultRepository;

        public TestResultService(ITestResultRepository testResultRepository)
        {
            _testResultRepository = testResultRepository;
        }

        public async Task<TestResult> CreateTestResultAsync(TestResult testResult)
        {
            try
            {
                return await _testResultRepository.CreateTestResultAsync(testResult);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating test result: {ex.Message}");
            }
        }

        public async Task<bool> DeleteTestResultAsync(Guid id)
        {
            try
            {
                return await _testResultRepository.DeleteTestResultAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting test result: {ex.Message}");
            }
        }

        public async Task<TestResult?> GetTestResultByIdAsync(Guid id)
        {
            try
            {
                return await _testResultRepository.GetTestResultByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving test result: {ex.Message}");
            }
        }

        public async Task<IEnumerable<TestResult>> GetTestResultsByBookingIdAsync(Guid bookingId)
        {
            try
            {
                return await _testResultRepository.GetTestResultsByBookingIdAsync(bookingId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving test results by booking ID: {ex.Message}");
            }
        }

        public async Task<TestResult> UpdateTestResultAsync(TestResult testResult)
        {
            try
            {
                return await _testResultRepository.UpdateTestResultAsync(testResult);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating test result: {ex.Message}");
            }
        }
    }
}
