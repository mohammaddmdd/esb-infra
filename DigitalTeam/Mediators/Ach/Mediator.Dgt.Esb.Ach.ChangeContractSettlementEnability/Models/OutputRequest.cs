namespace Mediator.Dgt.Esb.Ach.ChangeContractSettlementEnability.Models
{
    internal class OutputRequest
    {
        public string RequestId { get; set; }
        public InputRequest Data { get; set; }
        public OperationType OperationType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string reqId)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Data = inputRequest,
                OperationType = OperationType.ChangeEnability,
                RequestId = reqId
            };
        }
    }
}