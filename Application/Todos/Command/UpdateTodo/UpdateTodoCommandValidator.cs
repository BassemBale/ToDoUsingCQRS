using FluentValidation;

namespace Application.Todos.Command.UpdateTodo;

public class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
{
    public UpdateTodoCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id Cannot be empty");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title should not be empty");

    }
}

