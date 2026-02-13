using Microsoft.EntityFrameworkCore;

namespace TestStore.Parfois.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PedidoEntity> Pedidos => Set<PedidoEntity>();
    public DbSet<ItemPedidoEntity> ItensPedido => Set<ItemPedidoEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PedidoEntity>(e =>
        {
            e.ToTable("Pedidos");
            e.HasKey(p => p.Id);
            e.HasMany(p => p.Itens).WithOne(i => i.Pedido).HasForeignKey(i => i.PedidoId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ItemPedidoEntity>(e =>
        {
            e.ToTable("ItensPedido");
            e.HasKey(i => i.Id);
            e.Property(i => i.Id).ValueGeneratedOnAdd();
        });
    }
}
