namespace Mediator.Ex.Wallet.ChargeComplete.Models.SubModels
{
    public class ResultOutput
    {        
        public long? TraceCode { get; set; }
       
        public int? Amount { get; set; }
        
        public string ReferenceNo { get; set; }
       
        public string ResponseTime { get; set; }
        
        public int? WageAmount { get; set; }

        public static ResultOutput Set(Response response)
        { 
            if(response is null || response.Message?.Data?.ResultSet?.Output is null) return null;

            return new ResultOutput
            {
                Amount = response.Message.Data.ResultSet.Output.Amount,
                ReferenceNo = response.Message.Data.ResultSet.Output.ReferenceNo,
                ResponseTime = response.Message.Data.ResultSet.Output.ResponseTime,
                TraceCode = response.Message.Data.ResultSet.Output.TraceCode,
                WageAmount = response.Message.Data.ResultSet.Output.WageAmount
            };
        }
    }
}
