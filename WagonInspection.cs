using SQLite;

namespace RailwayErp.MvvmDemo.Models;

// 2. Сутність акта огляду вагона для локальної БД SQLite
[Table("WagonInspections")]
public class WagonInspection
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string WagonNumber { get; set; } = string.Empty;
    public DateTime InspectionDate { get; set; } = DateTime.Now;
    public string DefectDescription { get; set; } = string.Empty;

    // Зберігається лише шлях до файлу у AppDataDirectory, а не самі байти
    public string PhotoPath { get; set; } = string.Empty;

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsSynced { get; set; }
}
