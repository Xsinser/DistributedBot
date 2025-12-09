using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TMP.Telegram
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
            public void Start()
            {

                _botClient = new TelegramBotClient(_token);
                _botClient.OnMessage += OnMessage;
            }

            public async Task OnMessage(Message message, UpdateType updateType)
            {
                if (message.Text is null) return;
                await _botClient.SendMessage(message.Chat, message.Text);
            }
        }
    }
}
