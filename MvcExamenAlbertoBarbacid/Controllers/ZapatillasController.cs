using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using MvcExamenAlbertoBarbacid.Models;
using MvcExamenAlbertoBarbacid.Repositories;
using System.Threading.Tasks;

namespace MvcExamenAlbertoBarbacid.Controllers
{
    public class ZapatillasController : Controller
    {
        RepositoryZapatillas repo;
        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await this.repo.LoadZapatillasAsync();
            return View(zapatillas);
        }
        public async Task<IActionResult> Details(int id)
        {
            Zapatilla zapa = await this.repo.FindZapatillaAsync(id);
            //ZapatillasDetails zapaDetail = new ZapatillasDetails()
            //{
            //    IdProducto = zapa.IdProducto,
            //    Nombre = zapa.Nombre,
            //    Descripcion = zapa.Descripcion,
            //    Precio = zapa.Precio,
            //    ImagenZapatilla = imagenesZapa
            //};
            return View(zapa);
        }
        public async Task<IActionResult> _DetailsImagenesZapatillas(int idProducto, int?posicion)
        {
            if(posicion == null)
            {
                posicion = 1;
            }

            if(posicion <= 0)
            {
                posicion = 1;
            }
            int registros = await this.repo.GetCounImagesAsync(idProducto);

            if(posicion >= registros)
            {
                posicion = registros;
            }

            ImagenZapatilla imagenesZapa = await this.repo.FindPoscionImage(idProducto, posicion.Value);


            ViewData["POSICION"] = posicion;
            ViewData["REGISTROS"] = registros;
            ViewData["IDPRODUCTO"] = idProducto;

            return PartialView("_DetailsImagenesZapatillas", imagenesZapa);
        }
    }
}
