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
        List<BussinessObject.Service> GetServices();
        BussinessObject.Service GetServiceById(Guid serviceId);
        void AddService(BussinessObject.Service service);
        void UpdateService(BussinessObject.Service service);
        void DeleteService(Guid serviceId);
    }
}
