using Microsoft.AspNetCore.Mvc;

namespace compras.Controllers
{
    [ApiController]
    [Route("api/[controllers]")]
    public class HomeController : Controller
    {
        private satatic list<vendedor> _compras = new list<vendedor>
        {
            new vendedor {id="1", nombre="carlos", totalVentas="20", categoriaVendedor='a'},
            new vendedor {id="2", nombre="fernando", totalVentas="20", categoriasVendedor='b'}
            new vendedor {id="3", nombre="pablo",totalVentas="30", categoriaVendedor='c'}
        };
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Getall()
        {
            return _Ok(_compras);
        }
        [HttpGet("{categoriaVendedor}")]
        public IActionResult getById(char categoriaVendedor)
        {

            if (categoriaVendedor = 'a')
                return ("se la ha agregado un 10% de la venta a su salario este mes");

            else (categoriaVendedor = 'b')
            return ("se la ha agragado un 5% de la venta a su salario este mes ");


        else (categoriaVendedor='c')
             return ("se la ha agregado un 2% de la venta a su salario este mes");
    }
}
