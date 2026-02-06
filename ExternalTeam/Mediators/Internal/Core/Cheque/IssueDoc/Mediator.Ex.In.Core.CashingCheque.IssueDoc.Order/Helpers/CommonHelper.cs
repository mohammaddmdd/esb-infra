namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Helpers;

public static class CommonHelper
{
    public static string GetCustomerTypeValue(string customerType)
    {
        return customerType.ToLower() switch
        {
            "realcustomer" => "IRANIAN_REAL_PICHAK_PERSON_TYPE",
            "legalcustomer" => "IRANIAN_LEGAL_PICHAK_PERSON_TYPE",
            "foreignrealcustomer" => "FOREIGN_REAL_PICHAK_PERSON_TYPE",
            "foreignlegalcustomer" => "FOREIGN_LEGAL_PICHAK_PERSON_TYPE",
            _ => "-",
        };
    }
}
