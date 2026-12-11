using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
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
        StatusText.Foreground = Brushes.Black;

        try
        {
            List<Post> posts = await postService.GetPostsAsync();
            PostsListBox.ItemsSource = posts;
            CountText.Text = "Отримано публікацій: " + posts.Count;
            StatusText.Text = "Статус: Дані успішно завантажено.";
        }
        catch (ApiException ex)
        {
            PostsListBox.ItemsSource = null;
            CountText.Text = "Отримано публікацій: 0";
            StatusText.Text = "Статус: " + ex.Message;
            StatusText.Foreground = Brushes.Firebrick;
        }
        finally
        {
            LoadButton.IsEnabled = true;
        }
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
