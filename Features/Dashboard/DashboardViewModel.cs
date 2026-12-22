using System.ComponentModel;
using System.Diagnostics;

using BTB.Core;
using BTB.Core.Base;
using BTB.Core.Enums;
using BTB.Core.Repositories;
using BTB.Core.Results;
using BTB.Data.Contracts.Api.Responses;
using BTB.Data.Entities;
using BTB.Data.Repositories;
using BTB.Services.Localization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BTB.Features.Dashboard;

public partial class DashboardViewModel : LocalizedViewModelBase
{

    #region private Fields
    private readonly IUserRepository _userRepository;
    private readonly IHttpRepository _httpRepository;
    #endregion

    #region Public Properties
    [ObservableProperty]
    private ApplicationState _applicationState;

    [ObservableProperty]
    private VersionCheckResponse? _versionCheckResponse;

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
    public DashboardViewModel(ILocalizationService localization, IUserRepository userRepository, IHttpRepository httpRepository, ApplicationState applicationState) : base(localization)
    {
        _userRepository = userRepository;
        _httpRepository = httpRepository;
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

    #region Commands
    [RelayCommand]
    private void OpenDownloadPage()
    {
        if (string.IsNullOrWhiteSpace(VersionCheckResponse?.DownloadUrl))
        {
            return;
        }

        Process.Start(
            new ProcessStartInfo
            {
                FileName = VersionCheckResponse?.DownloadUrl,
                UseShellExecute = true
            });
    }
    #endregion

    #region Private Methods
    private async Task LoadAsync()
    {
        // User statistics
        List<User>? users = (await _userRepository.GetAllAsync()).Value;

        TotalUsers = users?.Count ?? 0;
        ActiveUsersCount = users?.Count(x => x.IsActive) ?? 0;
        AdminUsersCount = users?.Count(x => x.Role == UserRole.Admin) ?? 0;
        RegularUsersCount = users?.Count(x => x.Role == UserRole.User) ?? 0;
        GuestUsersCount = users?.Count(x => x.Role == UserRole.Guest) ?? 0;

        // Version check
        ApiResult<VersionCheckResponse> response = await _httpRepository.GetAsync<VersionCheckResponse>($"check?version={ApplicationBuildInfo.Version}");
        if (response == null || !response.IsSuccess)
        {
            return;
        }
        VersionCheckResponse = response.Value;
    }
    #endregion
}