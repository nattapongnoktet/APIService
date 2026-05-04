using APIService.Entities;
using APIService.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace APIService.Repository
{
    public class MasterResidenceRepository : IMasterResidenceRepository
    {
        private readonly AppDbContext _context;

        public MasterResidenceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MasterResidence>> GetAllAsync()
        {
            return await _context.MasterResidences.ToListAsync();
        }

        public async Task<MasterResidence?> GetByIdAsync(string id)
        {
            return await _context.MasterResidences.FindAsync(id);
        }

        public async Task<MasterResidence> CreateAsync(MasterResidence residence)
        {
            residence.CreateDate = DateTime.Now;
            _context.MasterResidences.Add(residence);
            await _context.SaveChangesAsync();
            return residence;
        }

        public async Task<bool> UpdateAsync(MasterResidence residence)
        {
            residence.UpdateDate = DateTime.Now;
            _context.MasterResidences.Update(residence);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var residence = await _context.MasterResidences.FindAsync(id);
            if (residence == null)
                return false;

            _context.MasterResidences.Remove(residence);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
