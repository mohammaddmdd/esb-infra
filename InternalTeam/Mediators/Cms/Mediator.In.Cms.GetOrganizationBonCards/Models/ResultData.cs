namespace Mediator.In.Cms.GetOrganizationBonCards.Models
{
    public class ResultData
    {
        public string OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public List<CardResult> Result { get; set; }
    }
    public class CardResult
    {
        public string CardPAN { get; set; }
        public string CardHolderFullName { get; set; }
        public string CardHolderPersonnelNo { get; set; }
        public string IssueDate { get; set; }
        public string CardState { get; set; }
        public string TotalAmount { get; set; }
        public List<RoutingAccount> RoutingAccounts { get; set; }
    }

    public class RoutingAccount
    {
        public string Description { get; set; }
        public string AccountNumber { get; set; }
        public string Amount { get; set; }
    }
}
