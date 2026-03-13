using MediatR;

namespace Application.Todos.Command.DeleteTodo;

public sealed record DeleteTodoComand(Guid Id) : IRequest;

