using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceForAddingItemtoCart.Kafka
{
    public class KafkaMessageProducer
    {
        private readonly IConfiguration _configuration;

        public KafkaMessageProducer(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public ProducerConfig SetUpProducerClientConfiguration()
        {
            var config = new ProducerConfig
            {
                BootstrapServers = _configuration["apacheConfiguration:Apache_LocalHost"],
                ClientId = _configuration["MessageDetails:Client_Id"],
                BrokerAddressFamily = BrokerAddressFamily.V4
            };
            return config;
        }
    }
}
