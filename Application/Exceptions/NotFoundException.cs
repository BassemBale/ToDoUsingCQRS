namespace Application.Exceptions;

public class NotFoundException(string entity, Guid id) : Exception($"the {entity} with the id '{id}' not found");
