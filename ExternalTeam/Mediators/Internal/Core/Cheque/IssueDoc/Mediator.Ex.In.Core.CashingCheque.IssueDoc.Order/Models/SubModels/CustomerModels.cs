using Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Helpers;

namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models.SubModels;

public class Customer
{
    public string NationalCode { get; set; }

    public string ShahabCode { get; set; }
    private string _customerType { get; set; }

    public string CustomerType
    {
        get
        {
            return _customerType;
        }

        set
        {
            _customerType = CommonHelper.GetCustomerTypeValue(value);
        }
    }
}
