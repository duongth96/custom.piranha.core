using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Piranha;
using Piranha.AspNetCore;
using EzCms;

namespace EzCms;

public static class EzCmsExtensions
{
    /// <summary>
    /// Adds the EzCms module.
    /// </summary>
    /// <param name="serviceBuilder"></param>
    /// <returns></returns>
    public static PiranhaServiceBuilder UseEzCms(this PiranhaServiceBuilder serviceBuilder)
    {
        serviceBuilder.Services.AddEzCms();

        return serviceBuilder;
    }

    /// <summary>
    /// Uses the EzCms module.
    /// </summary>
    /// <param name="applicationBuilder">The current application builder</param>
    /// <returns>The builder</returns>
    public static PiranhaApplicationBuilder UseEzCms(this PiranhaApplicationBuilder applicationBuilder)
    {
        applicationBuilder.Builder.UseEzCms();
        return applicationBuilder;
    }

    /// <summary>
    /// Adds the EzCms module.
    /// </summary>
    /// <param name="services">The current service collection</param>
    /// <returns>The services</returns>
    public static IServiceCollection AddEzCms(this IServiceCollection services)
    {
        // Add the EzCms module
        Piranha.App.Modules.Register<Module>();

        // Setup authorization policies
        services.AddAuthorization(o =>
        {
            // EzCms policies
            o.AddPolicy(Permissions.EzCms, policy =>
            {
                policy.RequireClaim(Permissions.EzCms, Permissions.EzCms);
            });

            // EzCms add policy
            o.AddPolicy(Permissions.EzCmsAdd, policy =>
            {
                policy.RequireClaim(Permissions.EzCms, Permissions.EzCms);
                policy.RequireClaim(Permissions.EzCmsAdd, Permissions.EzCmsAdd);
            });

            // EzCms edit policy
            o.AddPolicy(Permissions.EzCmsEdit, policy =>
            {
                policy.RequireClaim(Permissions.EzCms, Permissions.EzCms);
                policy.RequireClaim(Permissions.EzCmsEdit, Permissions.EzCmsEdit);
            });

            // EzCms delete policy
            o.AddPolicy(Permissions.EzCmsDelete, policy =>
            {
                policy.RequireClaim(Permissions.EzCms, Permissions.EzCms);
                policy.RequireClaim(Permissions.EzCmsDelete, Permissions.EzCmsDelete);
            });
        });

        // Return the service collection
        return services;
    }

    /// <summary>
    /// Uses the EzCms.
    /// </summary>
    /// <param name="builder">The application builder</param>
    /// <returns>The builder</returns>
    public static IApplicationBuilder UseEzCms(this IApplicationBuilder builder)
    {

        

        return builder.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new EmbeddedFileProvider(typeof(EzCmsExtensions).Assembly,
                "EzCms.assets.dist"),
            RequestPath = "/manager/ezcms"
        });
    }

    /// <summary>
    /// Static accessor to EzCms module if it is registered in the Piranha application.
    /// </summary>
    /// <param name="modules">The available modules</param>
    /// <returns>The EzCms module</returns>
    public static Module EzCms(this Piranha.Runtime.AppModuleList modules)
    {
        return modules.Get<Module>();
    }
}
