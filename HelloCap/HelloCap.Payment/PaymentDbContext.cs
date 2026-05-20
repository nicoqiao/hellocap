using HelloCap.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloCap.Payment
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
            : base(options)
        {}
        
        public DbSet<PaymentModel> Payments { get; set; }
    }
}