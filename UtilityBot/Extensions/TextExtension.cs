namespace UtilityBot.Extensions;

public static class TextExtension
{
    public static string MessageLen(string message)
    {
        return "Длинна сообщения:" + message.Length.ToString();
    }
}
