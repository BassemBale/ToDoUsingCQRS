using Application.Common.Interfaces;
using Application.Exceptions;
using Domain.Todos;
using MediatR;

namespace Application.Todos.Command.DeleteTodo;

public sealed class DeleteTodoComandHandler(IAppDbContext context) : IRequestHandler<DeleteTodoComand>
{
    public async Task Handle(DeleteTodoComand request, CancellationToken cancellationToken)
    {
        var todo = await context.Todos.FindAsync([request.Id], cancellationToken)
            ?? throw new NotFoundException(nameof(Todo),request.Id);

         context.Todos.Remove(todo);
        await context.SaveChangesAsync(cancellationToken);
    }
}
