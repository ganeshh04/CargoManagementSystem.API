namespace CargoManagementSystem.API.Modules.PaymentManagement.Models
{
    public enum PaymentMethod
    {
        Cash,
        BankTransfer,
        CreditCard,
        Cheque,
        OnlinePayment,

        // Bill to customer's credit account — increases their outstanding balance
        CreditAccount
    }
}
