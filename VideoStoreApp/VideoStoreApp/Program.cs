using VideoStoreApp.Application.Interfaces;
using VideoStoreApp.Application.Services;
using VideoStoreApp.Infrastructure.Repository;

namespace VideoStoreApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //DI
            // Singleton - one instance per lifetime of app
            // Scoped - one instance per https request
            // Transient - one instance every time requested
            // Hosted - background timed services

            builder.Services.AddScoped<IVideoStoreRepository, VideoStoreRepository>();
            builder.Services.AddScoped<IVideoStoreService, VideoStoreService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.MapControllers();

            app.Run();
        }
    }
}
