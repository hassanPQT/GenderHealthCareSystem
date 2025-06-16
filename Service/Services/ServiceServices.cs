using Repository.IRepositories;
using Service.IServices;
using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class ServiceServices : IServiceServices
    {
        private readonly IServiceRepositories _serviceRepositories;
        public ServiceServices(IServiceRepositories serviceRepositories)
        {
            _serviceRepositories = serviceRepositories;
        }
        public void AddService(Service service)
        {
            _serviceRepositories.AddService(service);
        }

        public void DeleteService(Guid serviceId)
        {
            _serviceRepositories.DeleteService(serviceId);
        }

        public Service GetServiceById(Guid serviceId)
        {
            return _serviceRepositories.GetServiceById(serviceId);
        }

        public List<Service> GetServices()
        {
            return _serviceRepositories.GetServices();
        }

        public void UpdateService(Service service)
        {
            _serviceRepositories.UpdateService(service);
        }
    }
}
