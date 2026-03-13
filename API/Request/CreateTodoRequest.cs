namespace API.Request;

public record struct CreateTodoRequest()
{
    public string Title { get; init; } = string.Empty;
}

