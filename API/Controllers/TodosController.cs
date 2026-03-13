using API.Request;
using Application.Todos.Command.CreateTodo;
using Application.Todos.Command.DeleteTodo;
using Application.Todos.Command.UpdateTodo;
using Application.Todos.Queries.GetTodoById;
using Application.Todos.Queries.GetTodos;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var todos = await mediator.Send(new GetTodosQuery());
            return Ok(todos);
        }

        [HttpGet("{todoId:guid}",Name ="GetTodoById")]
        public async Task<IActionResult> GetById(Guid todoId)
        {
            var todo = await mediator.Send(new GetTodoByIdQuery(todoId));
            return todo is null ? NotFound() : Ok(todo);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateTodoRequest request)
        {
            var command = new CreateTodoCommand(request.Title);
            var todoId = await mediator.Send(command);

            return CreatedAtRoute("GetTodoById", new { todoId }, null);
        }

        [HttpPut("{todoId:guid}")]
        public async Task<IActionResult> PUt(Guid todoId, UpdateTodoRequest request)
        {
            var command = new UpdateTodoCommand(todoId, request.Title, request.Completed);

            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{todoId:guid}")]
        public async Task<IActionResult> Delete(Guid todoId)
        {
            var command = new DeleteTodoComand(todoId);

            await mediator.Send(command);

            return NoContent();
        }
    }
}
