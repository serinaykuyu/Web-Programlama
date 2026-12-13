using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class HizmetServisi : IHizmetServisi
    {
        private readonly DBContext _context;
        public HizmetServisi(DBContext context)
        {
            _context = context;
        }

        public async Task<Hizmet> GetHizmetByIdAsync(int id)
        {
            return await _context.Hizmetler.Include(h => h.Klinik).FirstOrDefaultAsync(h => h.HizmetId == id);
        }

        public async Task<List<Hizmet>> GetHizmetlerAsync()
        {
            return await _context.Hizmetler.Include(h => h.Klinik).ToListAsync();    //hizmet listesinde kliniğin adı görünmesi için onu da include ediyoruz
        }

        public async Task HizmetEkleAsync(Hizmet hizmet)
        {
            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task HizmetGuncelleAsync(Hizmet hizmet)
        {
            _context.Hizmetler.Update(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task HizmetSilAsync(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet != null)
            {
                _context.Hizmetler.Remove(hizmet);
                await _context.SaveChangesAsync();
            }
        }
    }
}