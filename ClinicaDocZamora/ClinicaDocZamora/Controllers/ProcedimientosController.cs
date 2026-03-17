using Microsoft.AspNetCore.Mvc;
using ClinicaDocZamora.Models;

namespace ClinicaDocZamora.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProcedimientosController : ControllerBase
    {
        private readonly DbContextClinica _context;

        public ProcedimientosController(DbContextClinica pContext)
        {
            _context = pContext;
        }

        // Método LISTAR todos los procedimientos
        [HttpGet]
        [Route("List")]
        public List<Procedimiento> List()
        {
            return _context.Procedimientos.ToList();
        }

        // Método GUARDAR
        [HttpPut]
        [Route("Save")]
        public string Save(Procedimiento procedimiento)
        {
            string msj = "";
            try
            {
                _context.Procedimientos.Add(procedimiento);
                _context.SaveChanges();

                msj = $"El procedimiento '{procedimiento.Descripcion}' fue almacenado correctamente";
            }
            catch (Exception ex)
            {
                msj = $"Error: {ex.InnerException?.Message ?? ex.Message}";
            }
            return msj;
        }

        // Método ELIMINAR
        [HttpDelete]
        [Route("Delete")]
        public string Delete(int Id)
        {
            string msj = "";
            try
            {
                Procedimiento temp = _context.Procedimientos.FirstOrDefault(r => r.ID == Id);

                if (temp == null)
                {
                    msj = $"No existe ningún procedimiento con ID {Id}";
                }
                else
                {
                    _context.Procedimientos.Remove(temp);
                    _context.SaveChanges();

                    msj = $"Procedimiento '{temp.Descripcion}' eliminado correctamente";
                }
            }
            catch (Exception ex)
            {
                msj = $"Error: {ex.InnerException?.Message ?? ex.Message}";
            }
            return msj;
        }

        // Método ACTUALIZAR
        [HttpPost]
        [Route("Update")]
        public string Update(Procedimiento pProcedimiento)
        {
            string msj = "";
            try
            {
                if (pProcedimiento == null)
                {
                    msj = "No se permiten datos en blanco";
                }
                else
                {
                    var temp = _context.Procedimientos.FirstOrDefault(x => x.ID == pProcedimiento.ID);

                    if (temp == null)
                    {
                        msj = $"El procedimiento '{pProcedimiento.Descripcion}' no existe en la base de datos";
                    }
                    else
                    {
                        temp.Descripcion = pProcedimiento.Descripcion;
                        temp.PrecioActual = pProcedimiento.PrecioActual;
                        temp.PagoDolares = pProcedimiento.PagoDolares;
                        temp.PorImp = pProcedimiento.PorImp;
                        temp.FechaRegistro = pProcedimiento.FechaRegistro;
                        temp.Estado = pProcedimiento.Estado;

                        _context.SaveChanges();

                        msj = $"El procedimiento '{temp.Descripcion}' fue actualizado correctamente";
                    }
                }
            }
            catch (Exception ex)
            {
                msj = $"Error: {ex.InnerException?.Message ?? ex.Message}";
            }
            return msj;
        }

        // Buscar procedimiento por ID
        [HttpGet]
        [Route("Search")]
        public Procedimiento Search(int pId)
        {
            return _context.Procedimientos.FirstOrDefault(l => l.ID == pId);
        }

        // Buscar procedimiento por nombre/descripción
        [HttpGet]
        [Route("SearchTitle")]
        public List<Procedimiento> SearchTitle(string pDescription)
        {
            return _context.Procedimientos
                           .Where(v => v.Descripcion.StartsWith(pDescription))
                           .ToList();
        }
    }
}
