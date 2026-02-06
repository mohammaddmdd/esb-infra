using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners
{
    public class BtmGeneralReverseResponse
    {
        public IEnumerable<object> Data { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
    }
}