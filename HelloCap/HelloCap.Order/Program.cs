using Microsoft.EntityFrameworkCore;

namespace HelloCap.Order
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connection = builder.Configuration.GetConnectionString("MySQL");
            var rabbitmq = builder.Configuration.GetSection("RabbitMQ");

            builder.Services.AddDbContext<OrderDbContext>(options =>
            {
                options.UseMySql(connection, ServerVersion.AutoDetect(connection));
            });

            builder.Services.AddCap(x =>
            {
                x.UseMySql(connection);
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

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
