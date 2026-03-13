using MediatR;

namespace Application.Todos.Command.CreateTodo;

public sealed record CreateTodoCommand(string Title) : IRequest<Guid>;

