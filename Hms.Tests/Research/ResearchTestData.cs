using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.Enums;

namespace Hms.Tests.Research;

/// <summary>Small builders so each test states only the fields it cares about.</summary>
internal static class ResearchTestData
{
    public const string Owner = "emp-0001";
    public const string OtherUser = "emp-0002";

    public static Notice MakeNotice(
        string recallNumber,
        string tradeName = "Generic device",
        string description = "A medical device.",
        string productCode = "AAA",
        string productCodeName = "DEVICE, GENERIC",
        string firm = "Acme Medical",
        string reason = "Unspecified defect.",
        RecallClass recallClass = RecallClass.ClassII,
        DateTime? posted = null,
        DateTime? terminated = null) => new()
        {
            RecallNumber = recallNumber,
            TradeName = tradeName,
            ProductDescription = description,
            ProductCode = productCode,
            ProductCodeName = productCodeName,
            FirmName = firm,
            RecallReason = reason,
            RecallClass = recallClass,
            PostedDate = posted,
            ClassificationDate = posted,
            TerminationDate = terminated
        };

    public static void AddUsers(AppDbContext db, params string[] ids)
    {
        foreach (var id in ids)
        {
            db.Users.Add(new ApplicationUser { Id = id, UserName = id + "@test", DisplayName = id });
        }

        db.SaveChanges();
    }

    /// <summary>Adds both test users and the notices, and returns the saved notices.</summary>
    public static List<Notice> Seed(AppDbContext db, params Notice[] notices)
    {
        AddUsers(db, Owner, OtherUser);
        db.Notices.AddRange(notices);
        db.SaveChanges();
        return notices.ToList();
    }

    /// <summary>A fixed set of notices that covers classes, dates, firms and terminated/ongoing recalls.</summary>
    public static List<Notice> SeedStandardSet(AppDbContext db) => Seed(db,
        MakeNotice("Z-0001-2020", "Cuffed Tracheal Tube", "Inflatable cuff may leak air.", "BSK", "CUFF, TRACHEAL TUBE", "Alpha Corp",
            "Seal failure of the cuff.", RecallClass.ClassI, new DateTime(2020, 1, 10)),
        MakeNotice("Z-0002-2020", "Anesthesia Machine X", "Gas machine software may stop.", "BSZ", "GAS-MACHINE, ANESTHESIA", "Beta Inc",
            "Software error.", RecallClass.ClassII, new DateTime(2020, 3, 5), new DateTime(2020, 9, 1)),
        MakeNotice("Z-0003-2021", "Heart Valve Sizer", "Sizer may be mislabelled.", "DRO", "VALVE SIZER", "Gamma Ltd",
            "Wrong label.", RecallClass.ClassIII, new DateTime(2021, 6, 20)),
        MakeNotice("Z-0004-2021", "Tracheostomy Tube Plus", "Tracheal tube with inner cannula.", "BSK", "CUFF, TRACHEAL TUBE", "Alpha Corp",
            "Cannula may detach.", RecallClass.ClassI, new DateTime(2021, 2, 14), new DateTime(2021, 12, 31)),
        MakeNotice("Z-0005-2022", "Ventilator V9", "Emergency ventilator.", "BTL", "VENTILATOR, EMERGENCY", "Delta GmbH",
            "Alarm may not sound.", RecallClass.ClassII, new DateTime(2022, 5, 1)));
}
