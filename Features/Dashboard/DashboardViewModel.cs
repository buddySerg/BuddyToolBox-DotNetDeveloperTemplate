using System.ComponentModel;

using BTB.Core;
using BTB.Core.Base;
using BTB.Core.Enums;
using BTB.Core.Localization;
using BTB.Data.Entities;
using BTB.Data.Repositories;

using CommunityToolkit.Mvvm.ComponentModel;

namespace BTB.Features.Dashboard;

public partial class DashboardViewModel : LocalizedViewModelBase
{

    #region private Fields
    private readonly IUserRepository _userRepository;
    #endregion

    #region Public Properties
    [ObservableProperty]
    private ApplicationState _applicationState;

    [ObservableProperty]
    private int totalUsers;

    [ObservableProperty]
    private int activeUsersCount;

    [ObservableProperty]
    private int adminUsersCount;

    [ObservableProperty]
    private int regularUsersCount;

    [ObservableProperty]
    private int guestUsersCount;

    public bool ShowUsers => !ApplicationBuildInfo.AuthenticationEnabled
        || !ApplicationState.IsAuthenticationRequired
        || ApplicationState.IsLoggedIn;

    public bool ShowUsersRolle => ApplicationBuildInfo.AuthenticationEnabled
        && ApplicationState.IsAuthenticationRequired
        && ApplicationState.IsAdmin;

    public static string ApplicationVersion => ApplicationBuildInfo.Version;
    #endregion

    // Constructor
    public DashboardViewModel(ILocalizationService localization, IUserRepository userRepository, ApplicationState applicationState) : base(localization)
    {
        _userRepository = userRepository;
        ApplicationState = applicationState;

        ApplicationState.PropertyChanged += ApplicationState_PropertyChanged;

        _ = LoadAsync();
    }

    #region Events
    private void ApplicationState_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(ShowUsers));
        OnPropertyChanged(nameof(ShowUsersRolle));
    }
    #endregion

    #region Private Methods
    private async Task LoadAsync()
    {
        List<User>? users = (await _userRepository.GetAllAsync()).Value;

        TotalUsers = users?.Count ?? 0;
        ActiveUsersCount = users?.Count(x => x.IsActive) ?? 0;
        AdminUsersCount = users?.Count(x => x.Role == UserRole.Admin) ?? 0;
        RegularUsersCount = users?.Count(x => x.Role == UserRole.User) ?? 0;
        GuestUsersCount = users?.Count(x => x.Role == UserRole.Guest) ?? 0;
    }
    #endregion
}
