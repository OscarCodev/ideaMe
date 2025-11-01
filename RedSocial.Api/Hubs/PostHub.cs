using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RedSocial.Api.Hubs;

[Authorize]
public class PostHub : Hub
{
    public async Task NotifyNewPost(object post)
    {
        await Clients.All.SendAsync("ReceiveNewPost", post);
    }

    public async Task NotifyPostDeleted(int postId)
    {
        await Clients.All.SendAsync("ReceivePostDeleted", postId);
    }

    public async Task NotifyPostLiked(int postId, int likesCount)
    {
        await Clients.All.SendAsync("ReceivePostLiked", postId, likesCount);
    }

    public async Task NotifyNewComment(int postId, object comment)
    {
        await Clients.All.SendAsync("ReceiveNewComment", postId, comment);
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
        Console.WriteLine($"? Usuario conectado: {Context.ConnectionId}");
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
        Console.WriteLine($"? Usuario desconectado: {Context.ConnectionId}");
    }
}
