using BTB.Core.Enums;
using BTB.Core.Navigation;

using Microsoft.Extensions.DependencyInjection;

namespace BTB.Features.Dashboard;

public static class DashboardFeatureExtensions
{
    public const string Route = "dashboard";

    /// <summary>
    /// Registers the dashboard view model and view and adds the dashboard to navigation for administrators.
    /// </summary>
    public static IServiceCollection AddDashboardFeature(this IServiceCollection services, NavigationRegistry navigation)
    {

        // ViewModel
        services.AddTransient<DashboardViewModel>();

        // View
        services.AddSingleton<DashboardView>();

        navigation.Register<DashboardViewModel>(
            title: "Features.Dashboard.MenuLabel",

                route: Route,
                iconResourceKey: "DashboardIcon",
                order: 1,
                isMenuItem: true,
                isFooterItem: false,
                roles: new List<UserRole> { UserRole.Admin });

        return services;
    }
}