using Microsoft.Maui.Devices.Sensors;

namespace RailwayErp.MvvmDemo.Models;

public class InspectionPinItem
{
    public int InspectionId { get; set; }
    public string WagonNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Location Location { get; set; } = new();
}
