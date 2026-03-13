using Application.Common.Interfaces;
using Application.Exceptions;
using Domain.Todos;
using MediatR;

namespace Application.Todos.Command.UpdateTodo;

public sealed class UpdateTodoCommandHandler(IAppDbContext context) : IRequestHandler<UpdateTodoCommand>
{
    public async Task Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await context.Todos.FindAsync(request.Id, cancellationToken) 
            ?? throw new NotFoundException(nameof(Todo),request.Id);

        todo.Title = request.Title;
        todo.Completed = request.Completed;

        await context.SaveChangesAsync(cancellationToken);
    }
}
