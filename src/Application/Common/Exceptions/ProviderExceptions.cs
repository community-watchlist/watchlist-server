namespace Application.Common.Exceptions;

public abstract class ProviderException(string provider, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public string Provider { get; } = provider;
}

public class ProviderNotSupportedException(string provider, string notSupportedProvider)
    : ProviderException(provider, $"Provider '{notSupportedProvider}' is not supported");

public class ProviderReturnedNoDataException(string provider) 
    : ProviderException(provider, $"No data was received from '{provider}'");
    
public class ProviderUnhandledException(string provider, Exception? innerException = null)
    : ProviderException(provider, $"Unhandled exception inside '{provider}' provider", innerException);