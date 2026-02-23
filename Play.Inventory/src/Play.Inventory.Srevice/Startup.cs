using System;
using System.Net.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Play.Common.MassTransit;
using Play.Common.MongoDB;
using Play.Inventory.Srevice.Clients;
using Play.Inventory.Srevice.Entities;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace Play.Inventory.Srevice
{
    public class Startup
    {
        private const string AllowedOriginSetting = "AllowedOrigin";

        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        // Этот метод вызывается рантаймом. Здесь регистрируем сервисы.
        public void ConfigureServices(IServiceCollection services)
        {
            services
                .AddMongo()
                .AddMongoRepository<InventoryItem>("inventoryitems")
                .AddMongoRepository<CatalogItem>("catalogitems")
                .AddMassTransitWithRabbitMQ();

            AddCatalogClient(services);

            services.AddCors(options =>
            {
                options.AddPolicy("frontend", builder =>
                    builder
                        .WithOrigins("http://localhost:3000") // тот же адрес React
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            });

            services.AddControllers();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Play.Inventory.Srevice",
                    Version = "v1"
                });
            });

        }

        private void AddCatalogClient(IServiceCollection services)
        {
            var jitterer = new Random();

            services
                .AddHttpClient<CatalogClient>(client =>
                {
                    // как у Джулио — Inventory ходит в Catalog по этому адресу
                    client.BaseAddress = new Uri("https://localhost:5001");
                })
                // 1) Retry с экспоненциальной задержкой + джиттер + лог
                .AddTransientHttpErrorPolicy(builder =>
                    builder.WaitAndRetryAsync(
                        5,
                        retryAttempt =>
                            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)) +
                            TimeSpan.FromMilliseconds(jitterer.Next(0, 1000)),
                        onRetry: (outcome, timeSpan, retryAttempt, context) =>
                        {
                            var serviceProvider = services.BuildServiceProvider();
                            var logger = serviceProvider.GetService<ILogger<CatalogClient>>();

                            logger?.LogWarning(
                                "Delaying for {Delay} seconds, then making retry {RetryAttempt}",
                                timeSpan.TotalSeconds,
                                retryAttempt);
                        }))
                // 2) Circuit breaker + лог
                .AddTransientHttpErrorPolicy(builder =>
                    builder.Or<TimeoutRejectedException>()
                        .CircuitBreakerAsync(
                            3,
                            TimeSpan.FromSeconds(15),
                            onBreak: (outcome, timespan) =>
                            {
                                var serviceProvider = services.BuildServiceProvider();
                                var logger = serviceProvider.GetService<ILogger<CatalogClient>>();

                                logger?.LogWarning(
                                    "Opening the circuit for {Delay} seconds...",
                                    timespan.TotalSeconds);
                            },
                            onReset: () =>
                            {
                                var serviceProvider = services.BuildServiceProvider();
                                var logger = serviceProvider.GetService<ILogger<CatalogClient>>();

                                logger?.LogWarning("Closing the circuit...");
                            }))
                // 3) Таймаут на HTTP-запрос
                .AddPolicyHandler(Policy.TimeoutAsync<HttpResponseMessage>(1));

        }

        // Этот метод вызывается рантаймом. Здесь настраиваем конвейер HTTP-запросов.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Play.Inventory.Srevice v1"));
            }

            //app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors("frontend");

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
