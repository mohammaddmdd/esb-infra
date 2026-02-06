using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;

namespace Mediator.In.ModernBanking.SearchCampaignList.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            CreateDateRangeInputModel createDateRangeInputModel = new CreateDateRangeInputModel();
            ExpireDateRangeInputModel expireDateRangeInputModel = new ExpireDateRangeInputModel();

            var RequestBody = new Dictionary<string, object>
                {
                   { "pageNumber",int.Parse(inputRequestModel.PageNumber)},
                   { "pageSize",int.Parse(inputRequestModel.PageSize)},
                };

            if (!string.IsNullOrWhiteSpace(inputRequestModel.UniqueNumber))
                RequestBody.Add("uniqueNumber", long.Parse(inputRequestModel.UniqueNumber));

            if (!string.IsNullOrWhiteSpace(inputRequestModel.Name))
                RequestBody.Add("name", inputRequestModel.Name);

            if (!string.IsNullOrWhiteSpace(inputRequestModel.OrganizationRelationUniqueNumber))
                RequestBody.Add("organizationRelationUniqueNumber", long.Parse(inputRequestModel.OrganizationRelationUniqueNumber));

            if (!string.IsNullOrWhiteSpace(inputRequestModel.ParentOrganizationUniqueNumber))
                RequestBody.Add("parentOrganizationUniqueNumber", long.Parse(inputRequestModel.ParentOrganizationUniqueNumber));

            if (!string.IsNullOrWhiteSpace(inputRequestModel.ChildOrganizationUniqueNumber))
                RequestBody.Add("childOrganizationUniqueNumber", long.Parse(inputRequestModel.ChildOrganizationUniqueNumber));

            if (!string.IsNullOrWhiteSpace(inputRequestModel.RecordStatus))
                RequestBody.Add("recordStatus", long.Parse(inputRequestModel.RecordStatus));

            if (!string.IsNullOrWhiteSpace(inputRequestModel.CreateFromDate))

                createDateRangeInputModel.dateTimeFrom = inputRequestModel.CreateFromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrWhiteSpace(inputRequestModel.CreateToDate))
                createDateRangeInputModel.dateTimeTo = inputRequestModel.CreateToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrEmpty(createDateRangeInputModel.dateTimeFrom) || !string.IsNullOrEmpty(createDateRangeInputModel.dateTimeTo))
                RequestBody.Add("createDateRangeInputModel", createDateRangeInputModel);


            if (!string.IsNullOrWhiteSpace(inputRequestModel.ExpireFromDate))

                expireDateRangeInputModel.dateTimeFrom = inputRequestModel.CreateToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrWhiteSpace(inputRequestModel.ExpireToDate))
                expireDateRangeInputModel.dateTimeTo = inputRequestModel.ExpireToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrEmpty(expireDateRangeInputModel.dateTimeFrom) || !string.IsNullOrEmpty(expireDateRangeInputModel.dateTimeTo))
                RequestBody.Add("expireDateRangeInputModel", expireDateRangeInputModel);

            return RequestBody.ToJson().ConvertToBytes();

        }

    }
}
