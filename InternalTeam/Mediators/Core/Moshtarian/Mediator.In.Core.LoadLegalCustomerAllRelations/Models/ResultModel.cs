using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.LoadLegalCustomerAllRelations.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message, SearchEsbRelationVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel == null ? null : ResultData.Set(responseModel)
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string CustomerNumber { get; set; }
        public List<Results> Result { get; set; }
        public static ResultData Set(SearchEsbRelationVO responseModel)
        {
            return new ResultData
            {
                Name = responseModel.Name,
                NationalCode = responseModel.NationalCode,
                CustomerNumber = responseModel.CustomerNumber,
                Result = Results.Set(responseModel.EsbCustomerRelationVOS)
            };
        }
    }
    public class Results
    {
        public string EndDate { get; set; }
        public string RemoveDate { get; set; }
        public string StartDate { get; set; }
        public string VotingRights { get; set; }
        public string RelatedCustomerNumber { get; set; }
        public string RelatedCustomerLastName { get; set; }
        public string RelatedCustomerFirstName { get; set; }
        public string RelatedCustomerNationalCode { get; set; }
        public string RelatedCustomerName { get; set; }
        public string StatusId { get; set; }
        public string StatusValue { get; set; }
        public string RelationTypeId { get; set; }
        public string RelationTypeValue { get; set; }
        public string ManualId { get; set; }
        public string SharePercent { get; set; }
        public string ProxyNumber { get; set; }
        public string Customer3 { get; set; }
        public string UnLimitedDate { get; set; }
        public static List<Results> Set(EsbCustomerRelationVOS esbCustomerRelationVOS)
        {
            return esbCustomerRelationVOS?.SearchEsbCustomerRelationVO?.Select(x => new Results
            {
                EndDate = x?.EndDate,
                RemoveDate = x?.RemoveDate,
                StartDate = x?.StartDate,
                VotingRights = x?.VotingRights,
                RelatedCustomerNumber = x?.RelatedCustomerNumber,
                RelatedCustomerLastName = x?.RelatedCustomerLastName,
                RelatedCustomerFirstName = x?.RelatedCustomerFirstName,
                RelatedCustomerNationalCode = x?.RelatedCustomerNationalCode,
                RelatedCustomerName = x.RelatedCustomerName,
                StatusId = x?.StatusId,
                StatusValue = x?.StatusValue,
                RelationTypeId = x?.RelationTypeId,
                RelationTypeValue = x?.RelationTypeValue,
                ManualId = x.ManualId,
                SharePercent = x?.SharePercent,
                ProxyNumber = x.ProxyNumber,
                Customer3 = x.Customer3,
                UnLimitedDate = x.UnLimitedDate,
            }).ToList();


        }
    }
}
