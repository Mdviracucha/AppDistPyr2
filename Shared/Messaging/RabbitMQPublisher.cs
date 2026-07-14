using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace MiniErp.Backend.Shared.Messaging
{
    public class RabbitMQPublisher
    {
        private const string QueueName = "pagos_bancos";

        public async Task PublicarPagoBancoAsync(PagoBancoMessage mensaje)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };

            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var json = JsonSerializer.Serialize(mensaje);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: QueueName,
                body: body
            );
        }
    }
}