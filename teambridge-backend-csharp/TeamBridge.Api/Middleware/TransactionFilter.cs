using Microsoft.AspNetCore.Mvc.Filters;
using TeamBridge.Api.Data;

namespace TeamBridge.Api.Middleware;

public class TransactionFilter(AppDbContext db) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (HttpMethods.IsGet(context.HttpContext.Request.Method))
        {
            await next();
            return;
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var result = await next();

        if (result.Exception is null || result.ExceptionHandled)
        {
            await transaction.CommitAsync();
        }
    }
}
