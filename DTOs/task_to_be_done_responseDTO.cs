
namespace A3melEhh.DTOs
{
    public class task_to_be_done_responseDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? whatToDO { get; set; }
        public DateTime? StartDate{get;set;}
        public DateTime? DeadLine{get;set;}
        public bool IsCompleted { get; set; }
        public string? EventName { get; set; }
    }
}