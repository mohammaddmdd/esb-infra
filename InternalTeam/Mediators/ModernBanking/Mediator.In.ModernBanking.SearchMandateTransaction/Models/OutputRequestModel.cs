using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SearchMandateTransaction.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(RequestModel requestModel)
        {
            TransactionDateRangeInputModel transactionDateRange = new TransactionDateRangeInputModel();
            var RequestBody = new Dictionary<string, object>
                {
                   { "pageNumber",int.Parse(requestModel.PageNumber)},
                   { "pageSize",int.Parse(requestModel.PageSize)},
                };

            if (!string.IsNullOrWhiteSpace(requestModel.MandateUniqueNumber))
                RequestBody.Add("mandateUniqueNumber", long.Parse(requestModel.MandateUniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.UniqueNumber))
                RequestBody.Add("uniqueNumber", long.Parse(requestModel.UniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.BillId))
                RequestBody.Add("transferBillNumber", requestModel.BillId);

            if (!string.IsNullOrWhiteSpace(requestModel.FromDate))

                transactionDateRange.dateTimeFrom = requestModel.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrWhiteSpace(requestModel.ToDate))
                transactionDateRange.dateTimeTo = requestModel.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrEmpty(transactionDateRange.dateTimeFrom) || !string.IsNullOrEmpty(transactionDateRange.dateTimeTo))
                RequestBody.Add("transactionDateRangeInputModel", transactionDateRange);

            if (!string.IsNullOrWhiteSpace(requestModel.NationalCode))
                RequestBody.Add("customerIdentificationNumber", requestModel.NationalCode);

            if (!string.IsNullOrWhiteSpace(requestModel.CustomerNumber))
                RequestBody.Add("customerNumber", requestModel.CustomerNumber);

            if (!string.IsNullOrWhiteSpace(requestModel.CampaignUniqueNumber))
                RequestBody.Add("campaignUniqueNumber", long.Parse(requestModel.CampaignUniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.OrganizationUniqueNumber))
                RequestBody.Add("organizationUniqueNumber", long.Parse(requestModel.OrganizationUniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.Amount))
                RequestBody.Add("amount", requestModel.Amount);

            if (!string.IsNullOrWhiteSpace(requestModel.TransactionStatus))
                RequestBody.Add("transactionStatus", int.Parse(requestModel.TransactionStatus));

            if (!string.IsNullOrWhiteSpace(requestModel.SourceDepositNumber))
                RequestBody.Add("sourceDepositNumber", requestModel.SourceDepositNumber);

            if (!string.IsNullOrWhiteSpace(requestModel.DestDepositNumber))
                RequestBody.Add("destinationDepositNumber", requestModel.DestDepositNumber);

            if (!string.IsNullOrWhiteSpace(requestModel.MobileNumber))
                RequestBody.Add("mobileNumber", requestModel.MobileNumber);

            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}