namespace TodoListApi.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string? TaskName { get; set; }
        public string? IsCompleted { get; set; }
    }
}
