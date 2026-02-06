namespace Mediator.Ex.Safteh.CreatePromissory.Models.SubModels
{
    public class ResultData
    {
        public long? Amount { get; set; }

        public string Description { get; set; }

        public string State { get; set; }

        public long? TerminalId { get; set; }

        public string TreasuryId { get; set; }

        public string RequestId { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Amount = response.Amount,
                Description = response.Description,
                State = response.State,
                TerminalId = response.TerminalId,
                RequestId = response.RequestId,
                TreasuryId = response.TreasuryId
            };
        }
    }
}