using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.DTOs;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Login page ViewModel
/// </summary>
public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _rememberMe;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(Username))
        {
            ShowError("Please enter username");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowError("Please enter password");
            return;
        }

        IsLoading = true;

        try
        {
            var result = await _authService.LoginAsync(new LoginRequest
            {
                Username = Username.Trim(),
                Password = Password
            });

            if (result.Success)
            {
                // Open main window
                var mainWindow = new Views.MainWindow();
                mainWindow.Show();

                // Close login window
                Application.Current.Windows
                    .OfType<Views.LoginView>()
                    .FirstOrDefault()?.Close();
            }
            else
            {
                ShowError(result.Message);
                Password = string.Empty;
            }
        }
        catch (Exception ex)
        {
            ShowError("Connection error: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void Exit()
    {
        Application.Current.Shutdown();
    }
}
