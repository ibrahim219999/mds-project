using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Research;

/// <summary>A review shown in a drop-down: just enough to pick it.</summary>
public record ReviewOption(int Id, string Title, ReviewStatus Status);

/// <summary>A product code with its name, for the search filter drop-down.</summary>
public record ProductCodeOption(string Code, string Name);
