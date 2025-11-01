using HackerNewsAPI.Models;
using HackerNewsAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HackerNewsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoryController : ControllerBase
    {
        private readonly IStoryService _storyService;

        public StoryController(IStoryService storyService)
        {
            _storyService = storyService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _storyService.GetNewStoriesAsync());
        }

        [HttpGet("{title}")]
        public async Task<IActionResult> Get(string title)
        {
            return Ok(await _storyService.GetSearchByTitleAsync(title));
        }

    }
}