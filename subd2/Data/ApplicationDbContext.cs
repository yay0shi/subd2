using Microsoft.EntityFrameworkCore;
using subd2.Models;

namespace subd2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Code = "admin", Label = "Администратор" },
                new Role { Id = 2, Code = "manager", Label = "Руководитель" },
                new Role { Id = 3, Code = "employee", Label = "Сотрудник" }
            );

            modelBuilder.Entity<OrderStatus>().HasData(
                new OrderStatus { Id = 10, Label = "Проект" },
                new OrderStatus { Id = 20, Label = "В работе" },
                new OrderStatus { Id = 30, Label = "Завершён" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Login = "admin", Pass = "098f6bcd4621d373cade4e832627b4f6", Fio = "Тестовый Администратор", IdRole = 1 },
                new User { Id = 2, Login = "manager", Pass = "098f6bcd4621d373cade4e832627b4f6", Fio = "Тестовый Руководитель", IdRole = 2 },
                new User { Id = 3, Login = "employee", Pass = "098f6bcd4621d373cade4e832627b4f6", Fio = "Тестовый Сотрудник", IdRole = 3 }
            );

            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, Label = "Тестовый клиент" }
            );
        }
    }
}