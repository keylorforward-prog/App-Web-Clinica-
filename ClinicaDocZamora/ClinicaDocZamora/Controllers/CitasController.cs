using Microsoft.AspNetCore.Mvc;
using ClinicaDocZamora.Models;

namespace ClinicaDocZamora.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CitasController : ControllerBase //Clase padre para API
    {
        private readonly DbContextClinica _context;

        public CitasController(DbContextClinica pContext)
        {
            _context = pContext;
        }
        //Listado Metodo
        [HttpGet]
        [Route("List")]
        public List<Cita> List()
        {
            return _context.Citas.ToList();
        }
        //Almacenar cita
        [HttpPut]
        [Route("Save")]
        public string Save(Cita cita)
        {
            string msj = "";
            try
            {
                //Agrega la cita
                _context.Citas.Add(cita);

                //Save
                _context.SaveChanges();

                //Msj 
                msj = $"La cita {cita.IDProcedimiento} almacenda correctamente";
            }
            catch (Exception ex)
            {
                msj = $"Error, {ex.InnerException} ";
            }
            return msj;
        }
        //Eliminar metodo
        [HttpDelete]
        [Route("Delete")]
        public string Delete(int Id)
        {
            string msj = "";
            try
            {   
                //Busca la cita para eliminar
                Cita temp = _context.Citas.FirstOrDefault(r => r.ID==Id);

                //Valida que hay datos
                if (temp!=null)
                {
                    msj = $"No existe ninguna cita con ese ID {Id}";
                }
                else
                {//Si hay datos
                    //Se elimina la cita
                    _context.Citas.Remove(temp);
                    //Se guarda los cambios
                    _context.SaveChanges();
                    //Msj de confirmacion
                    msj = $"Cita {temp.IDProcedimiento}Eliminada correctamente";
                }
            }
            catch (Exception ex)
            {
                msj = $"Error, {ex.InnerException}";

            }
            return msj;
        }
        //Modificar
        [HttpPost]
        [Route("Update")]
        public string Update(Cita pCita)
        {
            string msj = "";
            try
            {//para ver si hay datos
                if (pCita == null)
                {
                    msj = "No se permite datos en blanco";

                }
                else
                {
                    //Si hay datos busca la cita
                    var temp = _context.Citas.FirstOrDefault(x=> x.ID== pCita.ID);

                    //Si hay datos 
                    if (temp!=null)
                    {
                        //Muestra msj de error
                        msj = $"La cita {pCita.IDProcedimiento} no esta en la base de datos";

                    }
                    else
                    {//Si hay citas, Se actualizan 
                        temp.Email = pCita.Email;
                        temp.IDProcedimiento = pCita.IDProcedimiento;
                        temp.FechaRegistro = pCita.FechaRegistro;
                        temp.MontoTotal = pCita.MontoTotal;
                        temp.Estado = pCita.Estado;

                        //Se actuliza
                        _context.Citas.Update(temp);
                        _context.SaveChanges();
                        //Se guarda los cambios 
                        msj = "La cita se guardo correctamente";
                    }

                }
            }
            catch (Exception ex)
            {
                msj = $"Error, {ex.InnerException}";

            }
            return msj;
        }
        //Buscar
        [HttpGet]
        [Route("Search")]
        public Cita Search (int pId)
        {
            return _context.Citas.FirstOrDefault(l => l.ID == pId);

        }
    }//Cierre controller
}//Cierre Namespace
