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
        private readonly AppDbContext _context;

        public ServiceRepositories(AppDbContext context)
        {
            _context = context;
        }

        public List<Service> GetServices()
        {
            return _context.Services.Where(s => s.IsActive).ToList();
        }

        public Service GetServiceById(Guid serviceId)
        {
            try
            {
                return _context.Services.FirstOrDefault(s => s.ServiceId == serviceId && s.IsActive);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AddService(Service service)
        {
            try
            {
                _context.Services.Add(service);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateService(Service service)
        {
            try
            {
                _context.Entry<Service>(service).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteService(Guid serviceId)
        {
            try
            {
                var service = GetServiceById(serviceId);
                if (service != null)
                {
                    _context.Services.Remove(service);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
