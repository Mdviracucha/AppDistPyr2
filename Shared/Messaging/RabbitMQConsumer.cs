using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MiniErp.Backend.Shared.Messaging
{
    public class RabbitMQConsumer : BackgroundService
    {
        private const string QueueName = "pagos_bancos";

        private readonly IServiceProvider _serviceProvider;

        public RabbitMQConsumer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };

            var connection = await factory.CreateConnectionAsync(stoppingToken);
            var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken
            );

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, args) =>
            {
                try
                {
                    var body = args.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);

                    var mensaje = JsonSerializer.Deserialize<PagoBancoMessage>(json);

                    if (mensaje != null)
                    {
                        using var scope = _serviceProvider.CreateScope();

                        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                        var tipoIngreso = await db.TiposMovimiento
                            .FirstOrDefaultAsync(t =>
                                t.Tipo.ToLower() == "ingreso" &&
                                t.Estado.ToLower() == "activo",
                                stoppingToken);

                        if (tipoIngreso != null)
                        {
                            var service = scope.ServiceProvider.GetRequiredService<MovimientoBancarioService>();

                            var dto = new MovimientoBancarioCrearDTO
                            {
                                IdBanco = mensaje.IdBanco,
                                IdTipoMovimiento = tipoIngreso.IdTipoMovimiento,
                                Origen = mensaje.Origen,
                                NumeroDocumento = mensaje.NumeroDocumento,
                                Valor = mensaje.Valor
                            };

                            await service.RegistrarMovimientoAsync(dto);
                        }
                    }

                    await channel.BasicAckAsync(args.DeliveryTag, false, stoppingToken);
                }
                catch
                {
                    await channel.BasicNackAsync(args.DeliveryTag, false, true, stoppingToken);
                }
            };

            await channel.BasicConsumeAsync(
                queue: QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken
            );

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}