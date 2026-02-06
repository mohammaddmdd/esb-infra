using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شناسه مودی
        /// </summary>
        public string NationalCode { get; set; }

        public static OutputRequest Create(DataInputRequest dataInputRequest)
        {
            if (dataInputRequest is null)
                return null;

            return new OutputRequest
            {
                NationalCode = dataInputRequest.Nid
            };
        }
    }
}