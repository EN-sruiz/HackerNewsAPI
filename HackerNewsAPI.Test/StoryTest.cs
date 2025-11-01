using HackerNewsAPI.Models;
using HackerNewsAPI.Repositories.Interfaces;
using HackerNewsAPI.Services;
using HackerNewsAPI.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;

namespace HackerNewsAPI.Test
{
    [TestFixture]
    public class StoryTest
    {
        private readonly IStoryRepository _storyRepository = Substitute.For<IStoryRepository>();
        private readonly IMemoryCache _memoryCache = Substitute.For<IMemoryCache>();
        private readonly StoryService _storyService;

        public StoryTest()
        {
            _storyService = new StoryService(_storyRepository, _memoryCache);
        }

        [Test]
        public async Task GetNewStories_ShouldReturnATypedList()
        {

            _memoryCache.TryGetValue(Arg.Any<object>, out List<Story> stories).Returns(false);
            _storyRepository.GetNewStoriesAsync().Returns(new List<Story>());
            var result = await _storyService.GetNewStoriesAsync();
            Assert.That(result, Is.TypeOf<List<Story>>());
        }

        [Test]
        public async Task GetNewStories_ShouldReturnAllItemsWithURL()
        {
            List<Story> mockStories = new List<Story>() {
            new Story()
            {
                By = "mickayz",
                Descendants = 0,
                Id = 45776416,
                Score = 3,
                Time = 1761942937,
                Title = "Agents Rule of Two: A Practical Approach to AI Agent Security",
                Type = "story",
                Url = "https://ai.meta.com/blog/practical-ai-agent-security/?_fb_noscript=1"
            },
            new Story()
            {
                By = "klaussilveira",
                Descendants = 0,
                Id = 45776440,
                Score = 1,
                Time = 1761943083,
                Title = "Mathesar 0.7.0 released with CSV imports, file uploads and PostgreSQL 18 support",
                Type = "story",
                Url = "https://docs.mathesar.org/0.7.0/releases/0.7.0/"
            }};

            _memoryCache.TryGetValue(Arg.Any<object>, out List<Story> stories).Returns(false);
            _storyRepository.GetNewStoriesAsync().Returns(mockStories);
            List<Story> result = await _storyService.GetNewStoriesAsync();
            Assert.That(result.All(x => x.Url != null));
        }
        [Test]
        public async Task GetNewStories_ShouldReturnAOrderListByTime()
        {
            List<Story> mockStories = new List<Story>() {
            new Story()
            {
                By = "mickayz",
                Descendants = 0,
                Id = 45776416,
                Score = 3,
                Time = 1761942937,
                Title = "Agents Rule of Two: A Practical Approach to AI Agent Security",
                Type = "story",
                Url = "https://ai.meta.com/blog/practical-ai-agent-security/?_fb_noscript=1"
            },
            new Story()
            {
                By = "klaussilveira",
                Descendants = 0,
                Id = 45776440,
                Score = 1,
                Time = 1761943083,
                Title = "Mathesar 0.7.0 released with CSV imports, file uploads and PostgreSQL 18 support",
                Type = "story",
                Url = "https://docs.mathesar.org/0.7.0/releases/0.7.0/"
            }};

            _memoryCache.TryGetValue(Arg.Any<object>, out List<Story> stories).Returns(false);
            _storyRepository.GetNewStoriesAsync().Returns(mockStories);
            List<Story> result = await _storyService.GetNewStoriesAsync();
            Assert.That(result.FirstOrDefault().Time == result.Max(x => x.Time));
        }

    }
}