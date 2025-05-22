namespace AuthServiceJwt
{
    public static class AssemblyInitializer
    {
        public static void ConfigureCors(this IServiceCollection services, IConfiguration configuration, bool developpmentMode)
        {
            if (developpmentMode)
            {
                services.AddCors(options =>
                {
                    options.AddPolicy("AllowAngularDev", builder =>
                    {
                        builder
                        .WithOrigins("http://localhost:4200", "http://localhost:5217")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                    });
                });
            }
        }
    }
}
