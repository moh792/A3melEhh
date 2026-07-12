

using System.ComponentModel.DataAnnotations;

namespace A3melEhh.DTOs
{
    public class create_task_to_be_doneDTo //also use it to update tasks
    {
        [Required]
        public string? Title { get; set; }
        [StringLength(150)]
        public string? whatToDO { get; set; }
        public DateTime? StartDate{get;set;}
        [Required]
        public DateTime? DeadLine{get;set;}
        public bool IsCompleted { get; set; }
        public int? EventID{ get; set; }
    }
}