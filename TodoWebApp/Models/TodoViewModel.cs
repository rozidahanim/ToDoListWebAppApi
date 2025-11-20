using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TodoWebApp.Models
{
    public class TodoViewModel
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Task Name")]
        public string? TaskName { get; set; }
        public string? IsCompleted { get; set; }
    }
}
