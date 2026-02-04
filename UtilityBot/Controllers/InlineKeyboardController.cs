using UtilityBot.Models;
using UtilityBot.Service;

namespace UtilityBot.Controllers;

public class InlineKeyboardController
{
    private readonly ITelegramBotClient _client;
    private readonly IStorage _memoryStorage;

    public InlineKeyboardController(ITelegramBotClient client, IStorage memoryStorage)
    {
        _client = client;
        _memoryStorage = memoryStorage;
    }

    public async Task Handle(CallbackQuery? callback, CancellationToken ct)
    {
        Console.WriteLine($"Контроллер {GetType().Name} получил сообщение");
        if (callback?.Data == null)
            return;
        Console.WriteLine($"Контроллер {GetType().Name} обнаружил нажатие на кнопку data:" + callback.Data);
        if (callback.Data == "Sum")
        {
            _memoryStorage.GetSession(callback.From.Id).Action = BotAction.Sum;
            await _client.SendMessage(callback.From.Id,
                $"<b>Сумма чисел</b>" +
                $"{Environment.NewLine}Можно поменять в главном меню. Введите числа через пробел", cancellationToken: ct, parseMode: ParseMode.Html);
        }
        else if (callback.Data == "Length")
        {
            _memoryStorage.GetSession(callback.From.Id).Action = BotAction.Length;
            await _client.SendMessage(callback.From.Id, $"<b>Длинна сообщения</b>" + $"{Environment.NewLine}Можно поменять в главном меню. Отправьте сообщение, а бот напишет его длинну", cancellationToken: ct, parseMode: ParseMode.Html);
        }

    }
}
