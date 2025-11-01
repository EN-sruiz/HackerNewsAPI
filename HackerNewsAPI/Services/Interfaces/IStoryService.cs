using HackerNewsAPI.Models;

namespace HackerNewsAPI.Services.Interfaces
{
    public interface IStoryService
    {
        Task<List<Story>> GetNewStoriesAsync();
        Task<List<Story>> GetSearchByTitleAsync(string Title);

    }
}