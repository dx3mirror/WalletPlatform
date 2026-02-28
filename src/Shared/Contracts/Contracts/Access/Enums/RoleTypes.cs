namespace WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

/// <summary>
/// Тип роли (для API SecurityService).
/// </summary>
public class RoleTypes
{
    public static readonly RoleTypes Client = new() { Name = "Client", Id = "Client" };
    public static readonly RoleTypes Seller = new() { Name = "Seller", Id = "Seller" };
    public static readonly RoleTypes Manager = new() { Name = "Manager", Id = "Manager" };

    public string? Name { get; set; }
    public string? Id { get; set; }
}
