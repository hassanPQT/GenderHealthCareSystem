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
        List<Service> GetServices();
        Service GetServiceById(Guid serviceId);
        void AddService(Service service);
        void UpdateService(Service service);
        void DeleteService(Guid serviceId);
    }
}
