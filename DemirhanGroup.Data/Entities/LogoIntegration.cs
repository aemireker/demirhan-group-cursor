using System;

namespace DemirhanGroup.Data.Entities;

public class LogoIntegration : BaseEntity
{
    public string ApiUrl { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastSyncDate { get; set; }
    public int SyncIntervalMinutes { get; set; } = 30; // Dakika cinsinden
    public string? LastError { get; set; }
    public bool AutoSyncEnabled { get; set; } = true;
}

public class LogoSyncLog : BaseEntity
{
    public DateTime SyncDate { get; set; }
    public string SyncType { get; set; } = string.Empty; // "Products", "Stock", "Prices"
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public int RecordsProcessed { get; set; }
    public int RecordsUpdated { get; set; }
    public int RecordsCreated { get; set; }
    public TimeSpan Duration { get; set; }
}
