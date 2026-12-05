namespace MyBank2.src;

public interface IBank
{
    string BankName { get; }

    string GetNoOfAccounts();
    void PrintDescription();
}
