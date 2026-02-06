using Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models.SubModels;

namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models;

public class InputRequest
{
    public Cheque Cheque {  get; set; }
    public IssueDocument IssueDoc {  get; set; }
}
