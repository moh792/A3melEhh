namespace A3melEhh.DTOs
{
    public class Event_responseDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? TimeOfEvent { get; set; }
        public bool IsImportant { get; set; }
        public bool IsAttended{ get; set; }
        public List<task_to_be_done_responseDTO>? Tasks { get; set; } = new();
    }
}