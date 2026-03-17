using Microsoft.EntityFrameworkCore; //El Microsoft.EntityFrameworkCore.SqlServer 10.00 no sirve con esta version de .Net
namespace ClinicaDocZamora.Models
//Keylor Barrantes Montero 13/11/25 2:03AM 
{
    public class DbContextClinica : DbContext //Va a heredar de DbContext
    {
        //Constructor con parametros
        public DbContextClinica(DbContextOptions<DbContextClinica> options) : base(options) 
        {
        
        }

        //Propiedad para usar la tabla en la BD
        //En la capa models = Nombre sin plural 
        //Capa Controller = Plural 
        //Para q no se enrede uno con el otro
        public DbSet<Procedimiento> Procedimientos { get; set; } //OJO 

        public DbSet<Cita> Citas { get; set; } //Cita , Citas 

        public DbSet<Usuario> Usuarios { get; set; } //Usuarios , Usuario 

    }//Cirre Class
}//Cierre NameSpace
