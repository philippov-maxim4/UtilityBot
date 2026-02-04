using UtilityBot.Controllers;
using UtilityBot.Service;

namespace UtilityBot;

public class Program
{
    public static async Task Main()
    {
        Console.OutputEncoding = Encoding.Unicode;

        // Объект, отвечающий за постоянный жизненный цикл приложения
        var host = new HostBuilder()
            .ConfigureServices((hostContext, services) => ConfigureServices(services)) // Задаем конфигурацию
            .UseConsoleLifetime() // Позволяет поддерживать приложение активным в консоли
            .Build(); // Собираем

        Console.WriteLine("Сервис запущен");
        // Запускаем сервис
        await host.RunAsync();
        Console.WriteLine("Сервис остановлен");
    }

    static void ConfigureServices(IServiceCollection services)
    {
       
        services.AddSingleton<IStorage, MemoryStorage>();
      
        services.AddTransient<DefaultMessageController>();
        services.AddTransient<TextMessageController>();
        services.AddTransient<InlineKeyboardController>();

        // ссылка на бота: https://t.me/UtilityBot9494_bot
        services.AddSingleton<ITelegramBotClient>(provider => new TelegramBotClient("8051465656:AAFMSwU1-Hi6j2rqK4wETh2FcyiPFZLciJg"));
 
        services.AddHostedService<Bot>();
    }
}