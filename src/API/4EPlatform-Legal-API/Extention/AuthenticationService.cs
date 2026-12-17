namespace _4EPlatform_studies_API.Extention
{
    public static class AuthenticationService
    {
        public static void AuthenticationRepo(this IServiceCollection services, WebApplicationBuilder config)
        {
            services.AddAuthentication("Bearer")
      .AddJwtBearer("Bearer", options =>
      {
          // the name of your api resources   
          options.Audience = "UserManagementServer";
          /// identity server url                    
          options.Authority = config.Configuration.GetValue<string>("IdentityUrl");
          options.RequireHttpsMetadata = false;
      });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("ResourceOwnerPolicy", policy =>
                {
                    policy.AddAuthenticationSchemes("Bearer");
                    policy.RequireClaim("scope", "4EMicroServices"); // Require scope associated with Resource Owner Password token
                });

                options.AddPolicy("ClientCredentialsPolicy", policy =>
                {
                    policy.AddAuthenticationSchemes("Bearer");
                    policy.RequireClaim("scope", "CPAggregatorAPI"); // Require scope associated with Client Credentials token
                });
            });
        }
    }
}
