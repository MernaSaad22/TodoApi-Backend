namespace TodoApi.DTOs.Request
{
    public class TodoItemRequest
    {
        public string? Title { get; set; }
        public bool IsCompleted { get; set; }
    }
}
