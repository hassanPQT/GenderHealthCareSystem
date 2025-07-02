using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
    public interface IServiceRepositories
    {
        Task<List<Service>> GetServicesAsync();
        Task<Service?> GetServiceByIdAsync(Guid serviceId);
        Task AddServiceAsync(Service service);
        Task UpdateServiceAsync(Service service);
        Task DeleteServiceAsync(Guid serviceId);
        Task<List<Service>> GetServicesByIdsAsync(List<Guid> serviceIds);
    }
}
