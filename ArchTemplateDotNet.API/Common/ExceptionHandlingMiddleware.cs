using ArchTemplateDotNet.Domain.Common;
using System.Net;
using System.Text.Json;
using ValidationException = ArchTemplateDotNet.Application.Common.Exceptions.ValidationException;

namespace ArchTemplateDotNet.API.Common;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (ValidationException ex)
        {
            logger.LogWarning("Erro de validação: {@Errors}", ex.Errors);
            await WriteResponseAsync(httpContext, HttpStatusCode.BadRequest, new
            {
                title = "Erro de validação",
                status = 400,
                errors = ex.Errors
            });
        }
        catch (DomainException ex)
        {
            logger.LogWarning("Regra de domínio violada: {Message}", ex.Message);
            await WriteResponseAsync(httpContext, HttpStatusCode.UnprocessableEntity, new
            {
                title = "Regra de negócio",
                status = 422,
                detail = ex.Message
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro inesperado");
            await WriteResponseAsync(httpContext, HttpStatusCode.InternalServerError, new
            {
                title = "Erro interno do servidor",
                status = 500,
                detail = "Ocorreu um erro inesperado. Tente novamente mais tarde."
            });
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, object body)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
