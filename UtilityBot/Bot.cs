using UtilityBot.Controllers;

namespace UtilityBot;

public class Bot : BackgroundService
{

    private ITelegramBotClient _client;

    private InlineKeyboardController _inlineKeyboardController;
    private TextMessageController _textMessageController;
    private DefaultMessageController _defaultMessageController;

    public Bot(ITelegramBotClient client, InlineKeyboardController inlineKeyboardController, TextMessageController textMessageController, DefaultMessageController defaultMessageController)
    {
        _client = client;
        _inlineKeyboardController = inlineKeyboardController;
        _textMessageController=textMessageController;
        _defaultMessageController=defaultMessageController;
    }

    async Task UpdateHandler(ITelegramBotClient botClient, Update update, CancellationToken ct)
    {
        if (update.Type == UpdateType.CallbackQuery)
        {
            await _inlineKeyboardController.Handle(update.CallbackQuery, ct);
            return;
        }
        if (update.Type == UpdateType.Message)
        {
            switch (update.Message!.Type)
            {
                case MessageType.Text:
                    await _textMessageController.Handle(update.Message, ct);
                    return;
                default:
                    await _defaultMessageController.Handle(update.Message, ct);
                    return;
            }
        }
    }

    Task ErrorHandler(ITelegramBotClient botClient, Exception exception, CancellationToken ct)
    {
        var errorMessage = exception switch
        {
            ApiRequestException apiRequestException
                => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
            _ => exception.ToString()
        };

        Console.WriteLine(errorMessage);

        Console.WriteLine("Ожидаем 10 секунд перед повторным подключением.");
        Thread.Sleep(10000);
        return Task.CompletedTask;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _client.StartReceiving(UpdateHandler, ErrorHandler, new ReceiverOptions() { AllowedUpdates = { } }, stoppingToken);
        Console.WriteLine("Бот запущен");
        return Task.CompletedTask;
    }
}
