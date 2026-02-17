using System.ComponentModel.DataAnnotations;

namespace compras.models
{
    public class Compras
    {
        public int Id { get; set; }

        [Required(ErrorMessage="ingresar el id del vendedor")]
        [Required(2, ErrorMessage = "la cantidad minima es 1")]

        public string Nombre { get; set; }
        public string totalVentas { get; set; }
        public string categoriaVendedor { get; set; }
    }
}
