using Microsoft.EntityFrameworkCore;

namespace HelloCap.Stock
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connection = builder.Configuration.GetConnectionString("MySQL");
            var rabbitmq = builder.Configuration.GetSection("RabbitMQ");

            builder.Services.AddDbContext<StockDbContext>(options =>
            {
                options.UseMySql(connection, ServerVersion.AutoDetect(connection));
            });

            builder.Services.AddCap(x =>
            {
                x.UseEntityFramework<StockDbContext>();
                // x.UseMySql(connection);
                x.UseRabbitMQ(opt =>
                {
                    opt.HostName = rabbitmq["HostName"];
                    opt.Port = int.Parse(rabbitmq["Port"]);
                    opt.UserName = rabbitmq["UserName"];
                    opt.Password = rabbitmq["Password"];
                    opt.VirtualHost = rabbitmq["VirtualHost"];
                });
                x.UseDashboard();
            });
            
            builder.Services.AddTransient<StockSubscriber>();
            
            builder.Services.AddControllers();

            var app = builder.Build();

            app.MapControllers();
            
            app.MapGet("/", () => "Hello Stock!");

            app.Run();
        }
    }
}