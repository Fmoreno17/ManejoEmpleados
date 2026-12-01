using Model;
using Microsoft.EntityFrameworkCore;
using Model.Entidades;

namespace DataAccess.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<DepartamentoGeneral> DepartamentoGenerals { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Division> Divisions { get; set; }
        public DbSet<Ciudad> Ciudads { get; set; }
        public DbSet<UsuarioApp> Usuarios { get; set; }
        public DbSet<RolSistema> RolSistemas { get; set; }
        public DbSet<RolUsuario> RolUsuarios { get; set; }
        public DbSet<InfoRecargarToken> RecargarInfoTokens { get; set; }
    }
}
