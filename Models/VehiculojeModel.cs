using System.ComponentModel.DataAnnotations;

namespace semana2clase2.Models
{
    public class VehiculojeModel
    {        
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]    
        public string Marca { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]     
        public string Modelo { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]
        [MaxLength(7,ErrorMessage ="El numero maximo de carateres es 7")]     
        public string Placa { get; set; }
        [Display(Name = "Año de Fabricación")]
        [Required(ErrorMessage = "Campo Requerido")]    
        public string Anio_Fabricacion { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]      
        public string Kilometraje { get; set; }        
    }
}
