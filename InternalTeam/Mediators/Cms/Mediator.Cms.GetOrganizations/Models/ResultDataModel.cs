using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.Cms.GetOrganizations.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultDataModel()
            {
                Result = responseModel.OrganizationAccountsVOList?.Select(x =>
                                 new Result
                                 {
                                     OrganizationName = x.OrganizationName,
                                     CustomerNumber = x.CustomerNumber,
                                     OrganizationCode = x.OrganizationCode,
                                     OrganizationState = x.OrganizationState,
                                     Accounts = x.Accounts?.Select(x =>
                                     new AccountDetail
                                     {
                                         AccountNumber = x.AccountNumber,
                                         AccountDesc = x.AccountDesc,

                                     }).ToList()
                                 }).ToList()
            };
        }
        }
        public class AccountDetail
        {
            public string AccountNumber { get; set; }
            public string AccountDesc { get; set; }
        }
    public class Result
    {
        public string OrganizationName { get; set; }
        public string CustomerNumber { get; set; }
        public int? OrganizationCode { get; set; }
        public int? OrganizationState { get; set; }
        public List<AccountDetail> Accounts { get; set; }
    }
}

