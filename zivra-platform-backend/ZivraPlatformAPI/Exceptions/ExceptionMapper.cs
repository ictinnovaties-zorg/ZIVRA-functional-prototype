using _24s1_qsd_server.Exceptions.BvhFile;
using _24s1_qsd_server.Exceptions.Entity;
using _24s1_qsd_server.Exceptions.User;

public static class ExceptionMapper
{
    public delegate (int statusCode, string exceptionMessage) ExceptionMapperFn(Exception exception);

    private static readonly Dictionary<Type, ExceptionMapperFn> _exceptionMappings = new()
    {
        // To extend this list, simply copy an entry and add within the typeof() your exception class type.
        // Then, assign an appropriate status code for the web server to return to the API caller.
        {
            typeof(BvhFileNotFoundException),
            ex => (StatusCodes.Status404NotFound, ex.Message)
        },
        {
            typeof(BvhFileBadHeaderException),
            ex => (StatusCodes.Status400BadRequest, ex.Message)
        },
        {
            typeof(UserAlreadyExistsException),
            ex => (StatusCodes.Status400BadRequest, ex.Message)
        },
        {
            typeof(UserNotExistingException),
            ex => (StatusCodes.Status400BadRequest, ex.Message)
        },
        {
            typeof(UserNotValidException),
            ex => (StatusCodes.Status400BadRequest, ex.Message)
        },
        {
            typeof(EntityNotFoundException),
            ex => (StatusCodes.Status404NotFound, ex.Message)
        },
        {
            typeof(EntityValidationException),
            ex => (StatusCodes.Status400BadRequest, ex.Message)
        },
    };

    public static (int statusCode, string message) MapException(Exception exception)
    {
        Type exceptionType = exception.GetType();
        if (_exceptionMappings.TryGetValue(exceptionType, out ExceptionMapperFn? handler))
        {
            return handler(exception);
        }

        return (StatusCodes.Status500InternalServerError, "Er is een onverwachte fout opgetreden.");
    }
}