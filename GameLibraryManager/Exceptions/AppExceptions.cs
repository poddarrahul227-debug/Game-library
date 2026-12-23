namespace GameLibraryManager.Exceptions;

/// <summary>Base class for all expected, user-facing application errors.</summary>
public class AppException : Exception
{
    public AppException(string message) : base(message) { }
    public AppException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>Thrown when user input or data fails validation.</summary>
public class ValidationException : AppException
{
    public ValidationException(string message) : base(message) { }
}

/// <summary>Thrown when an ID, username or other unique value already exists.</summary>
public class DuplicateEntityException : AppException
{
    public DuplicateEntityException(string message) : base(message) { }
}

/// <summary>Thrown when a requested player, game or statistics record does not exist.</summary>
public class EntityNotFoundException : AppException
{
    public EntityNotFoundException(string message) : base(message) { }
}

/// <summary>Thrown when data cannot be read from or written to disk.</summary>
public class DataPersistenceException : AppException
{
    public DataPersistenceException(string message, Exception innerException) : base(message, innerException) { }
}
