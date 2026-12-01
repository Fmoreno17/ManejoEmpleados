using System.Text.Json.Serialization;

namespace Model.Entidades
{
    public class EntidadesBase
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }

        //Relacion de uno a muchos
        [JsonIgnore]
        public List<Empleado> Empleados { get; set; }
    }
}
