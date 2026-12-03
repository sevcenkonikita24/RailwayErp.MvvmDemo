using SQLite;

namespace RailwayErp.Core.Models;

[Table("TrainRoutes")]
public class TrainRoute
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public bool IsSynced { get; set; }
}
