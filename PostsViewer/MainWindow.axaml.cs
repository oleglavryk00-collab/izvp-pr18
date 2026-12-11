using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PostsViewer.Models;
using PostsViewer.Services;

namespace PostsViewer;

public partial class MainWindow : Window
{
    private readonly PostService postService = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void LoadButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadButton.IsEnabled = false;
        StatusText.Text = "Статус: Завантаження...";

        try
        {
            List<Post> posts = await postService.GetPostsAsync();
            PostsListBox.ItemsSource = posts;
            CountText.Text = "Отримано публікацій: " + posts.Count;
            StatusText.Text = "Статус: Дані успішно завантажено.";
        }
        catch (HttpRequestException)
        {
            StatusText.Text = "Статус: Помилка завантаження. Не вдалося отримати дані з сервера.";
        }
        catch (TaskCanceledException)
        {
            StatusText.Text = "Статус: Помилка завантаження. Сервер не відповідає.";
        }
        catch (JsonException)
        {
            StatusText.Text = "Статус: Помилка завантаження. Сервер повернув некоректні дані.";
        }

        LoadButton.IsEnabled = true;
    }

    private void PostsListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (PostsListBox.SelectedItem is Post post)
        {
            IdText.Text = "ID: " + post.Id;
            TitleText.Text = "Заголовок: " + post.Title;
            BodyText.Text = "Текст: " + post.Body;
        }
        else
        {
            IdText.Text = "ID:";
            TitleText.Text = "Заголовок:";
            BodyText.Text = "Текст:";
        }
    }
}
