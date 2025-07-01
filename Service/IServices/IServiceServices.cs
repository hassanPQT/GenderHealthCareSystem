using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface IServiceServices
    {
        Task<List<BussinessObject.Service>> GetServicesAsync();
        Task<BussinessObject.Service?> GetServiceByIdAsync(Guid serviceId);
        Task AddServiceAsync(BussinessObject.Service service);
        Task UpdateServiceAsync(BussinessObject.Service service);
        Task DeleteServiceAsync(Guid serviceId);
        Task<List<BussinessObject.Service>> GetServicesByIdsAsync(List<Guid> serviceIds);
    }
}
