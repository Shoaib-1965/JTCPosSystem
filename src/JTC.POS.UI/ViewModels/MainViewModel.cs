using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.DTOs;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Main window ViewModel with navigation
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _currentViewName = "Dashboard";

    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private bool _isDrawerOpen = true;

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private string _userRole = string.Empty;

    [ObservableProperty]
    private DateTime _currentDateTime = DateTime.Now;

    public MainViewModel(IAuthService authService)
    {
        _authService = authService;

        var session = _authService.GetCurrentSession();
        if (session != null)
        {
            UserName = session.FullName;
            UserRole = session.RoleName;
        }

        // Start timer for clock update
        StartClockTimer();
    }

    private void StartClockTimer()
    {
        var timer = new System.Windows.Threading.DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (s, e) => CurrentDateTime = DateTime.Now;
        timer.Start();
    }

    [RelayCommand]
    private void ToggleDrawer()
    {
        IsDrawerOpen = !IsDrawerOpen;
    }

    [RelayCommand]
    private void NavigateTo(string viewName)
    {
        CurrentViewName = viewName;
        // View switching is handled in XAML via ContentControl and DataTriggers
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();

        // Open login window
        var loginWindow = new Views.LoginView();
        loginWindow.Show();

        // Close main window
        System.Windows.Application.Current.Windows
            .OfType<Views.MainWindow>()
            .FirstOrDefault()?.Close();
    }
}
