using Supabase;
using MediScan.Api.Models;

namespace MediScan.Api.Services;

public interface ISupabaseService
{
    Client Client { get; }
    Task InitializeAsync();
}

public class SupabaseService : ISupabaseService
{
    private readonly IConfiguration _config;
    private Client? _client;

    public SupabaseService(IConfiguration config)
    {
        _config = config;
    }

    public Client Client
    {
        get
        {
            if (_client == null)
                throw new InvalidOperationException("Supabase client not initialized");
            return _client;
        }
    }

    public async Task InitializeAsync()
    {
        var url = _config["Supabase:Url"] ?? "";
        var key = _config["Supabase:ApiKey"] ?? "";
        
        var options = new SupabaseOptions
        {
            AutoConnectRealtime = false
        };

        _client = new Client(url, key, options);
        await _client.InitializeAsync();
    }
}
