using Mediator.Ex.Samat.Relationships.Calculate.Models.SubModels;

namespace Mediator.Ex.Samat.Relationships.Calculate.Models
{
    public class InputRequest
    {
        public string SamatRequestNo { get; set; }

        public long CustomerType { get; set; }

        public string NationalIdOrLegalId { get; set; }

        public string BirthDateOrRegisterDate { get; set; }

        public List<Relation> Relations { get; set; }
    }
    public class RelationshipInputRequest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public ResponseResultData ResultData { get; set; }
    }

    public class RelationshipInputRequestV3
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public ResponseResultDataV3 ResultData { get; set; }
    }
}
