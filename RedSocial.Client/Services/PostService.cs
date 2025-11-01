using System.Net.Http.Headers;
using System.Net.Http.Json;
using RedSocial.Client.Models;

namespace RedSocial.Client.Services;

public interface IPostService
{
    Task<List<PostDto>> GetPosts();
    Task<PostDto?> CreatePost(CreatePostDto createPostDto);
    Task<bool> LikePost(int postId);
    Task<CommentDto?> AddComment(int postId, CreateCommentDto createCommentDto);
    Task<bool> DeletePost(int postId);
}

public class PostService : IPostService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public PostService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private async Task SetAuthHeader()
    {
        var token = await _authService.GetToken();
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<PostDto>> GetPosts()
    {
        try
        {
            await SetAuthHeader();
            var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>("/api/posts");
            return posts ?? new List<PostDto>();
        }
        catch
        {
            return new List<PostDto>();
        }
    }

    public async Task<PostDto?> CreatePost(CreatePostDto createPostDto)
    {
        try
        {
            await SetAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("/api/posts", createPostDto);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PostDto>();
            }
            
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> LikePost(int postId)
    {
        try
        {
            await SetAuthHeader();
            var response = await _httpClient.PostAsync($"/api/posts/{postId}/like", null);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<CommentDto?> AddComment(int postId, CreateCommentDto createCommentDto)
    {
        try
        {
            await SetAuthHeader();
            var response = await _httpClient.PostAsJsonAsync($"/api/posts/{postId}/comment", createCommentDto);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<CommentDto>();
            }
            
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> DeletePost(int postId)
    {
        try
        {
            await SetAuthHeader();
            var response = await _httpClient.DeleteAsync($"/api/posts/{postId}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
