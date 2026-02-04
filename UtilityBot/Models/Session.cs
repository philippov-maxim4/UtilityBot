namespace UtilityBot.Models;

public enum BotAction
{
    Sum,
    Length,
    None
}

public class Session
{
    public long chatId { get; set; }
    public BotAction Action { get; set; }

}
