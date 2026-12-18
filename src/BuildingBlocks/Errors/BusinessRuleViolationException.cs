namespace MicroShop.BuildingBlocks.Errors;

/// <summary>
/// Thrown when a business rule is violated.
/// </summary>
public sealed class BusinessRuleViolationException(string message) : Exception(message);