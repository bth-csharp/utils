namespace MyBank2.src;

public class Bank
{
    public string BankName { get; }
    private List<BankAccount> _accounts;

    public Bank(string bankName)
    {
        this.BankName = bankName;
        this._accounts = new List<BankAccount>();
    }

    public void AddAccount(BankAccount newAccount)
    {
        this._accounts.Add(newAccount);
    }

    public virtual string GetNoOfAccounts()
    {
        return this._accounts.Count.ToString();
    }

    public string GetDescription()
    {
        return $"Banken heter {this.BankName} och har {GetNoOfAccounts()} konton.";
    }
}