namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit
{
    public class ResponseBlockCreditResult
    {
        public long? Id { get; set; }

        public List<long> BusinessIds { get; set; }

        public List<long> ProductIds { get; set; }

        public List<ResponseBlockCreditGuildCode> GuildCodes { get; set; }

        public string HashCode { get; set; }

        public ResponseBlockCreditUser User { get; set; }
    }
}
