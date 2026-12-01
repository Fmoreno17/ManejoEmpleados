using System.ComponentModel.DataAnnotations;

namespace Model.DTO
{
    public class Registro:CuentaBase
    {
        [Required]
        [MinLength(5)]
        [MaxLength(100)]

        public string? Nombre {  get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Contrasena))]
        [Required]

        public string? ConfirmarContrasena { get; set; }
    }
}
