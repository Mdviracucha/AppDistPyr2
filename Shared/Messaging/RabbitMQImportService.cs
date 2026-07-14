using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Services;
using RabbitMQ.Client;

namespace MiniErp.Backend.Shared.Messaging
{
    public class RabbitMQImportService
    {
        private const string QueueName = "pagos_bancos";

        private readonly IServiceProvider _serviceProvider;

        public RabbitMQImportService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<ImportacionColaRespuestaDTO> ImportarAsync()
        {
            int importados = 0;
            int errores = 0;

            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                ClientProvidedName = "ERP-G13-Importador-Bancos"
            };

            await using var connection =
                await factory.CreateConnectionAsync();

            await using var channel =
                await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            while (true)
            {
                // autoAck = false:
                // el mensaje no desaparece hasta procesarlo correctamente.
                var resultado = await channel.BasicGetAsync(
                    queue: QueueName,
                    autoAck: false
                );

                if (resultado == null)
                {
                    break;
                }

                try
                {
                    var json = Encoding.UTF8.GetString(
                        resultado.Body.ToArray()
                    );

                    var mensaje =
                        JsonSerializer.Deserialize<PagoBancoMessage>(json);

                    if (mensaje == null)
                    {
                        throw new Exception(
                            "El mensaje recibido no tiene un formato válido."
                        );
                    }

                    using var scope =
                        _serviceProvider.CreateScope();

                    var db = scope.ServiceProvider
                        .GetRequiredService<ApplicationDbContext>();

                    var movimientoService = scope.ServiceProvider
                        .GetRequiredService<MovimientoBancarioService>();

                    var tipoIngreso = await db.TiposMovimiento
                        .FirstOrDefaultAsync(t =>
                            t.Tipo.ToLower() == "ingreso" &&
                            t.Estado.ToLower() == "activo"
                        );

                    if (tipoIngreso == null)
                    {
                        throw new Exception(
                            "No existe un tipo de movimiento de ingreso activo."
                        );
                    }

                    // Evita importar dos veces el mismo documento.
                    var yaExiste = await db.MovimientosBancarios
                        .AnyAsync(m =>
                            m.Origen == mensaje.Origen &&
                            m.NumeroDocumento == mensaje.NumeroDocumento
                        );

                    if (!yaExiste)
                    {
                        var dto = new MovimientoBancarioCrearDTO
                        {
                            IdBanco = mensaje.IdBanco,
                            IdTipoMovimiento =
                                tipoIngreso.IdTipoMovimiento,
                            Origen = mensaje.Origen,
                            NumeroDocumento =
                                mensaje.NumeroDocumento,
                            Valor = mensaje.Valor
                        };

                        await movimientoService
                            .RegistrarMovimientoAsync(dto);
                    }

                    // Solo aquí RabbitMQ elimina el mensaje.
                    await channel.BasicAckAsync(
                        deliveryTag: resultado.DeliveryTag,
                        multiple: false
                    );

                    importados++;
                }
                catch
                {
                    errores++;

                    // El mensaje vuelve a la cola si falla.
                    await channel.BasicNackAsync(
                        deliveryTag: resultado.DeliveryTag,
                        multiple: false,
                        requeue: true
                    );

                    // Se detiene para evitar procesar
                    // repetidamente el mismo mensaje con error.
                    break;
                }
            }

            return new ImportacionColaRespuestaDTO
            {
                MensajesImportados = importados,
                MensajesConError = errores,
                Mensaje = importados > 0
                    ? $"Se importaron {importados} transacción(es) correctamente."
                    : errores > 0
                        ? "No se pudo importar la transacción pendiente."
                        : "No existen transacciones pendientes en RabbitMQ."
            };
        }

        public async Task<uint> ConsultarPendientesAsync()
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                ClientProvidedName = "ERP-G13-Consulta-Cola"
            };

            await using var connection =
                await factory.CreateConnectionAsync();

            await using var channel =
                await connection.CreateChannelAsync();

            var resultado = await channel.QueueDeclarePassiveAsync(
                QueueName
            );

            return resultado.MessageCount;
        }
    }
}