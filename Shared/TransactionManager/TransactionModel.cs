using Newtonsoft.Json;

namespace TransactionManager
{
    //public class TransactionDbModel
    //{
    //    public string TRANSACTION_ID { get; set; }
    //    public TransState STATE { get; set; }
    //    public string INSERT_DATE { get; set; }
    //    public string RESPONSEBODY { get; set; }
    //    public bool CouldOpenTrx => STATE == TransState.Failed || STATE == TransState.Reversed;
    //    //public TransactionModel TrxModel => new TransactionModel
    //    //{
    //    //    TransactionId = TRANSACTION_ID,
    //    //    State = STATE,
    //    //    InsertDate = INSERT_DATE,
    //    //    ResponseBody = ResponseBody,
    //    //};
    //}

    public class TransactionModel
    {
        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }
        [JsonProperty("STATE")]
        public TransState State { get; set; }
        [JsonProperty("INSERT_DATE")]
        public string InsertDate { get; set; }
        [JsonProperty("RESPONSE_BODY")]
        public string ResponseBody { get; set; }
        [JsonProperty("REQUEST_HASH")]
        public string RequestHash { get; set; }
        public bool CouldOpenTrx => State == TransState.Failed || State == TransState.Reversed;
    }

}
