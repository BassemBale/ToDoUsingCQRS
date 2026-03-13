using FluentValidation;

namespace Application.Todos.Command.DeleteTodo;

public class DeleteTodoComandValidator : AbstractValidator<DeleteTodoComand>
{
    public DeleteTodoComandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage($"Id Cannot be empty");
    }
}
