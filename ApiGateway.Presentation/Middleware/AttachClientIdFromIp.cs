namespace ApiGateway.Presentation.Middleware
{
    public class AttachClientIdFromIp(RequestDelegate next) 
    {
        public async Task InvokeAsync(HttpContext context) {
            if (!context.Request.Headers.ContainsKey("ClientId"))
            {
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                context.Request.Headers["ClientId"] = ip;
            }
            await next(context);
        }
    }
}
