using RabbitMQ.Client;
using System.Text;
using System.Threading.Channels;
using shared.models;
using System.Text.Json;

namespace Api.Services
{
    public class RabbitMqService
    {
        private readonly ConnectionFactory _factory;
        private IConnection? _connection;
        private IChannel? _channel;
        public RabbitMqService()
        {
            _factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        }


        private async Task<IChannel> GetChannelAsync()
        {
            if (_connection == null)
                _connection = await _factory.CreateConnectionAsync();

            if (_channel == null)
                _channel = await _connection.CreateChannelAsync();

            return _channel;
        }

        public async Task SendMessageAsync(string queue,DocumentMessage message)
        {
            var channel = await GetChannelAsync();

            await channel.QueueDeclareAsync(
                queue: queue,
                durable:true,
                exclusive: false,
                autoDelete: true    
            );
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(
                exchange:"",
                routingKey:queue,
                body: body
            );
        }
        
    }

}