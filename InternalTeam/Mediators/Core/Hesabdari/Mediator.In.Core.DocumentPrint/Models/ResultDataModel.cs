using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.DocumentPrint.Models
{
    public class ResultDataModel
    {
        public List<Document> Result { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CustomerInfo CustomerInfo { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            var documents = responseModel.DocumentPrints.GetValue("documents")?.List?.DocumentVO?
                .Select(document => new Document
                {
                    DocumentNumber = document.DocumentNumber,
                    Comment = document.Comment,
                    Confirmer = document.Confirmer,
                    Date = document.Date,
                    Currency = document.Currency,
                    Issuer = document.Issuer,
                    RelatedBranch = document.RelatedBranch,
                    Status = document.Status,
                    Serial = document.Serial,
                    ManualId = document.ManualId,
                    SheetNumber = document.SheetNumber,
                    TransactionNumber = document.TransactionNumber,
                    RelatedBranchSamCode = document.RelatedBranchSamCode,
                    CounterCode = document.CounterCode,
                    CounterName = document.CounterName,
                    SubSystem = document.SubSystem,
                    DocumentItems = document.DocumentItems?.DocumentItemVO?
                    .Select(documentItem => new DocumentItem
                    {
                        AccountNumber = documentItem.AccountNumber,
                        AccountTitle = documentItem.AccountTitle,
                        Debtor = documentItem.Debtor,
                        Amount = documentItem.Amount,
                        Comment = documentItem.Comment,
                        Row = documentItem.Row,
                        EqDocumentItemAmount = documentItem.EqDocumentItemAmount
                    })
                    .ToList()
                })
                .ToList();

            var antiMoneyLaundryCustomerInfo = responseModel.DocumentPrints.GetValue("customerinfo")?.AntiMoneyLaundryCustomerInfoVO;

            CustomerInfo customerInfo = null;
            if (antiMoneyLaundryCustomerInfo != null &&
                (!string.IsNullOrEmpty(antiMoneyLaundryCustomerInfo.CustomerNumber) ||
                !string.IsNullOrEmpty(antiMoneyLaundryCustomerInfo.FirstName) ||
                !string.IsNullOrEmpty(antiMoneyLaundryCustomerInfo.LastName)))
            {
                customerInfo = new CustomerInfo
                {
                    CustomerNumber = antiMoneyLaundryCustomerInfo.CustomerNumber,
                    FirstName = antiMoneyLaundryCustomerInfo.FirstName,
                    LastName = antiMoneyLaundryCustomerInfo.LastName
                };
            }

            return new ResultDataModel
            {
                Result = documents,
                CustomerInfo = customerInfo
            };
        }
    }

    public class Document
    {
        public string DocumentNumber { get; set; }
        public string Comment { get; set; }
        public string Confirmer { get; set; }
        public string Date { get; set; }
        public string Currency { get; set; }
        public string Issuer { get; set; }
        public string RelatedBranch { get; set; }
        public string Status { get; set; }
        public string Serial { get; set; }
        public string ManualId { get; set; }
        public string SheetNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string RelatedBranchSamCode { get; set; }
        public string CounterCode { get; set; }
        public string CounterName { get; set; }
        public string SubSystem { get; set; }
        public List<DocumentItem> DocumentItems { get; set; }
    }

    public class DocumentItem
    {
        public string AccountNumber { get; set; }
        public string AccountTitle { get; set; }
        public string Debtor { get; set; }
        public string Amount { get; set; }
        public string Comment { get; set; }
        public string Row { get; set; }
        public string EqDocumentItemAmount { get; set; }
    }

    public class CustomerInfo
    {
        public string CustomerNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
