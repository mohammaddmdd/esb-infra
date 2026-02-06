using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SatnaIssueDocument.start.Models
{
    public class GetDepositNumberByIbanRequestModel : IRequestBody
    {
        public string IbanNumber { get; set; }
        public decimal Amount { get; set; }
        public string BillNumber { get; set; }
        public bool IsDebtor { get; set; }
        public bool IsCtRequest { get; set; }

        public static List<GetDepositNumberByIbanRequestModel> CreateGetIbanRequest(InputRequestModel inputRequestModel)
        {

            var listRequest = new List<GetDepositNumberByIbanRequestModel>();

            listRequest.AddRange(
                inputRequestModel.DocumentItem.Where(i => i.DocumentItemType.ToUpper() == "DEPOSIT" && !string.IsNullOrEmpty(i.BillNumber)).Select(
                     c => new GetDepositNumberByIbanRequestModel()
                     {
                         Amount = c.Amount,
                         BillNumber = c.BillNumber,
                         IbanNumber = c.AccountNumber,
                         IsDebtor = c.IsDeptor.ToSafeBool(),
                         IsCtRequest = inputRequestModel.IsOutgoingRequest.ToSafeBool()
                     }
                    ).ToList()

                );
            return listRequest;
        }
    }

}
