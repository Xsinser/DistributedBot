using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Message.Getter
{
    internal class Program
    {
        private static string _token = "7309388324:AAFdmVCRi8j8NC5Qk7mQo4Pb68gvjaOx2Q0";
        static void Main(string[] args)
        {
            var client = new Client();
            client.Start();
            Console.ReadKey();
        }

        public class Client()
        {
            private TelegramBotClient _botClient;
            ConnectionFactory _factory;= new ConnectionFactory { HostName = "192.168.50.100" };
            public void Start()
            {

                _botClient = new TelegramBotClient(_token);
                _botClient.OnMessage += OnMessage;
            }

            public async Task OnMessage(Telegram.Bot.Types.Message message, UpdateType updateType)
            {
                //if (message.Text is null) return;
                //await _botClient.SendMessage(message.Chat, message.Text);
                using var connection = await factory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();

                await channel.QueueDeclareAsync(queue: "test_queue", durable: false, exclusive: false, autoDelete: false, arguments: null);

                const string message = "Hello World!3";
                var body = Encoding.UTF8.GetBytes(message);

                await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "test_queue", body: body);
            }
        }
    }
}
