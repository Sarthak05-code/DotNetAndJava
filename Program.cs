using System;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        var phpsession = new PHPSESSION();
        phpsession.Session_start();
        phpsession.Set("user_id", 42);
        phpsession.Set("role", "client");
        
        var userId = phpsession.Get<int>("user_id");     // 42
        string? role = phpsession.Get<string>("role");   // "client"
        
        phpsession.SessionDestroy();                     // clears _data, _sessionId, resets name

    }
}


class PHPSESSION
{
    private const string DefaultSessionName = "XASTRA123";
    private string _sessionName = DefaultSessionName;
    private string? _sessionId;
    private bool _isSessionActive;
    private readonly Dictionary<string, object?> _data = new();

    public string? SessionId => _isSessionActive ? _sessionId : null;

    public void Session_start()
    {
        if (_isSessionActive) return;

        _isSessionActive = true;
        _sessionId = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
    }

    public void Session_name(string customName)
    {
        if (!EnsureActive()) return;
        _sessionName = string.IsNullOrWhiteSpace(customName) ? DefaultSessionName : customName;
    }

    public void Session_name()
    {
        if (!EnsureActive()) return;
        _sessionName = DefaultSessionName;
    }

    public void Set(string key, object? value)
    {
        if (!EnsureActive()) return;
        _data[key] = value;
    }

    public object? Get(string key)
    {
        if (!EnsureActive()) return null;
        return _data.TryGetValue(key, out var value) ? value : null;
    }

    public T? Get<T>(string key)
    {
        if (!EnsureActive()) return default;
        return _data.TryGetValue(key, out var value) && value is T typed ? typed : default;
    }

    public void ShowSessionName() =>
        Console.WriteLine($"The session name is : {_sessionName}");

    public void SessionDestroy()
    {
        if (!_isSessionActive)
        {
            Console.WriteLine("No session is active.");
            return;
        }

        _data.Clear();
        _isSessionActive = false;
        _sessionId = null;
        _sessionName = DefaultSessionName;
    }

    private bool EnsureActive()
    {
        if (_isSessionActive) return true;
        Console.WriteLine("Session is not active, start it first");
        return false;
    }
}
