using System.ComponentModel.DataAnnotations;
namespace AppWebClinicaZamora.Models
{
    public class Cita//A como esta en la API json
    {//Esta es la clase Cita, Citas.
        [Key]
        public int ID { get; set; }

        public string Email { get; set; }

        public int IDProcedimiento { get; set; }

        public DateTime FechaRegistro { get; set; }

        public decimal MontoTotal { get; set; }

        public char Estado { get; set; }

    }
}
