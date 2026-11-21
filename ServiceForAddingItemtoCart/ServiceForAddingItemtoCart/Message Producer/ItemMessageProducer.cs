using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceForAddingItemtoCart.Kafka;
using ServiceForAddingItemtoCart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceForAddingItemtoCart.Message_Producer
{
    public class ItemMessageProducer
    {
        private readonly IConfiguration _configuration;
        private readonly string topicName;
        private readonly ILogger<ItemMessageProducer> _logger;
        private KafkaMessageProducer _kafkaMessageProducer;

        public ItemMessageProducer(IConfiguration configuration, KafkaMessageProducer kafkaMessageProducer, ILogger<ItemMessageProducer>logger)
        {
            _configuration = configuration;
            _kafkaMessageProducer = kafkaMessageProducer;
            _logger = logger;
        }

        public async Task SendItemAsEventToAddInCart(ItemToAddInCart itemToAddInCart)
        {
          var producerConfiguration=_kafkaMessageProducer.SetUpProducerClientConfiguration();
          using var producer = new ProducerBuilder<Null, string>(producerConfiguration).Build();
          string itemAsPayload = JsonSerializer.Serialize(itemToAddInCart);
          Console.WriteLine("Sending the item to add in cart to the Kafka Topic");
            var message = new Message<Null, string>
            {
                Value = itemAsPayload,
            };
            var deliveryResult = await producer.ProduceAsync(_configuration["MessageDetails:Topic_Name"], message);
            Console.WriteLine(deliveryResult);
        }
    }
}
