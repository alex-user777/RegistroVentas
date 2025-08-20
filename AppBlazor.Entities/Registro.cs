using System.ComponentModel.DataAnnotations;
namespace AppBlazor.Entities
{
    public class Registro
    {
        [Required(ErrorMessage = "El Numero del empleado es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "el valor debe ser positivo")]
        public int? Num_Empl { get; set; } 
        [Required(ErrorMessage = "El Nombre del empleado es requerido")]
        public string Nombre { get; set; } = null!;
        [Required(ErrorMessage = "La edad es requerida")]
        [Range(18, 100, ErrorMessage = "Debe ser mayor o igual a 18")]
        public string Edad { get; set; } = null!;
        [Required(ErrorMessage = "El Cargo del empleado es requerido")]
        public string Cargo { get; set; } = null!;
        [Required(ErrorMessage = "La fecha de contrato es requerido")]
        public DateOnly? FechaDeContrato { get; set; } 
        [Required(ErrorMessage = "La cuota del empleado es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "el valor debe ser positivo")]
        public int? Cuota { get; set; } 
        [Required(ErrorMessage = "las ventas del empleado es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "el valor debe ser positivo")]
        public int? Ventas { get; set; }
    }
}
