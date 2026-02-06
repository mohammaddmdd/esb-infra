using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.PayaIssueDocument.Start.Models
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
            //var documentItem = inputRequestModel.DocumentItem.FirstOrDefault(item => item.IsDeptor == false);

            var listRequest = new List<GetDepositNumberByIbanRequestModel>();

            listRequest.AddRange(
                inputRequestModel.DocumentItem.Where(i => i.DocumentItemType.ToUpper() == "DEPOSIT" && !string.IsNullOrEmpty(i.BillNumber)).Select(
                     c => new GetDepositNumberByIbanRequestModel()
                     {
                         Amount = c.Amount,
                         BillNumber = c.BillNumber,
                         IbanNumber = c.AccountNumber,
                         IsDebtor = c.IsDeptor.ToSafeBool(),
                         IsCtRequest = inputRequestModel.IsCtRequest.ToSafeBool()
                     }
                    ).ToList()

                );
            return listRequest;


            //new GetDepositNumberByIbanRequestModel
            //{
            //    IbanNumber = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any() ?
            //            inputRequestModel.DocumentItem.Where(a => a.IsDeptor == false && a.DocumentItemType.ToUpper() == "DEPOSIT").Select(a => a.AccountNumber).FirstOrDefault() : null,
            //    Amount = documentItem?.Amount ?? 0,
            //    BillNumber = documentItem.BillNumber
            //};
        }
    }
}