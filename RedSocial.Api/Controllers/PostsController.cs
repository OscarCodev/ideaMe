using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RedSocial.Api.Data;
using RedSocial.Api.DTOs;
using RedSocial.Api.Hubs;
using RedSocial.Api.Models;
using System.Security.Claims;

namespace RedSocial.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHubContext<PostHub> _hubContext;

    public PostsController(AppDbContext context, IHubContext<PostHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<ActionResult<List<PostDto>>> GetPosts()
    {
        var currentUserId = GetCurrentUserId();
        
        var posts = await _context.Posts
            .Include(p => p.User)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
                .ThenInclude(c => c.User)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PostDto
            {
                Id = p.Id,
                Content = p.Content,
                CreatedAt = p.CreatedAt,
                User = new UserDto
                {
                    Id = p.User.Id,
                    Username = p.User.Username,
                    Email = p.User.Email,
                    Avatar = p.User.Avatar
                },
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count,
                IsLikedByCurrentUser = p.Likes.Any(l => l.UserId == currentUserId),
                Comments = p.Comments.OrderBy(c => c.CreatedAt).Select(c => new CommentDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    User = new UserDto
                    {
                        Id = c.User.Id,
                        Username = c.User.Username,
                        Email = c.User.Email,
                        Avatar = c.User.Avatar
                    }
                }).ToList()
            })
            .ToListAsync();

        return Ok(posts);
    }

    [HttpPost]
    public async Task<ActionResult<PostDto>> CreatePost(CreatePostDto createPostDto)
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return Unauthorized();

        var post = new Post
        {
            Content = createPostDto.Content,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        var postDto = new PostDto
        {
            Id = post.Id,
            Content = post.Content,
            CreatedAt = post.CreatedAt,
            User = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Avatar = user.Avatar
            },
            LikesCount = 0,
            CommentsCount = 0,
            IsLikedByCurrentUser = false,
            Comments = new List<CommentDto>()
        };

        // Notificar a todos los clientes conectados en tiempo real
        await _hubContext.Clients.All.SendAsync("ReceiveNewPost", postDto);

        return Ok(postDto);
    }

    [HttpPost("{postId}/like")]
    public async Task<IActionResult> LikePost(int postId)
    {
        var userId = GetCurrentUserId();
        var post = await _context.Posts
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == postId);

        if (post == null)
            return NotFound();

        var existingLike = await _context.Likes
            .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

        if (existingLike != null)
        {
            _context.Likes.Remove(existingLike);
        }
        else
        {
            var like = new Like
            {
                PostId = postId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Likes.Add(like);
        }

        await _context.SaveChangesAsync();

        var likesCount = await _context.Likes.CountAsync(l => l.PostId == postId);

        // Notificar cambio de likes en tiempo real
        await _hubContext.Clients.All.SendAsync("ReceivePostLiked", postId, likesCount);

        return Ok();
    }

    [HttpPost("{postId}/comment")]
    public async Task<ActionResult<CommentDto>> AddComment(int postId, CreateCommentDto createCommentDto)
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);
        var post = await _context.Posts.FindAsync(postId);

        if (user == null || post == null)
            return NotFound();

        var comment = new Comment
        {
            Content = createCommentDto.Content,
            PostId = postId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        var commentDto = new CommentDto
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            User = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Avatar = user.Avatar
            }
        };

        // Notificar nuevo comentario en tiempo real
        await _hubContext.Clients.All.SendAsync("ReceiveNewComment", postId, commentDto);

        return Ok(commentDto);
    }

    [HttpDelete("{postId}")]
    public async Task<IActionResult> DeletePost(int postId)
    {
        var userId = GetCurrentUserId();
        var post = await _context.Posts.FindAsync(postId);

        if (post == null)
            return NotFound();

        if (post.UserId != userId)
            return Forbid();

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        // Notificar eliminación en tiempo real
        await _hubContext.Clients.All.SendAsync("ReceivePostDeleted", postId);

        return Ok();
    }
}
