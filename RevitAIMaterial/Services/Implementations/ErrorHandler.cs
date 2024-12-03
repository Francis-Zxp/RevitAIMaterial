using Microsoft.Extensions.Logging;
using RevitAIMaterial.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace RevitAIMaterial.Services.Implementations;

public class ErrorHandler : IErrorHandler
{
    private readonly ILogger<ErrorHandler> _logger;

    public ErrorHandler(ILogger<ErrorHandler> logger)
    {
        _logger = logger;
    }

    public void HandleError(Exception ex)
    {
        _logger.LogError(ex, "An error occurred");
    }

    public void HandleError(string message, Exception ex = null)
    {
        if (ex != null)
        {
            _logger.LogError(ex, message);
        }
        else
        {
            _logger.LogError(message);
        }
    }

    public async Task<T> HandleAsync<T>(Func<Task<T>> action, string? errorMessage = null)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            HandleError(errorMessage ?? ex.Message, ex);
            throw;
        }
    }

    public async Task HandleAsync(Func<Task> action, string? errorMessage = null)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            HandleError(errorMessage ?? ex.Message, ex);
            throw;
        }
    }
}
