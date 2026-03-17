using System.ComponentModel.DataAnnotations; //EL ORM
namespace ClinicaDocZamora.Models
{
    public class Usuario
    {
        [Key]
        public char Email { get; set; }

        public string NombreCompleto { get; set; }

        public string Telefono { get; set; }

        public string PassWord { get; set; }

        public DateTime FechaRegistro { get; set; }

        public char Estado { get; set; }

    }
}
