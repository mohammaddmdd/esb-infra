namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class Charging
    {
        public bool IsSuccess { get; set; }
        public string ReceivedDt { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string TerminalId { get; set; }
        public string Guid { get; set; }
        public string SerialNum { get; set; }
        public string Pin { get; set; }        

        public static Charging Set(ChargingResponse response)
        {
            if (response is null) return null;

            return new Charging
            {                
                IsSuccess = response.IsSuccess,
                Guid = response.Guid,
                SerialNum = response.SerialNum,
                Pin = response.Pin,
                TerminalId = response.TerminalId,
                ReceivedDt = response.ReceivedDt,
                TraceNo = response.TraceNo,
                ReferenceNo = response.ReferenceNo                
            };
        }
    }
}
