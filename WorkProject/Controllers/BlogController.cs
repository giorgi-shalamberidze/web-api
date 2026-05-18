using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkProject.Interfaces;
using WorkProject.Models;

namespace WorkProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogservice;

        public BlogController(IBlogService outsideService)
        {
            _blogservice = outsideService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var posts = await _blogservice.GetAllAsync();
            return Ok(posts);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Create(BlogPost post)
        {
            await _blogservice.AddAsync(post);
            return Ok("post was added");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Search(int id)
        {
            var result = await _blogservice.GetByIdAsync(id);

            if (result == null)
                return NotFound($"პოსტი ID-ით {id} არ არსებობს.");
            return Ok(result);
        }

        [HttpGet("title")]
        public async Task<IActionResult> SearchByName(string title)
        {
            var result = await _blogservice.SearchAsync(title);
            if (result == null)
                return NotFound($"post with name {title} doesnt exist");
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Update(int id, BlogPost updatedPost)
        {
            if (id != updatedPost.Id)
                return BadRequest("Id doesnt match");

            var existingPost = await _blogservice.GetByIdAsync(id);
            if (existingPost == null)
                return BadRequest("Incorrect ID");

            await _blogservice.UpdateAsync(updatedPost);
            return Ok("sucessfully updated");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Delete(int id)
        {
            var existingPost = await _blogservice.GetByIdAsync(id);
            if (existingPost == null)
                return BadRequest("post doesnt exist");
            await _blogservice.DeleteAsync(id);
            return Ok("sucessfully deleted");
        }
    }
}
