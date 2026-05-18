using System.ComponentModel.DataAnnotations;

namespace WorkProject.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Title is necessary")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is necessary")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is necessary")]
        public string Author { get; set; } = string.Empty;
        public DateTime PublishedDateTime { get; set; } = DateTime.Now;
    }
}
