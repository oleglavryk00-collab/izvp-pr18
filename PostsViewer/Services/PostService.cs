using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using PostsViewer.Models;

namespace PostsViewer.Services;

public class PostService
{
    private const string Url = "https://jsonplaceholder.typicode.com/posts";

    private static readonly HttpClient client = new();

    public async Task<List<Post>> GetPostsAsync()
    {
        HttpResponseMessage response = await client.GetAsync(Url);
        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        List<Post>? posts = JsonSerializer.Deserialize<List<Post>>(json);

        return posts ?? new List<Post>();
    }
}
