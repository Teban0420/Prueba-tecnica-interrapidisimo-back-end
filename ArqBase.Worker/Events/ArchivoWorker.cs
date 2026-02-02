using ArqBase.Domain.Dto;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;
using System.Text;
using ArqBase.Application.Interfaces;
using ArqBase.Infrastructure.Mq;

namespace ArqBase.Worker.Events
{   
    public class ArchivoWorker : BackgroundService
    {
        private readonly EventosMq _mq;
        private readonly IBucketS3 _buckets3;

        public ArchivoWorker(EventosMq mq, IBucketS3 buckets3)
        {
            _mq = mq;             
            _buckets3 = buckets3;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var channel = _mq.Channel;
            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var evento = JsonSerializer.Deserialize<EventoDto>(json)!;

                    // subida a S3
                    await _buckets3.SubirArchivoBucketS3();
                    // enviar peticion via webhook
                    await EnviarWebHook();
                    await channel.BasicAckAsync(ea.DeliveryTag, false);

                }
                catch (Exception ex)
                {                    
                    await channel.BasicNackAsync(ea.DeliveryTag, false, true);
                }

            };

            await channel.BasicConsumeAsync( queue: _mq.QueueName, autoAck: false, consumer: consumer);
            await Task.Delay(-1, stoppingToken);
        }


        /// <summary>
        /// metodo para responder via web hook
        /// </summary>
        /// <returns></returns>
        private async Task EnviarWebHook()
        {

        }
               

    }
}
