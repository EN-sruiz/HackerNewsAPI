using HackerNewsAPI.Models;
using HackerNewsAPI.Models.Options;
using HackerNewsAPI.Repositories.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HackerNewsAPI.Repositories
{
    public class StoryRepository : IStoryRepository
    {
        private readonly IOptions<UrlOptions> _options;

        public StoryRepository(IOptions<UrlOptions> options)
        {
            _options = options;
        }

        public async Task<List<Story>> GetNewStoriesAsync()
        {
            List<Story> stories = new List<Story>();
            try
            {
                List<int> storiesIds = JsonConvert.DeserializeObject<List<int>>(await GetHackerNewsAsync(_options.Value.HackerNewsURL + "newstories.json"));
                foreach (int id in storiesIds)
                {
                    stories.Add(await GetByIAsync(id));
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return stories;
        }
        private async Task<Story> GetByIAsync(int Id)
        {
            try
            {
                return JsonConvert.DeserializeObject<Story>(await GetHackerNewsAsync(_options.Value.HackerNewsURL + $"item/{Id}.json"));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<string> GetHackerNewsAsync(string Url)
        {
            using (var client = new HttpClient())
            {
                return await client.GetStringAsync(Url);
            }
        }
    }
}