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
        public void AddService(BussinessObject.Service service)
        {
            _serviceRepositories.AddService(service);
        }

        public void DeleteService(Guid serviceId)
        {
            _serviceRepositories.DeleteService(serviceId);
        }

        public BussinessObject.Service GetServiceById(Guid serviceId)
        {
            return _serviceRepositories.GetServiceById(serviceId);
        }

        public List<BussinessObject.Service> GetServices()
        {
            return _serviceRepositories.GetServices();
        }

        public void UpdateService(BussinessObject.Service service)
        {
            _serviceRepositories.UpdateService(service);
        }
    }
}
