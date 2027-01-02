using Microsoft.Data.SqlClient;
using ModelContextProtocol;

namespace SchoolMS.MCP.Tools;

internal static class McpToolGuard
{
    public static async Task<T> RunAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (McpException)
        {
            throw;
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new McpException(ex.Message);
        }
        catch (ArgumentException ex)
        {
            throw new McpException(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            throw new McpException(ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new McpException("A campus with this code already exists for the institute.");
        }
    }
}
