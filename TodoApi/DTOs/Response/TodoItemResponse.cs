namespace TodoApi.DTOs.Response
{
    public class TodoItemResponse
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public bool IsCompleted { get; set; }
    }
}
