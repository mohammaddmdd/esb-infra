using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models.SubModels
{
    public class DocumentItemModel
    {
        public bool IsDeptor { get; set; }

        public string AccountNumber { get; set; }

        public string DocumentItemType { get; set; }

        public decimal? Amount { get; set; }

        public string Comment { get; set; }

        public bool ShowDocumentNumber { get; set; }

        public List<SystemMetaDataModel> SystemMetaData { get; set; }

        public static DocumentItemModel Create(bool showDocumentNumber, string accountNumber, decimal amount, string comment, string documentItemType, bool isDeptor, List<SystemMetaDataModel> systemMetaDatas)
        {
            return new DocumentItemModel
            {
                ShowDocumentNumber = showDocumentNumber,
                AccountNumber = accountNumber,
                Amount = amount,
                Comment = comment,
                DocumentItemType = documentItemType,
                IsDeptor = isDeptor,
                SystemMetaData = systemMetaDatas.AnyNotNull() ? systemMetaDatas.Select(SystemMetaDataModel.Create).ToList() : null,
            };
        }
    }    
}
