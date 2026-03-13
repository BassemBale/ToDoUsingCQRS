using MediatR;

namespace Application.Todos.Command.UpdateTodo;

public sealed record UpdateTodoCommand(Guid Id,string Title, bool Completed) : IRequest;

