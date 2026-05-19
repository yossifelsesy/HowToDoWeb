using System.ComponentModel.DataAnnotations;

namespace HowToDoWeb.Models
{
    public class Tutorial
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Author { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}