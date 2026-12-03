using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using RailwayErp.Core.Models;
using RailwayErp.Core.Repositories;
using RailwayErp.Core.Services;
using RailwayErp.Core.ViewModels;
using Xunit;

namespace RailwayErp.Core.Tests;

public class TrainRouteListViewModelTests
{
    private readonly Mock<ITrainRouteRepository> _repo = new();
    private readonly Mock<ISessionService> _session = new();
    private readonly Mock<IDialogService> _dialog = new();
    private readonly Mock<INavigationService> _navigation = new();
    private readonly Mock<ILogger<TrainRouteListViewModel>> _logger = new();

    private TrainRouteListViewModel CreateSut() =>
        new(_repo.Object, _session.Object, _dialog.Object, _navigation.Object, _logger.Object);

    [Fact]
    public async Task Load_FillsRoutesFromRepository()
    {
        // Arrange
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TrainRoute>
        {
            new() { Id = 1, Name = "Київ — Львів", Origin = "Київ", Destination = "Львів" },
            new() { Id = 2, Name = "Київ — Одеса", Origin = "Київ", Destination = "Одеса" }
        });
        var vm = CreateSut();

        // Act
        await vm.LoadCommand.ExecuteAsync(null);

        // Assert
        vm.Routes.Should().HaveCount(2);
        vm.Routes[0].Name.Should().Be("Київ — Львів");
    }

    [Fact]
    public async Task Load_WhenRepositoryThrows_LogsErrorAndShowsAlert()
    {
        // Arrange
        _repo.Setup(r => r.GetAllAsync()).ThrowsAsync(new InvalidOperationException("DB corrupted"));
        var vm = CreateSut();

        // Act
        await vm.LoadCommand.ExecuteAsync(null);

        // Assert
        _dialog.Verify(d => d.AlertAsync("Помилка", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _logger.Verify(
            l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task OpenDetails_NavigatesWithRouteIdParameter()
    {
        // Arrange
        var vm = CreateSut();
        var route = new TrainRoute { Id = 42, Name = "Київ — Дніпро" };

        // Act
        await vm.OpenDetailsCommand.ExecuteAsync(route);

        // Assert
        _navigation.Verify(
            n => n.GoToAsync("route/edit", It.Is<IDictionary<string, object>>(d => (int)d["id"] == 42)),
            Times.Once);
    }

    [Fact]
    public async Task Delete_AsDispatcher_IsDeniedAndRepositoryNotCalled()
    {
        // Arrange
        _session.Setup(s => s.IsInRole(UserRole.Administrator)).Returns(false);
        var vm = CreateSut();
        var route = new TrainRoute { Id = 1, Name = "Київ — Львів" };

        // Act
        await vm.DeleteRouteCommand.ExecuteAsync(route);

        // Assert
        _repo.Verify(r => r.DeleteAsync(It.IsAny<TrainRoute>()), Times.Never);
        _dialog.Verify(d => d.AlertAsync("Доступ заборонено", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Delete_AsAdministrator_DeletesFromRepositoryAndCollection()
    {
        // Arrange
        _session.Setup(s => s.IsInRole(UserRole.Administrator)).Returns(true);
        var vm = CreateSut();
        var route = new TrainRoute { Id = 7, Name = "Київ — Ужгород" };
        vm.Routes.Add(route);

        // Act
        await vm.DeleteRouteCommand.ExecuteAsync(route);

        // Assert
        _repo.Verify(r => r.DeleteAsync(route), Times.Once);
        vm.Routes.Should().BeEmpty();
    }
}
