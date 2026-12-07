using System.ComponentModel.DataAnnotations;

namespace _24s1_qsd_server.Exceptions.Entity;

public class EntityValidationException : ZivraException
{
    public EntityValidationException(string message) : base(message)
    {
    }

    public EntityValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}