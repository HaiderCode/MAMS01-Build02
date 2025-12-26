// ServiceExecutionHelper.cs
namespace Mams.Core.Results
{
    /// <summary>
    /// Provides a centralized helper for safely executing service operations.
    /// Wraps repository calls in try/catch and returns standardized ServiceResult.
    /// </summary>
    public static class ServiceExecutionHelper
    {
        /// <summary>
        /// Executes the given async action safely, returning a ServiceResult.
        /// </summary>
        /// <typeparam name="T">The type of the result data.</typeparam>
        /// <param name="action">The async function to execute.</param>
        /// <param name="friendlyErrorMessage">Optional friendly error message for failures.</param>
        /// <returns>ServiceResult with either Ok(data) or Fail(errors).</returns>
        public static async Task<ServiceResult<T>> SafeExecuteAsync<T>(
            Func<Task<T>> action,
            string? friendlyErrorMessage = null)
        {
            try
            {
                var result = await action();
                return ServiceResult<T>.Ok(result);
            }
            catch (Exception)
            {
                // TODO: log ex (stack trace, inner exception) to your logger or AuditLog
                return ServiceResult<T>.Fail(
                    friendlyErrorMessage ?? "An unexpected error occurred while processing your request.");
            }
        }
    }
}
