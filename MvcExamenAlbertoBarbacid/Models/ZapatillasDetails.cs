using System.ComponentModel.DataAnnotations.Schema;

namespace MvcExamenAlbertoBarbacid.Models
{
    public class ZapatillasDetails
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Precio { get; set; }
        public List<ImagenZapatilla> ImagenZapatilla { get; set; } = new List<ImagenZapatilla>();
    }
}
