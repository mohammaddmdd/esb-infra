using Newtonsoft.Json;

namespace Mediator.In.Core.BlockAmountForBourse.Response.Models
{
    public class InquiryBrokerDepositNumberResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }

        public class ResultDataModel
        {
            public string DepositNumber { get; set; }
            public int BrokerId { get; set; }
            public BrokerAssignmentState State { get; set; }
        }

        public enum BrokerAssignmentState
        {
            NoDelegation, InactiveDelegation, ActiveDelegation
        }
    }
}