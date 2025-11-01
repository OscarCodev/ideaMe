using Microsoft.AspNetCore.SignalR.Client;
using RedSocial.Client.Models;

namespace RedSocial.Client.Services;

public interface ISignalRService
{
    Task StartConnection(string token);
    Task StopConnection();
    event Action<PostDto>? OnNewPost;
    event Action<int>? OnPostDeleted;
    event Action<int, int>? OnPostLiked;
    event Action<int, CommentDto>? OnNewComment;
}

public class SignalRService : ISignalRService
{
    private HubConnection? _hubConnection;
    private readonly string _hubUrl = "http://localhost:5000/hubs/posts";

    public event Action<PostDto>? OnNewPost;
    public event Action<int>? OnPostDeleted;
    public event Action<int, int>? OnPostLiked;
    public event Action<int, CommentDto>? OnNewComment;

    public async Task StartConnection(string token)
    {
        if (_hubConnection != null)
        {
            await StopConnection();
        }

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(_hubUrl, options =>
            {
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .WithAutomaticReconnect()
            .Build();

        // Registrar eventos de SignalR
        _hubConnection.On<PostDto>("ReceiveNewPost", (post) =>
        {
            OnNewPost?.Invoke(post);
        });

        _hubConnection.On<int>("ReceivePostDeleted", (postId) =>
        {
            OnPostDeleted?.Invoke(postId);
        });

        _hubConnection.On<int, int>("ReceivePostLiked", (postId, likesCount) =>
        {
            OnPostLiked?.Invoke(postId, likesCount);
        });

        _hubConnection.On<int, CommentDto>("ReceiveNewComment", (postId, comment) =>
        {
            OnNewComment?.Invoke(postId, comment);
        });

        try
        {
            await _hubConnection.StartAsync();
            Console.WriteLine("? Conectado a SignalR Hub - Tiempo Real Activado");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"? Error conectando a SignalR: {ex.Message}");
        }
    }

    public async Task StopConnection()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
            Console.WriteLine("?? Desconectado de SignalR Hub");
        }
    }
}
