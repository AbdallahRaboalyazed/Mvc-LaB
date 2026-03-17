using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Mvc.Repo;

namespace Mvc;
public static class DependencyInjection
{
    public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();

        services.AddControllersWithViews();

        services.AddDataBase(configuration);

        services.AddScoped<IEntityRepo<Department>, DepartmentRepo>();

        services.AddScoped<IEntityRepo<Student>, StudentRepo>();

        services.AddScoped<IEntityRepo<Course>, CourseRepo>();

        services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<AddDbContext>();



        return services;

    }

    public static IServiceCollection AddDataBase(this IServiceCollection services, IConfiguration configuration)
    {

        var connectionstring = configuration.GetConnectionString("DefaultConnection") ??
      throw new InvalidOperationException("Connection String 'constr' not found.");

        services.AddDbContext<AddDbContext>(options =>
            options.UseSqlServer(connectionstring));

        return services;
    }

    //public static IServiceCollection AddAuthConfig(this IServiceCollection services, IConfiguration configuration)
    //{

    //    services.AddIdentity<IdentityUser, IdentityRole>()
    //        .AddEntityFrameworkStores<AddDbContext>()
    //        .AddDefaultTokenProviders();



    //    //services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
    //    //services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();


    //    services.Configure<IdentityOptions>(options =>
    //    {
    //        options.SignIn.RequireConfirmedEmail = false;
    //        options.Password.RequireUppercase = false;
    //        options.Password.RequiredLength = 8;
    //        options.User.RequireUniqueEmail = true;
    //    });

    //    return services;
    //}





}
