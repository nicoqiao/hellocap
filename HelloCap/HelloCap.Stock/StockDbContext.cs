using HelloCap.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloCap.Stock
{
    public class StockDbContext : DbContext
    {
        public StockDbContext(DbContextOptions<StockDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<StockModel>  Stocks { get; set; }
    }
}