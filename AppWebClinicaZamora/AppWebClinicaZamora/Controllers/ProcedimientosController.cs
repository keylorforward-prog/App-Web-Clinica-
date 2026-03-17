using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using AppWebClinicaZamora.Models;
namespace AppWebClinicaZamora.Controllers
{
    public class ProcedimientosController : Controller
    {
        private APIServices aPI = null;
        private HttpClient client = null;

        public ProcedimientosController()
        {
            aPI = new APIServices();
            client = aPI.StartClinicaDocZamora();
        }
        /// <summary>
        /// Metodo para ver los procediemineros
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {//Lista sin datos
            List<Procedimiento> listado = new List<Procedimiento>();
            try
            {
                //Se consume el endpoint
                HttpResponseMessage httpResponse = client.GetAsync("/Procedimientos/List").Result;
                if (httpResponse.IsSuccessStatusCode)
                {
                    var result = httpResponse.Content.ReadAsStringAsync().Result;
                    listado = JsonConvert.DeserializeObject<List<Procedimiento>>(result);

                }
            }
            catch (Exception ex)
            {
                return View();

            }
            return View(listado);
        }

        //Lo q sigue
        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind]Procedimiento temp)
        {
            return View();

        }
    }//Cierre class
}//Cierre Namespace
