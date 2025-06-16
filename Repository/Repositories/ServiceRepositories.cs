using BussinessObject;
using Repository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class ServiceRepositories : IServiceRepositories
    {
        public List<Service> GetServices()
        {
            using var context = new AppDbContext();
            try
            {
                return context.Services.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Service GetServiceById(Guid serviceId)
        {
            using var context = new AppDbContext();
            try
            {
                return context.Services.FirstOrDefault(s => s.ServiceId == serviceId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AddService(Service service)
        {
            using var context = new AppDbContext();
            try
            {
                context.Services.Add(service);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateService(Service service)
        {
            using var context = new AppDbContext();
            try
            {
                context.Entry<Service>(service).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteService(Guid serviceId)
        {
            using var context = new AppDbContext();
            try
            {
                var service = GetServiceById(serviceId);
                if (service != null)
                {
                    context.Services.Remove(service);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
