using MyBank2.src;
using Moq;

[TestFixture]
public class BankTests
{
    private Bank _bank;
    private const string BANK_NAME = "Test bank";

    [SetUp]
    public void Setup()
    {
        // Arrange
        _bank = new Bank(BANK_NAME);
    }

    [Test]
    public void TestCreateBank()
    {
        // Assert and Act
        Assert.That(_bank.BankName, Does.Contain(BANK_NAME));
        Assert.That(_bank.GetNoOfAccounts(), Does.Contain("0"));
    }

    [Test]
    public void TestCreateBankDescription()
    {
        // Assert and Act
        Assert.That(_bank.GetDescription(), Does.Contain($"Banken heter {_bank.BankName} och har {_bank.GetNoOfAccounts()} konton."));
    }

    [Test]
    public void TestAddAccounts()
    {
        // Arrange
        var mockAccount1 = new Mock<BankAccount>("Owner 1", 12000m);
        var mockAccount2 = new Mock<BankAccount>("Owner 2", 2000m);

        // Act
        _bank.AddAccount(mockAccount1.Object);
        _bank.AddAccount(mockAccount2.Object);

        // Assert
        Assert.That(_bank.GetNoOfAccounts(), Does.Contain("2"));
    }

    [Test]
    public void TestNoOfAccounts()
    {
        // Arrange
        var mockBank = new Mock<Bank>(BANK_NAME) 
{ CallBase = true };

        mockBank.Setup(b => b.GetNoOfAccounts()).Returns("2");

        // Act
        var noOfAccounts = mockBank.Object.GetNoOfAccounts();

        // Assert
        Assert.That(noOfAccounts, Does.Contain("2"));
    }

    [Test]
    public void TestDescriptionWithInterface()
    {
        // Arrange
        var mockBank = new Mock<IBank>();
        string message = $"Banken heter {BANK_NAME}";
        mockBank.Setup(m => m.PrintDescription()).Callback(() => Console.WriteLine(message));

        // Act
        mockBank.Object.PrintDescription();

        // Assert att Verify använts en gång
        mockBank.Verify(b => b.PrintDescription(), Times.Once());
    }

    [Test]
    public void TestNoOfAccountsWithInterface()
    {
        // Arrange
        var mockBank = new Mock<IBank>();
        mockBank.Setup(m => m.GetNoOfAccounts()).Returns("3");

        // Act
        var noOfAccounts = mockBank.Object.GetNoOfAccounts();

        // Assert
        mockBank.Verify(m => m.GetNoOfAccounts(), Times.AtLeastOnce());
        Assert.That(noOfAccounts, Does.Contain("3")); 
    }
}
