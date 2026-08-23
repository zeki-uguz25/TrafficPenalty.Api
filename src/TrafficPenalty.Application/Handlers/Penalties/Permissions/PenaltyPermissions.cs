namespace TrafficPenalty.Application.Handlers.Penalties.Permissions;

public static class PenaltyPermissions
{
    public const string GetList = "Penalties.GetList";
    public const string GetDetail = "Penalties.GetDetail";
    public const string Create = "Penalties.Create";
    public const string Update = "Penalties.Update";

    public const string ApproveYonetici = "Penalties.Approve.Yonetici";
    public const string RejectYonetici = "Penalties.Reject.Yonetici";

    public const string ApproveFinans = "Penalties.Approve.Finans";
    public const string RejectFinans = "Penalties.Reject.Finans";

    public const string Reopen = "Penalties.Reopen";
    public const string Delete = "Penalties.Delete";
}
