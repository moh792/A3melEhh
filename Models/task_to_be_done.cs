namespace A3melEhh.Models
{
    public class task_to_be_done
{
    public  int ID{ get; set; }
    public string? Title{ get; set; }
    public string? WhatToDo{get;set;}
    public DateTime? StartDate{get;set;}
    public DateTime? DeadLine{get;set;}
    public bool IsCompleted{ get; set; }
    public bool IsImportant{ get; set; }
    public int? EventID{ get; set; }
    public Events? Event{ get; set; }
}
}