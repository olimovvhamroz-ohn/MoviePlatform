namespace UserService.Api.Exceptions;

public class ResourceIsAlreadyExistException(string massage) : System.Exception(massage);