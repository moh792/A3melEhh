using System.ComponentModel.DataAnnotations;

namespace A3melEhh.DTOs
{
    public class create_EventDTo // aslo use to update
    {
        [Required]
        public string? Title { get; set; }
        [StringLength(200)]
        public string? Description { get; set; }
        [Required]
        public DateTime? TimeOfEvent { get; set; }
        public bool IsImportant {get ; set;}
        public bool IsAttended {get ; set;}
    }
}