namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit
{
    public class ResponseBlockCreditGuildCode
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResponseBlockCreditImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }
    }
}
