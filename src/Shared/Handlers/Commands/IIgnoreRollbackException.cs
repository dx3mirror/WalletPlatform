namespace WalletPlatform.Shared.Handlers.Commands;

/// <summary>
/// Маркер исключения: при выбросе не откатывать текущую транзакцию (транзакционная граница остаётся под контролем вызывающего кода).
/// </summary>
public interface IIgnoreRollbackException
{
}
