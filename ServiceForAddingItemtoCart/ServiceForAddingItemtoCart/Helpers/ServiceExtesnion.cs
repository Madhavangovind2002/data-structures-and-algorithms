using Microsoft.Extensions.DependencyInjection;
using ServiceForAddingItemtoCart.Kafka;
using ServiceForAddingItemtoCart.Message_Producer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceForAddingItemtoCart.Helpers
{
    public static class ServiceExtesnion
    {
        public static IServiceCollection AddCommonComponents(this IServiceCollection services)
        {
            services.AddTransient<KafkaMessageProducer>();
            services.AddTransient<ItemMessageProducer>();
            services.AddTransient<ItemGetter>();
            return services;
        }
    }
}
