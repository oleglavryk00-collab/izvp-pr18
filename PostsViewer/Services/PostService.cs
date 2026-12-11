using System.Collections.Generic;
using System.Net;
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
        try
        {
            HttpResponseMessage response = await client.GetAsync(Url);

            if (!response.IsSuccessStatusCode)
            {
                throw new ApiException(GetHttpErrorMessage(response.StatusCode));
            }

            string json = await response.Content.ReadAsStringAsync();
            List<Post>? posts = JsonSerializer.Deserialize<List<Post>>(json);

            return posts ?? new List<Post>();
        }
        catch (HttpRequestException)
        {
            throw new ApiException("Не вдалося підключитися до сервера.");
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("Сервер не відповідає. Спробуйте ще раз.");
        }
        catch (JsonException)
        {
            throw new ApiException("Сервер повернув некоректні дані.");
        }
    }

    private static string GetHttpErrorMessage(HttpStatusCode code)
    {
        int number = (int)code;

        if (code == HttpStatusCode.NotFound)
        {
            return "Помилка HTTP 404. Ресурс не знайдено.";
        }

        if (number >= 500)
        {
            return "Помилка HTTP " + number + ". Помилка на сервері.";
        }

        return "Помилка HTTP " + number + ".";
    }
}
