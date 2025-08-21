namespace demoAPPAuthAPI.Extensions
{
    public static class JwtAuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtAuth(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<demoAPPAuthAPI.Middleware.JwtAuthMiddleware>();
        }
    }
}
