using GCTL.Core.Configurations;
using GCTL.Core.Data;
using GCTL.Core.Interfaces.Services;
using GCTL.Core.ViewModels.Email;
using GCTL.Data.Context;
using GCTL.Data.DapperContext;
using GCTL.Data.Models;
using GCTL.Data.Repositories;
using GCTL.Service.Common;
using GCTL.Service.Companies;
using GCTL.Service.DeleteHistories;
using GCTL.Service.EmailService;
using GCTL.Service.HolidayLIst;
using GCTL.Service.Services;
using GCTL.Service.HrmEmployees2;
using GCTL.Service.ManageNoticeEntries;
using GCTL.Service.PageBuilder;
using GCTL.Service.Menu;
using GCTL.Service.MenuBreadcrumbs;
using GCTL.Service.MenuTab;
using GCTL.Service.Permissions;
using GCTL.Service.UserLogs;
using GCTL.Service.Users;
using GCTL.UI.Core.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GCTL.UI.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static void ConfigureContexts(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? configuration.GetConnectionString("connection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<GCTL_ERP_DBContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddDbContext<GctlHrmContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<DapperContext>();
    }

    public static void RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IAuditContextProvider, HttpAuditContextProvider>();

        services.AddScoped<ICommonService, CommonService>();
        services.AddScoped<IEncoderService, EncoderService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IDeleteHistoryService, DeleteHistoryService>();
        services.AddScoped<IHrmEmployee2Service, HrmEmployee2Service>();
        services.AddScoped<IHrmEmployeeBulkImportService, HrmEmployeeBulkImportService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAccessCodeService, AccessCodeService>();
        services.AddScoped<IMenuTabService, MenuTabService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IMenuBreadcrumbService, MenuBreadcrumbService>();
        services.AddScoped<IUserLogPageService, UserLogPageService>();
        services.AddScoped<IManageNoticeService, ManageNoticeService>();
        services.AddScoped<IPageBuilderService, PageBuilderService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IholidayListService, HolidayListService>();
        services.AddScoped<IEmailService, EmailService>();

        // Auto-register module and PageBuilder-generated services (e.g., IBrandService -> BrandService)
        var serviceAssembly = typeof(PageBuilderService).Assembly;
        foreach (var implType in serviceAssembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service", StringComparison.Ordinal)))
        {
            var iface = implType.GetInterface("I" + implType.Name);
            if (iface != null && !services.Any(d => d.ServiceType == iface))
            {
                services.AddScoped(iface, implType);
            }
        }
    }

    public static void ReadConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ApplicationSettings>(configuration.GetSection("ApplicationSettings"));
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<ApplicationSettings>>().Value);
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
    }

    public static WebApplication UseAppVirtualPath(this WebApplication app, IConfiguration configuration)
    {
        var configuredVirtualPath = configuration["ApplicationSettings:VirtualPath"]
            ?? configuration["VirtualPath"]
            ?? configuration["PathBase"];

        if (!string.IsNullOrWhiteSpace(configuredVirtualPath))
            app.UsePathBase("/" + configuredVirtualPath.Trim().Trim('/'));

        app.Use((context, next) =>
        {
            var path = context.Request.Path;

            if (!string.IsNullOrWhiteSpace(configuredVirtualPath))
            {
                var normalizedSegment = "/" + configuredVirtualPath.Trim().Trim('/');
                if (path.StartsWithSegments(normalizedSegment, StringComparison.OrdinalIgnoreCase, out var remainingPath))
                {
                    context.Request.PathBase = normalizedSegment;
                    context.Request.Path = remainingPath;
                    return next();
                }
            }

            var forwardedPrefix = context.Request.Headers["X-Forwarded-Prefix"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwardedPrefix))
            {
                forwardedPrefix = "/" + forwardedPrefix.Trim().Trim('/');
                context.Request.PathBase = forwardedPrefix;
                if (context.Request.Path.StartsWithSegments(forwardedPrefix, StringComparison.OrdinalIgnoreCase, out var remaining))
                    context.Request.Path = remaining;

                return next();
            }

            return next();
        });

        return app;
    }
}
