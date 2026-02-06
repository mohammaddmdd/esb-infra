using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models.SubModels;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models
{
    public class InputRequest
    {
        public long PersonNin { get; set; }

        public List<Relation> Relations { get; set; }        
    }
    
    public class RelationshipInquiryInputRequest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public ResponseResultData ResultData { get; set; }
    }
}
