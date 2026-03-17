using Microsoft.AspNetCore.Mvc;
using ClinicaDocZamora.Models; //Se agrega por uno

namespace ClinicaDocZamora.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly DbContextClinica _context = null;
        
        public UsuariosController(DbContextClinica pContext)
        {
            _context = pContext;
        }
        //Listado de usuarios 
        [HttpGet]
        [Route("List")]
        public List<Usuario> List ()

        {
            return _context.Usuarios.ToList();
        }
        [HttpPost]
        [Route("Save")]
        public string Save (Usuario usuario)
        {
            string msj = "";
            try
            {
                //Agrega el usuario al listado
                _context.Usuarios.Add(usuario);
                //Aplica el cambio 
                _context.SaveChanges();
                //Msj confi
                msj = $"El usuario {usuario.NombreCompleto} almacenad@ correctamente";
            }
            catch (Exception ex)
            {
                msj = $"Error, {ex.InnerException}";

            }
            return msj;
        }
        [HttpDelete]
        [Route("Delete")]
        public string Delete (int Id)
        {
            string msj = "";
            try
            {//Busca para eliminar usuario
                Usuario temp = _context.Usuarios.FirstOrDefault(r => r.Email == Id); //Email es la PK recordar
                //Ve si hay datos
                if (temp != null)
                {
                    msj = $"No existe ningun usuario con ese Email {Id}";
                }
                else
                {//Si hay datos
                    //Elimina el usuario
                    _context.Usuarios.Remove(temp);
                    //Aplica los cambios
                    _context.SaveChanges();
                    //Msj
                    msj = $"Usuario {temp.NombreCompleto}eliminado correctamente";
                }
            }
            catch (Exception ex)
            {
                msj = $"Error {ex.InnerException}";

            }
            return msj;
        }
        //Para modificar
        [HttpPost]
        [Route("Update")]
        public string Update (Usuario pUsuario)
        {
            string msj = "";
            try
            {
                if (pUsuario ==null)
                {
                    msj = "No se permite datos en blanco";

                }
                else
                {//Si hay datos
                    var temp = _context.Usuarios.FirstOrDefault(x => x.Email== pUsuario.Email);
                    if (temp != null)
                    {
                        msj = $"El usuario {pUsuario.Email} no esta registrado";

                    }
                    else
                    {// Si hay datos
                        temp.NombreCompleto = pUsuario.NombreCompleto;
                        temp.Telefono = pUsuario.Telefono;
                        temp.PassWord = pUsuario.PassWord;
                        temp.FechaRegistro = pUsuario.FechaRegistro;
                        temp.Estado = pUsuario.Estado;


                        _context.Usuarios.Remove(temp);
                        _context.SaveChanges();
                        msj = "Se actulizo los usuarios";
                    }
                }
            }
            catch (Exception ex)
            { //Try catch 
                msj = $"Error {ex.InnerException}";

            }
            return msj;
        }
        //Buscar basico
        [HttpGet]
        [Route("Search")]
        public Usuario Search (int pId)
        {
            return _context.Usuarios.FirstOrDefault(l => l.Email == pId);

        }
    }//Cierre Class
}//Cierre NameSpace
