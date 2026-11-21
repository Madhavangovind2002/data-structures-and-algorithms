using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceForAddingItemtoCart.Helpers;
using ServiceForAddingItemtoCart.Kafka;
public class Program 
{
   static async Task  Main(string[] args)
   {
        var host = Host.CreateDefaultBuilder(args)
        .ConfigureHostConfiguration(configBuilder =>
        {
            configBuilder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        })
        .ConfigureServices((context, services) =>
        {
            services.AddCommonComponents();
        }).Build();

        using (var scope = host.Services.CreateScope())
        {
            var itemGetter = scope.ServiceProvider.GetRequiredService<ItemGetter>();
            await itemGetter.CallItemProducerToAddToCart();
        }
   }
}
