
using HelloCap.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloCap.Order
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }

        public DbSet<OrderModel> Orders { get; set; }
    }
}