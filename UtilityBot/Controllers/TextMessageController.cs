using Telegram.Bot.Types.ReplyMarkups;
using UtilityBot.Models;
using UtilityBot.Service;

namespace UtilityBot.Controllers;

public class TextMessageController
{
    private readonly ITelegramBotClient _client;
    private readonly IStorage _memoryStorage;
    public TextMessageController(ITelegramBotClient client, IStorage storage)
    {
        _client = client;
        _memoryStorage = storage;
    }

    public async Task Handle(Message message, CancellationToken ct)
    {
        Console.WriteLine($"Контроллер {GetType().Name} получил сообщение");
        if (message.Text == "/start")
        {
            var buttons = new List<InlineKeyboardButton[]>();
            buttons.Add(new[]
            {
                        InlineKeyboardButton.WithCallbackData($"Длинна сообщения" , $"Length"),
                        InlineKeyboardButton.WithCallbackData($"Сумма цифр" , $"Sum")
            });
            await _client.SendMessage(message.Chat.Id, $"<b>  Наш бот имеет 2 функции</b> {Environment.NewLine}" +
                       $"{Environment.NewLine}Узнать длинну сообщения и сложить числа из сообщения.{Environment.NewLine}", cancellationToken: ct, parseMode: ParseMode.Html, replyMarkup: new InlineKeyboardMarkup(buttons));

        }
        else
        {
            BotAction act = _memoryStorage.GetSession(message.From.Id).Action;
            if(act == BotAction.Length)
            {
                await _client.SendMessage(message.From.Id, Extensions.TextExtension.MessageLen(message.Text), cancellationToken: ct);
            }
            else if (act == BotAction.Sum)
            {
                await _client.SendMessage(message.From.Id, Extensions.CalculatorExtension.SumNumber(message.Text), cancellationToken: ct);
            }
            else
            {
                await _client.SendMessage(message.From.Id, "Вы не выбрали действие!", cancellationToken: ct);
            }
        }
    }
}


