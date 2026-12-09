namespace Hms.Web.Services.Research;

public record ImportSummary(int RowsRead, int Imported, int SkippedDuplicate, int SkippedInvalid)
{
    public override string ToString() =>
        $"{RowsRead} rows read, {Imported} imported, {SkippedDuplicate} duplicate recall numbers skipped, {SkippedInvalid} invalid rows skipped";
}
