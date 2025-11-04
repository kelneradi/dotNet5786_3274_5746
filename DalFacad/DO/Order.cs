// DalFacade/DO/Order.cs
namespace DO;

/// </summary>
/// <param name="Id">
/// The Order identifier. May be 0 when created by client code; DAL assigns a new Id on insert.
/// </param>
/// <param name="Address">
/// The destination address (never stored as null; DAL normalizes null to empty string on insert/update).
/// </param>
public record Order(int Id, string Address);
