namespace Hms.Web.Services.Research.Smart;

/// <summary>The notice fields smart search looks at, in order of importance.</summary>
public enum NoticeField
{
    TradeName,
    ProductCodeName,
    ProductDescription,
    RecallReason,
    FirmName,
    RecallNumber
}

/// <summary>Relevance weights and display names for each searchable field.</summary>
public static class NoticeFieldInfo
{
    public static readonly IReadOnlyList<NoticeField> All = Enum.GetValues<NoticeField>();

    /// <summary>Trade name counts most, then product code name, description, reason and firm.</summary>
    public static double Weight(NoticeField field) => field switch
    {
        NoticeField.TradeName => 5.0,
        NoticeField.ProductCodeName => 4.0,
        NoticeField.ProductDescription => 3.0,
        NoticeField.RecallReason => 2.0,
        NoticeField.FirmName => 1.0,
        NoticeField.RecallNumber => 5.0,
        _ => 0.0
    };

    public static string Label(NoticeField field) => field switch
    {
        NoticeField.TradeName => "trade name",
        NoticeField.ProductCodeName => "product code name",
        NoticeField.ProductDescription => "description",
        NoticeField.RecallReason => "reason",
        NoticeField.FirmName => "firm",
        NoticeField.RecallNumber => "recall number",
        _ => field.ToString()
    };
}
