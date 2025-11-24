using Digital_Academy_Fusion.Models;
using Microsoft.EntityFrameworkCore;
using SysInventarioDeploy.Models;

namespace Digital_Academy_Fusion.Data
{
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options) : base(options)
        {
        }

        public DbSet<Grupos> Grupos { get; set; }
        public DbSet<Docentes> Docentes { get; set; }
        public DbSet<Asignaciones> Asignaciones { get; set; }
    }
}
