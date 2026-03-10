using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcExamenAlbertoBarbacid.Data;
using MvcExamenAlbertoBarbacid.Models;

namespace MvcExamenAlbertoBarbacid.Repositories
{
    public class RepositoryZapatillas
    {
        ZapatillasContext context;
        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> LoadZapatillasAsync()
        {
            var consulta = from datos in this.context.Zapatillas
                           select datos;
            return await consulta.ToListAsync();
        }
        public async Task<Zapatilla> FindZapatillaAsync(int id)
        {
            var consulta = from datos in this.context.Zapatillas
                           where datos.IdProducto == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }
        public async Task<List<ImagenZapatilla>>FindImagesZapatillaAsync(int id)
        {
            var consulta = from datos in this.context.ImagenZapatilla
                           where datos.IdProducto == id
                           select datos;
            return await consulta.ToListAsync();
        }
        public async Task<int> GetCounImagesAsync(int id)
        {
            var consulta = from datos in this.context.ImagenZapatilla
                           where datos.IdProducto == id
                           select datos;
            return await consulta.CountAsync();
        }
        public async Task<ImagenZapatilla> FindPoscionImage(int id, int posicion) {
            string sql = "SP_IMAGENES_ZAPATILLAS @IDPRODUCTO, @POSICION";
            SqlParameter pamId = new SqlParameter("@IDPRODUCTO", id);
            SqlParameter pampos = new SqlParameter("@POSICION", posicion);

            var consulta = this.context.ImagenZapatilla.FromSqlRaw(sql, pamId, pampos);
            var listaResultados = await consulta.ToListAsync();

            ImagenZapatilla image= listaResultados.FirstOrDefault();

            return image;

        }
    }
}
