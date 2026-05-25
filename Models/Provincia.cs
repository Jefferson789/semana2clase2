using System.ComponentModel.DataAnnotations;

namespace semana2clase2.Models
{
    public class Provincia
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="El campo es requerido")]
        public string Nombre { get; set; }
    }
}
