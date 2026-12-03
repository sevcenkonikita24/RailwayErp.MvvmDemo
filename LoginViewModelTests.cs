using FluentAssertions;
using Moq;
using RailwayErp.Core.Models;
using RailwayErp.Core.Services;
using RailwayErp.Core.ViewModels;
using Xunit;

namespace RailwayErp.Core.Tests;

public class LoginViewModelTests
{
    private readonly Mock<ISessionService> _session = new();
    private readonly Mock<ISecureStoreService> _secureStore = new();
    private readonly Mock<ISettingsService> _settings = new();
    private readonly Mock<INavigationService> _navigation = new();
    private readonly Mock<IDialogService> _dialog = new();

    private LoginViewModel CreateSut() =>
        new(_session.Object, _secureStore.Object, _settings.Object, _navigation.Object, _dialog.Object);

    [Fact]
    public async Task Login_WithValidAdminCredentials_SavesTokenAndNavigatesToRoutes()
    {
        // Arrange
        var vm = CreateSut();
        vm.Login = "admin";
        vm.Password = "admin123";

        // Act
        await vm.LoginCommand.ExecuteAsync(null);

        // Assert
        _secureStore.Verify(s => s.SetAsync("auth_token", It.IsAny<string>()), Times.Once);
        _session.Verify(s => s.StartSession("admin", UserRole.Administrator), Times.Once);
        _navigation.Verify(n => n.GoToAsync("//RoutesPage", null), Times.Once);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ShowsAlertAndDoesNotNavigate()
    {
        // Arrange
        var vm = CreateSut();
        vm.Login = "admin";
        vm.Password = "wrong_password";

        // Act
        await vm.LoginCommand.ExecuteAsync(null);

        // Assert
        _dialog.Verify(d => d.AlertAsync("Помилка входу", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _navigation.Verify(n => n.GoToAsync(It.IsAny<string>(), null), Times.Never);
    }
}
