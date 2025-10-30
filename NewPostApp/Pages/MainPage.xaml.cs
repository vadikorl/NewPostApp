using NewPostApp.Models;
using NewPostApp.Services;

namespace NewPostApp.Pages
{
    public partial class MainPage : ContentPage
    {
        private readonly ApiService _apiService = new ApiService();

        public MainPage()
        {
            InitializeComponent();
            LoadPosts();
        }

        private async void LoadPosts()
        {
            try
            {
                LoadingIndicator.IsRunning = true;
                LoadingIndicator.IsVisible = true;

                var posts = await _apiService.GetPostsAsync();

                PostsCollectionView.ItemsSource = posts;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
                PostsCollectionView.IsVisible = true;
            }
        }
    }
}
