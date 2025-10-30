using Newtonsoft.Json;
using NewPostApp.Models;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace NewPostApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<List<Post>> GetPostsAsync()
        {
            var url = "https://jsonplaceholder.typicode.com/posts";
            var response = await _httpClient.GetStringAsync(url);
            var posts = JsonConvert.DeserializeObject<List<Post>>(response);
            return posts ?? new List<Post>();
        }
    }
}
