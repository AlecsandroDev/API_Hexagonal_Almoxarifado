using API_Hexagonal_Almoxarifado.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_Hexagonal_Almoxarifado.Data.Context
{
    public class DataContext : DbContext
    {
        public DbSet<Produto> Produtos { get; set; }

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produto>().ToTable("produto")
                .HasKey(pro => pro.Id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
