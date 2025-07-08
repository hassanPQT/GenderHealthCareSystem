using BussinessObject;
using Microsoft.EntityFrameworkCore;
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
        public async Task<List<Service>> GetServicesAsync()
        {
            return await _context.Services.Where(s => s.IsActive).ToListAsync();
        }
        public async Task<Service?> GetServiceByIdAsync(Guid serviceId)
        {
            return await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.IsActive);
        }
        public async Task AddServiceAsync(Service service)
        {
            try
            {
                await _context.Services.AddAsync(service);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task UpdateServiceAsync(Service service)
        {
            try
            {
                _context.Entry<Service>(service).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task DeleteServiceAsync(Guid serviceId)
        {
            try
            {
                var service = await GetServiceByIdAsync(serviceId);
                if (service != null)
                {
                    _context.Services.Remove(service);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<Service>> GetServicesByIdAsync(List<Guid> serviceIds)
        {
            return await _context.Services.Where(s => serviceIds.Contains(s.ServiceId) && s.IsActive).ToListAsync();
        }

        public async Task<List<Service>> GetServicesByIdsAsync(List<Guid> serviceIds)
        {
            return await _context.Services
                .Where(s => serviceIds.Contains(s.ServiceId) && s.IsActive)
                .ToListAsync();
        }
    }
}
