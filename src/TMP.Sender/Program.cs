using RabbitMQ.Client;
using System.Text;

namespace TMP.Sender
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            var factory = new ConnectionFactory { HostName = "192.168.50.100" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "test_queue", durable: false, exclusive: false, autoDelete: false, arguments: null);

            const string message = "Hello World!3";
            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "test_queue", body: body);
            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "test_queue", body: body);
            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "test_queue", body: body);
            Console.WriteLine($" [x] Sent {message}");

            Console.WriteLine(" Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}
