namespace Mediator.Ipg.BlockCard
{
    public class BlockCardResponse
    {
        public BlockCardResult BlockCardResult { get; set; }
    }

    public class BlockCardResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public long SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }
        public string Result { get; set; }
    }

}


