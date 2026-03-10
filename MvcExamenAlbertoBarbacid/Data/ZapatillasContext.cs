using Microsoft.EntityFrameworkCore;
using MvcExamenAlbertoBarbacid.Models;

namespace MvcExamenAlbertoBarbacid.Data
{
    public class ZapatillasContext:DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> options) : base(options) { }

        public DbSet<Zapatilla> Zapatillas { get; set; }
        public DbSet<ImagenZapatilla> ImagenZapatilla { get; set; }
    }
}
