using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cms.CardHolderAuthenticationEnd
{
    public enum CustomerType
    {
        RealCustomer, LegalCustomer, ForeignRealCustomer, ForeignLegalCustomer
    }

    public interface IGeneralResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class GeneralResponseModel : IGeneralResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

        public static IGeneralResponseModel Set(Message message, GeneralRequestModel generalRequestModel)
        {
            if (message == null || generalRequestModel==null)
                return null;
            return new GeneralResponseModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(generalRequestModel)
            };
        }
    }

    public class ResultData
    {
        public ResultData()
        {
            TransactionDate = (DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds.ToString();
            CustomerType = null;
        }
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public CustomerType? CustomerType { get; set; }
        public string NationalId { get; set; }

        public static ResultData Set(GeneralRequestModel generalRequestModel)
        {
            if (generalRequestModel == null)
                return null;
            return new ResultData
            {
                TransactionId = generalRequestModel.TransactionId,
                NationalId = generalRequestModel.NationalId,
                CustomerType = generalRequestModel.CustomerType
            };
        }
    }
}
