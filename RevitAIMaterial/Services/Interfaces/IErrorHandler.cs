using System;
using System.Threading.Tasks;

namespace RevitAIMaterial.Services.Interfaces;

public interface IErrorHandler
{
    void HandleError(Exception ex, string customMessage = null);
    void HandleError(string message, Exception ex = null);
    Task<T> HandleAsync<T>(Func<Task<T>> action, string errorMessage = null);
    Task HandleAsync(Func<Task> action, string errorMessage = null);
}
