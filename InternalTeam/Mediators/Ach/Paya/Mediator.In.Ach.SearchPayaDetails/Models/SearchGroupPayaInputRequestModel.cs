namespace Mediator.In.Ach.SearchPayaDetails.Models
{
    public class SearchGroupPayaInputRequestModel
    {
        public string FromTransactionDate { get; set; }
        public string ToTransactionDate { get; set; }
        public string AsyncTrackerId { get; set; }
    }
}