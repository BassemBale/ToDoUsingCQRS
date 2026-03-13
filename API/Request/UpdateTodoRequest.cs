namespace API.Request;

public record struct UpdateTodoRequest()
{
    public string Title { get; init; } = string.Empty;
    public bool Completed { get; init; } = false;
}
