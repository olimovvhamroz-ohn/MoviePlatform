namespace UserService.Api.Exceptions;

public class ResourceNotFoundException(string message) : System.Exception(message);