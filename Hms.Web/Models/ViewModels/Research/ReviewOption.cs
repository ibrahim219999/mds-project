using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Research;

public record ReviewOption(int Id, string Title, ReviewStatus Status);

public record ProductCodeOption(string Code, string Name);
