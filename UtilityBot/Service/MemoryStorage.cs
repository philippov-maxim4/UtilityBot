using UtilityBot.Models;

namespace UtilityBot.Service;

public class MemoryStorage : IStorage
{
    private readonly ConcurrentDictionary<long, Session> _sessions;

    public MemoryStorage()
    {
        _sessions = new ConcurrentDictionary<long, Session>();
    }

    public Session GetSession(long chatId)
    {
        if(_sessions.ContainsKey(chatId)) return _sessions[chatId];

        Session ses = new Session() { chatId = chatId, Action=BotAction.None };
        _sessions.TryAdd(chatId, ses);
        return ses;
    }
}
