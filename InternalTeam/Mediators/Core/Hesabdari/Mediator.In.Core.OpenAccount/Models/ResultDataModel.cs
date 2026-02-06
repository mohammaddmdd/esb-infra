using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.OpenAccount.Models
{
    public class ResultDataModel
    {
        public string Id { get; set; }
        public string BranchCode { get; set; }
        public string AccountNumber { get; set; }
        public string Amount { get; set; }
        public string Title { get; set; }
        public TopicRes Topic { get; set; }
        public string IsoCode { get; set; }
        public string OpeninngDate { get; set; }
        public string StatusCode { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                Id = responseModel.Id,
                BranchCode = responseModel.BranchCode,
                AccountNumber = responseModel.AccountNumber,
                Amount = responseModel.Amount,
                Title = responseModel.Title,
                Topic = new TopicRes
                {
                    Id = responseModel.Topic?.Id,
                    Title = responseModel.Topic?.Title,
                    Code = responseModel.Topic?.Code,
                    IsDebtor = responseModel.Topic?.IsDebtor.ToSafeBool(),
                    UnderLineOrOverlineCode = responseModel.Topic?.UnderLineOrOverlineCode,
                    TypeCode = responseModel.Topic?.TypeCode,
                    HasOppositeAccount = responseModel.Topic?.HasOppositeAccount.ToSafeBool(),
                    NumOfOpennableAccountsCode = responseModel.Topic?.NumOfOpennableAccountsCode,
                    PermanentOrTemporary = responseModel.Topic?.PermanentOrTemporary
                },
                IsoCode = responseModel.IsoCode,
                OpeninngDate = responseModel.OpeninngDate,
                StatusCode = responseModel.StatusCode
            };
        }

        public class TopicRes
        {
            public string Id { get; set; }
            public string Title { get; set; }
            public string Code { get; set; }
            public bool? IsDebtor { get; set; }
            public string UnderLineOrOverlineCode { get; set; }
            public string TypeCode { get; set; }
            public bool? HasOppositeAccount { get; set; }
            public string NumOfOpennableAccountsCode { get; set; }
            public string PermanentOrTemporary { get; set; }
        }
    }
}