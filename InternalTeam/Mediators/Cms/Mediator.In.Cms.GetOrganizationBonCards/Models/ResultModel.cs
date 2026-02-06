using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Cms.GetOrganizationBonCards.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string CreateSuccess(ResponseModel response, Message message)
        {
            var result = new ResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultData()
                {
                    OrganizationId = response.organizationId,
                    OrganizationName = response.organizationName,
                    Result = new List<CardResult>()
                }
            };

            if (response.bonCards != null && response.bonCards.Any())
            {
                result.ResultData.Result.AddRange(response.bonCards.Select(x => new CardResult()
                {
                    CardHolderFullName = x.cardHolderFullName,
                    CardHolderPersonnelNo = x.cardHolderPersonnelNo,
                    CardPAN = x.cardPAN,
                    CardState = x.cardState.ToString(),
                    IssueDate = x.issueDate,
                    TotalAmount = x.openToBuy,
                    RoutingAccounts = x.RoutingAccountVOS?.RoutingAccountVO?.Select(routingAccount => new RoutingAccount
                    {
                        Description = routingAccount.Desc,
                        AccountNumber = routingAccount.AccountNumber,
                        Amount = routingAccount.OpenToBuy
                    }).ToList()
                }));
            }
            return result.ToJson();
        }

        public static string CreateFailed(Message message, string providerMessage)
        {
            if (string.IsNullOrEmpty(providerMessage))
                return new ResultModel()
                {
                    IsSuccess = false,
                    Message = message.FaMessage,
                    RsCode = message.RsCode,
                }.ToJson();
            else

                return new ResultModel()
                {
                    IsSuccess = false,
                    Message = providerMessage,
                    RsCode = message.RsCode,
                }.ToJson();
        }
    }
}
