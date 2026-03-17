using Microsoft.AspNetCore.Mvc;
using Newtonsoft; //Paquete 
using Newtonsoft.Json;
using AppWebClinicaZamora.Models; //Importar el modelo
namespace AppWebClinicaZamora.Controllers
{
    public class CitasController : Controller
    {
        //Variable para manejar la referencia de la api
        private APIServices aPI = null;
        private HttpClient client = null;
        /// <summary>
        /// Constructor por omision del controller
        /// </summary>
        public CitasController() 
        {
            aPI = new APIServices();
            client = aPI.StartClinicaDocZamora();
        }

        /// <summary>
        /// Metodo encargado de mostrar la lista de cita
        /// </summary>
        /// <returns></returns>


        public IActionResult Index()
        {
            //Una lista sin datos
            List<Cita> listado = new List<Cita>();

            try
            {
                //Se consume el endpoint
                HttpResponseMessage httpResponse = client.GetAsync("Citas/List").Result;
                //Valida que sea correcta
                if (httpResponse.IsSuccessStatusCode)
                {   //Se realiza la lectura en JSON 
                    var result = httpResponse.Content.ReadAsStringAsync().Result;

                    //Se convierte los datos en una list Objet 
                    listado = JsonConvert.DeserializeObject<List<Cita>>(result); //Recordar importar la libreria !
                }
            }
            catch (Exception ex)
            {

                return View();
                

            }
            return View(listado);
        }

        //Clase Asincronica
        //Metodo guardar 
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind]Cita temp)
        {
            return View();
        }
    }//Controller cierre
}//Cierre Namespace
