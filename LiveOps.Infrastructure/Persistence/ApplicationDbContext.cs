using LiveOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveOps.Infrastructure.Persistence
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Player> Players { get; set; }
        public DbSet<GameItem> GameItems { get; set; }
        public DbSet<PlayerInventory> PlayerInventories { get; set; }
        public DbSet<GameConfig> GameConfigs { get; set; }
        public DbSet<PlayerCurrency> PlayerCurrencies { get; set; }

        // Hàm này chạy lúc khởi tạo DB để cấu hình thêm
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình cho GameConfig dùng cột 'Key' làm Khóa Chính (PK)
            modelBuilder.Entity<GameConfig>()
                .HasKey(x => x.Key);

            // 2. Cấu hình quan hệ
            modelBuilder.Entity<Player>()
                .HasMany(p => p.Inventories)
                .WithOne(i => i.Player)
                .HasForeignKey(i => i.PlayerId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa Player là xóa sạch túi đồ
        }
    }

}
