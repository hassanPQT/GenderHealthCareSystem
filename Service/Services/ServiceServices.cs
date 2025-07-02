using Repository.IRepositories;
using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Service.IServices;

namespace Service.Services
{
    public class ServiceServices : IServiceServices
    {
        private readonly IServiceRepositories _serviceRepositories;
        public ServiceServices(IServiceRepositories serviceRepositories)
        {
            _serviceRepositories = serviceRepositories;
        }
        public async Task<List<BussinessObject.Service>> GetServicesAsync()
        {
            return await _serviceRepositories.GetServicesAsync();
        }
        public async Task<BussinessObject.Service?> GetServiceByIdAsync(Guid serviceId)
        {
            return await _serviceRepositories.GetServiceByIdAsync(serviceId);
        }
        public async Task AddServiceAsync(BussinessObject.Service service)
        {
            await _serviceRepositories.AddServiceAsync(service);
        }
        public async Task UpdateServiceAsync(BussinessObject.Service service)
        {
            await _serviceRepositories.UpdateServiceAsync(service);
        }
        public async Task DeleteServiceAsync(Guid serviceId)
        {
            await _serviceRepositories.DeleteServiceAsync(serviceId);
        }
        public async Task<List<BussinessObject.Service>> GetServicesByIdsAsync(List<Guid> serviceIds)
        {
            return await _serviceRepositories.GetServicesByIdsAsync(serviceIds);
        }
    }
}
