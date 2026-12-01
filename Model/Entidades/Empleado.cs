namespace Model.Entidades
{
    public class Empleado : EntidadesBase

    {
        public string? EstadoCivil { get; set; }
        public string? NumeroArchivo { get; set; }
        public string? Nombre { get; set; }
        public string? Empleo { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Foto {  get; set; }
        public string? Otro {  get; set; }

        //Relación de muchos a uno
        public DepartamentoGeneral? departamentoGeneral {  get; set; }
        public int IdDepartamentoGeneral {  get; set; }
        public Departamento? departamento { get; set; }
        public int IdDepartamento { get; set; }
        public Division? division { get; set; }
        public int IdDivision {  get; set; }
        public Ciudad? ciudad { get; set; }
        public int IdCiudad {  get; set; }


    }
}
