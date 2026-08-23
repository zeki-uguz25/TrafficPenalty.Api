namespace TrafficPenalty.Api.Common;

/// <summary>
/// Index tablolarındaki kebab (üç nokta) aksiyon menüsü için görünüm modeli.
/// </summary>
public class ActionMenuViewModel
{
    public int Id { get; set; }
    public string Controller { get; set; } = null!;
    public string DetailsAction { get; set; } = "Details";
    public string? EditAction { get; set; }
    public bool CanEdit { get; set; }
    public bool DetailsIsModal { get; set; }
    public bool EditIsModal { get; set; }
    public bool CanDelete { get; set; }
    public string DeleteConfirmMessage { get; set; } = null!;
    public string? DeleteBlockedMessage { get; set; }
}
