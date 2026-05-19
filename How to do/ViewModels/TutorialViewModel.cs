using System.ComponentModel.DataAnnotations;

namespace HowToDoWeb.ViewModels
{
    public class TutorialViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a tutorial title.")]
        [StringLength(100, MinimumLength = 5)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content cannot be empty.")]
        public string Content { get; set; }

        [Required]
        public string Author { get; set; }
    }
}