namespace minimal.Domain.Exceptions;

public class ServiceException (string message, List<string>? values = null) : Exception(message)
{
    public List<string>? Values { get; set; } = values ?? [];
}
