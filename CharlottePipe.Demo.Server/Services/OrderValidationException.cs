namespace CharlottePipe.Demo.Server.Services;

public sealed class OrderValidationException(string message) : Exception(message);