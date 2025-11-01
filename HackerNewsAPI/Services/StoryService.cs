using HackerNewsAPI.Models;
using HackerNewsAPI.Repositories.Interfaces;
using HackerNewsAPI.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace HackerNewsAPI.Services
{
    public class StoryService : IStoryService
    {
        private readonly IStoryRepository _storyRepository;
        private readonly IMemoryCache _memoryCache;
        private readonly MemoryCacheEntryOptions _memoryCacheEntryOptions;
        private readonly string _cacheKey;
        public StoryService(IStoryRepository storyRepository,
            IMemoryCache memoryCache)
        {
            _storyRepository = storyRepository;
            _memoryCache = memoryCache;
            _memoryCacheEntryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60),
                SlidingExpiration = TimeSpan.FromMinutes(30)
            };
            _cacheKey = "stories";
        }

        public async Task<List<Story>> GetNewStoriesAsync()
        {
            _memoryCache.TryGetValue(_cacheKey, out List<Story>? stories);
            if (stories == null)
            {

                stories = await _storyRepository.GetNewStoriesAsync();
                stories = stories.Where(x => x.Url != null)
                    .OrderByDescending(x => x.Time )
                    .ToList();
                _memoryCache.Set(_cacheKey, stories, _memoryCacheEntryOptions);
            }
            return stories;
        }

        public async Task<List<Story>> GetSearchByTitleAsync(string Title)
        {
            List<Story> stories = await GetNewStoriesAsync();
            return stories.Where(x => x.Title.ToLower().Contains(Title)).ToList();
        }


    }
}