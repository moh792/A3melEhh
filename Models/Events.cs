namespace A3melEhh.Models
{
    public class Events
    {
        public int ID{ get; set; }
        public string? Title{ get; set; }
        public string? Description{ get; set; }
        public DateTime? TimeOfEvent{ get; set; }
        public bool IsImportant{ get; set; }
        public bool IsAttended{ get; set; }
        public List<task_to_be_done> ? Tasks{ get; set; }=new List<task_to_be_done>();
    }
}