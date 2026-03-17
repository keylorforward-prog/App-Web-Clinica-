

using System.ComponentModel.DataAnnotations;

namespace AppWebClinicaZamora.Models
{
    public class Procedimiento
    {
        [Key]
        public int ID { get; set; }

        public string Descripcion { get; set; }

        public decimal PrecioActual { get; set; }

        public char PagoDolares { get; set; }//Dolares colones etc ?

        public decimal PorImp { get; set; }

        public DateTime FechaRegistro { get; set; }

        public char Estado { get; set; }

    }
}
