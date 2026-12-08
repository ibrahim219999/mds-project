using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research;

/// <summary>Reusable query pieces shared by keyword search and smart search: filters, keyword matching and sorting.</summary>
public static class NoticeQueryExtensions
{
    public const int MaxKeywordTerms = 8;
    public const int MaxTermLength = 60;

    /// <summary>Splits keywords on whitespace and commas; drops repeats and over-long junk. Empty input gives no terms.</summary>
    public static IReadOnlyList<string> SplitKeywords(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        return text.Split(new[] { ' ', '\t', '\r', '\n', ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Length > MaxTermLength ? t[..MaxTermLength] : t)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(MaxKeywordTerms)
            .ToList();
    }

    /// <summary>
    /// Every keyword must appear (case-insensitive) in at least one searchable field. Terms are passed to
    /// the database as parameters, and LIKE wildcards typed by the user are escaped, so they are matched literally.
    /// </summary>
    public static IQueryable<Notice> ApplyKeywords(this IQueryable<Notice> query, IEnumerable<string> terms)
    {
        foreach (var term in terms)
        {
            var pattern = "%" + EscapeLike(term) + "%";
            query = query.Where(n =>
                EF.Functions.Like(n.TradeName, pattern, "\\")
                || EF.Functions.Like(n.ProductDescription, pattern, "\\")
                || EF.Functions.Like(n.FirmName, pattern, "\\")
                || EF.Functions.Like(n.RecallReason, pattern, "\\")
                || EF.Functions.Like(n.ProductCodeName, pattern, "\\")
                || EF.Functions.Like(n.RecallNumber, pattern, "\\"));
        }

        return query;
    }

    /// <summary>Applies the non-keyword filters: class, product code, firm, posted-date range and ongoing/terminated.</summary>
    public static IQueryable<Notice> ApplyFilters(this IQueryable<Notice> query, SearchCriteria criteria)
    {
        if (criteria.RecallClass.HasValue)
        {
            var recallClass = criteria.RecallClass.Value;
            query = query.Where(n => n.RecallClass == recallClass);
        }

        if (!string.IsNullOrWhiteSpace(criteria.ProductCode))
        {
            var code = EscapeLike(criteria.ProductCode.Trim());
            query = query.Where(n => EF.Functions.Like(n.ProductCode, code, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Firm))
        {
            var firm = "%" + EscapeLike(criteria.Firm.Trim()) + "%";
            query = query.Where(n => EF.Functions.Like(n.FirmName, firm, "\\"));
        }

        if (criteria.PostedFrom.HasValue)
        {
            var from = criteria.PostedFrom.Value.Date;
            query = query.Where(n => n.PostedDate >= from);
        }

        if (criteria.PostedTo.HasValue)
        {
            var before = criteria.PostedTo.Value.Date.AddDays(1);
            query = query.Where(n => n.PostedDate < before);
        }

        return criteria.Status switch
        {
            StatusFilter.Ongoing => query.Where(n => n.TerminationDate == null),
            StatusFilter.Terminated => query.Where(n => n.TerminationDate != null),
            _ => query
        };
    }

    /// <summary>Sorts by date (posted, falling back to classification), class, or firm. Id breaks ties so paging is stable.</summary>
    public static IQueryable<Notice> ApplySort(this IQueryable<Notice> query, SearchSort sort) => sort switch
    {
        SearchSort.Oldest => query.OrderBy(n => n.PostedDate ?? n.ClassificationDate).ThenBy(n => n.Id),
        SearchSort.MostSerious => query.OrderBy(n => n.RecallClass).ThenByDescending(n => n.PostedDate ?? n.ClassificationDate).ThenBy(n => n.Id),
        SearchSort.Firm => query.OrderBy(n => n.FirmName).ThenBy(n => n.Id),
        _ => query.OrderByDescending(n => n.PostedDate ?? n.ClassificationDate).ThenBy(n => n.Id)
    };

    /// <summary>Escapes the LIKE wildcards % and _ (and the escape character itself) so user text is matched literally.</summary>
    internal static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
