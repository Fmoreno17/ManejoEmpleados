using System.ComponentModel.DataAnnotations;

namespace Model.DTO
{
    public class CuentaBase
    {
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        [Required]
        public string? Correo {  get; set; }

        [DataType(DataType.Password)]
        [Required]
        public string? Contrasena { get; set; }
    }
}
