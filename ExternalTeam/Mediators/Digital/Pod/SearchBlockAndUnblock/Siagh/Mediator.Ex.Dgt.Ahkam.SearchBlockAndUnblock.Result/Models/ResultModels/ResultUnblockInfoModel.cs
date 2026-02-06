namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models.ResultModels
{
    public class ResultUnblockInfo
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultIssuer Issuer { get; set; }

        public ResultUnblockInfoLetter UnblockInfoLetter { get; set; }

        public string Context { get; set; }

    }
}
