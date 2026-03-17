
using Newtonsoft; //Paquete 
using Newtonsoft.Json;
using AppWebClinicaZamora.Models; //Importar el modelo
using Microsoft.AspNetCore.Mvc;

namespace AppWebClinicaZamora.Controllers
{
    public class UsuariosController : Controller
    {//Constructor por omsion d controller
        private APIServices aPI = null;
        private HttpClient client = null;
        public UsuariosController() 
        {
            aPI = new APIServices();
            client = aPI.StartClinicaDocZamora();

        }

        /// <summary>
        /// Para mostrar los usuarios list
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            List<Usuario> listado = new List<Usuario>();
            try
            { //Se hace el endpoint
                HttpResponseMessage httpResponse = client.GetAsync("/Usuarios/List").Result;
                if (httpResponse.IsSuccessStatusCode) //Para ver si esta correcta la respuesta
                {
                    var result = httpResponse.Content.ReadAsStringAsync().Result;
                    listado = JsonConvert.DeserializeObject<List<Usuario>>(result);
                }
            }
            catch (Exception ex)
            {
                return View();

            }
            return View(listado);
        }
        //ESO
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind] Usuario temp)
        {
            return View();
        }
    }//Cierre Controller
}//Cierre Namespace
