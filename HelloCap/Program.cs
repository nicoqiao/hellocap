
using DotNetCore.CAP.Messages;
using System;

namespace HelloCap.User
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connection = builder.Configuration.GetConnectionString("");
            var rabbitmq = builder.Configuration.GetConnectionString("");

            builder.Services.AddCap(x =>
            {
                x.UseMySql(connection);
                x.UseRabbitMQ(rabbitmq);
                x.FailedRetryCount = 10;
                x.FailedRetryInterval = 60;
                x.FailedThresholdCallback = failed => 
                {
                    var logger = failed.ServiceProvider.GetService<ILogger>();
                    logger.LogError($"message type: {failed.MessageType} failed. retry count: {x.FailedRetryCount}, message name: {failed.Message.GetName()}");
                };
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

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
