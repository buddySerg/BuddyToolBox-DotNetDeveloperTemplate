using System.ComponentModel;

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

    public bool ShowUsers => !ApplicationState.Build.AuthenticationEnabled
        || !ApplicationState.IsAuthenticationRequired
        || ApplicationState.IsLoggedIn;

    public bool ShowUsersRolle => ApplicationState.Build.AuthenticationEnabled
        && ApplicationState.IsAuthenticationRequired
        && ApplicationState.IsAdmin;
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

        TotalUsers = users.Count;
        ActiveUsersCount = users.Count(x => x.IsActive);
        AdminUsersCount = users.Count(x => x.Role == UserRole.Admin);
        RegularUsersCount = users.Count(x => x.Role == UserRole.User);
        GuestUsersCount = users.Count(x => x.Role == UserRole.Guest);
    }
    #endregion
}
