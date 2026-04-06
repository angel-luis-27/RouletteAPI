using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RouletteAPI.Application.Interfaces;
using RouletteAPI.Infrastructure.Repositories;

namespace RouletteAPI.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Roulette API",
                    Version = "v1"
                });
            });

            // ========================
            // REDIS - Configuración para escalabilidad horizontal
            // ================================================
            services.AddStackExchangeRedisCache(options =>
            {
                // Cuando está en Docker, usa "redis"
                // Cuando está local, usa "localhost"
                options.Configuration = Configuration.GetConnectionString("Redis") ?? "redis:6379";
                options.InstanceName = "RouletteAPI_";
            });

            // Repositorios con REDIS (para escalabilidad)
            services.AddSingleton<IRouletteRepository, RedisRouletteRepository>();
            services.AddSingleton<IBetRepository, RedisBetRepository>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Roulette API v1");
                    // Esto hace que Swagger sea la página principal
                    c.RoutePrefix = string.Empty;
                });
            }

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}