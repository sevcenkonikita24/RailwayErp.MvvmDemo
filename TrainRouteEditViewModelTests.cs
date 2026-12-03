using FluentAssertions;
using Moq;
using RailwayErp.Core.Models;
using RailwayErp.Core.Repositories;
using RailwayErp.Core.Services;
using RailwayErp.Core.ViewModels;
using Xunit;

namespace RailwayErp.Core.Tests;

public class TrainRouteEditViewModelTests
{
    private readonly Mock<ITrainRouteRepository> _repo = new();
    private readonly Mock<INavigationService> _navigation = new();
    private readonly Mock<IDeviceLocationService> _location = new();

    private TrainRouteEditViewModel CreateSut() =>
        new(_repo.Object, _navigation.Object, _location.Object);

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("Київ — Харків", true)]
    public void SaveCommand_CanExecute_DependsOnName(string name, bool expected)
    {
        // Arrange
        var vm = CreateSut();

        // Act
        vm.Name = name;

        // Assert
        vm.SaveCommand.CanExecute(null).Should().Be(expected);
    }

    [Fact]
    public async Task Save_CallsRepositorySaveAndNavigatesBack()
    {
        // Arrange
        var vm = CreateSut();
        vm.Name = "Київ — Харків";
        vm.Origin = "Київ";
        vm.Destination = "Харків";

        // Act
        await vm.SaveCommand.ExecuteAsync(null);

        // Assert
        _repo.Verify(
            r => r.SaveAsync(It.Is<TrainRoute>(x =>
                x.Name == "Київ — Харків" &&
                x.Origin == "Київ" &&
                x.Destination == "Харків")),
            Times.Once);
        _navigation.Verify(n => n.GoBackAsync(), Times.Once);
    }

    [Fact]
    public async Task AttachCurrentLocation_UpdatesStationCoordinates()
    {
        // Arrange
        _location.Setup(l => l.GetCurrentLocationAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GeoCoordinate(50.4501, 30.5234));
        var vm = CreateSut();

        // Act
        await vm.AttachCurrentLocationCommand.ExecuteAsync(null);

        // Assert
        vm.StationCoordinates.Should().Contain("50.4501");
    }
}
