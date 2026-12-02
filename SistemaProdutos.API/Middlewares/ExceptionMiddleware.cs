using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SistemaProdutos.API.DTOs;

namespace SistemaProdutos.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado durante a requisição.");
                await TratarExcecaoAsync(context, ex);
            }
        }

        private static Task TratarExcecaoAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, mensagem) = ex switch
            {
                InvalidOperationException => (HttpStatusCode.BadRequest, ex.Message),
                KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
                DbUpdateException => (HttpStatusCode.Conflict, "Conflito ao salvar dados no banco (verifique registros duplicados ou restrições)."),
                _ => (HttpStatusCode.InternalServerError, "Ocorreu um erro interno inesperado no servidor.")
            };

            context.Response.StatusCode = (int)statusCode;

            var resposta = new ErroResponseDTO
            {
                Status = (int)statusCode,
                Mensagem = mensagem
            };

            var json = JsonSerializer.Serialize(resposta, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            return context.Response.WriteAsync(json);
        }
    }
}