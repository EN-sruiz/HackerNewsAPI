using HackerNewsAPI.Models;

namespace HackerNewsAPI.Repositories.Interfaces
{
    public interface IStoryRepository
    {
        Task<List<Story>> GetNewStoriesAsync();
    }
}