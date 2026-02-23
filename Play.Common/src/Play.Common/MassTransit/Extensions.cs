
using System;
using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Play.Common.Settings;

namespace Play.Common.MassTransit
{
    public static class Extensions
    {
        public static IServiceCollection AddMassTransitWithRabbitMQ(this IServiceCollection services)
        {
            services.AddMassTransit(configure =>
            {
                // kebab-case имена endpoint'ов
                configure.SetKebabCaseEndpointNameFormatter();

                // подтянуть всех consumers из текущей сборки
                configure.AddConsumers(Assembly.GetEntryAssembly());

                configure.UsingRabbitMq((context, cfg) =>
                {
                    // достаём конфиг через DI
                    var configuration = context.GetService<IConfiguration>();

                    var serviceSettings = configuration
                        .GetSection(nameof(ServiceSettings))
                        .Get<ServiceSettings>();

                    var rabbitMQSettings = configuration
                        .GetSection(nameof(RabbitMQSettings))
                        .Get<RabbitMQSettings>();

                    // подключаемся к RabbitMQ
                    cfg.Host(rabbitMQSettings.Host, "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });

                    // === вот здесь у Джулио UseMessageRetry ===
                    cfg.UseMessageRetry(retryConfigurator =>
                    {
                        // 3 попытки с интервалом 5 секунд
                        retryConfigurator.Interval(3, TimeSpan.FromSeconds(5));
                    });

                    // настраиваем endpoint'ы (очереди) с именами в kebab-case
                    cfg.ConfigureEndpoints(
                        context,
                        new KebabCaseEndpointNameFormatter(serviceSettings.ServiceName, false));
                });
            });

            return services;
        }
    }
}
