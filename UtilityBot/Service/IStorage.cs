namespace UtilityBot.Service;

public interface IStorage
{
    public Models.Session GetSession(long chatId);
}

