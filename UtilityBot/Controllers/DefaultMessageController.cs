namespace UtilityBot.Controllers;

public class DefaultMessageController
{
    private ITelegramBotClient _client;

    public DefaultMessageController(ITelegramBotClient client)
    {
        _client = client;
    }

    public async Task Handle(Message message,  CancellationToken cancellationToken)
    {
        Console.WriteLine($"Контроллер {GetType().Name} получил сообщение");
        await _client.SendMessage(message.Chat.Id, $"Получено сообщение не поддерживаемого формата", cancellationToken: cancellationToken);
    }
}

