using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.ReverseChargeBonCardsByAmount
{
    public interface IRequestBody { }

    public class RequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string OrganizationCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<string> CardPANs { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<decimal> Amounts { get; set; }
        public string RoutingAccountNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ReverseChargeType { get; set; }
        public string DestDepositNumber { get; set; }
        public bool HotCard { get; set; }
        public string TransactionId { get; set; }
        public string DeviceIP { get; set; }
        public string TerminalId { get; set; }
        public string TerminalTypeCode { get; set; }

        public async Task<EsbResponse> Validation(RequestModel request, IRequestManager requestManager, ClientModel client)
        {
            double doubleResult = 0;

            if (string.IsNullOrWhiteSpace(request.TransactionId))
                return EsbResponse.Set(true, 1644, null);

            //var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(request.TransactionId, client);
            //if (!isSuccess)
            //    return EsbResponse.Set(true, rsCode, null);

            if (!request.CardPANs.Any() || request.CardPANs.Any(c => string.IsNullOrWhiteSpace(c) || !double.TryParse(c, out doubleResult)))
                return EsbResponse.Set(true, 1675, null);
            else if (!request.Amounts.Any())
                return EsbResponse.Set(true, 1685, null);
            else if (request.CardPANs.Count != request.Amounts.Count)
                return EsbResponse.Set(true, 2130, null);
            else if (request.CardPANs.GroupBy(c => c).Any(c => c.Count() > 1))
                return EsbResponse.Set(true, 2137, null);
            else if (request.Amounts.Any(a => a <= 0 || a != Math.Floor(a)))
            {
                List<string> cardPans = new List<string>();
                var wrongAmountIndexes = request.Amounts.Select((a, i) => new { amount = a, index = i }).Where(a => a.amount <= 0 || a.amount != Math.Floor(a.amount)).ToList();
                wrongAmountIndexes.ForEach(a => cardPans.Add(request.CardPANs[a.index]));
                string invalidAmounts = string.Join(",", cardPans);
                return EsbResponse.Set(true, 2138, invalidAmounts);
            }
            else if (request.ReverseChargeType != 1 && request.ReverseChargeType != 2)
                return EsbResponse.Set(true, 2131, null);

            else if (string.IsNullOrWhiteSpace(request.RoutingAccountNumber))
                return EsbResponse.Set(true, 1187, null);
            return EsbResponse.Set(false, int.MinValue, null);
        }

    }
    public struct EsbResponse
    {
        public bool IsBadRequest { get; set; }
        public int RsCode { get; set; }
        public string InvalidAmount { get; set; }
        public static EsbResponse Set(bool isBadRequest, int rsCode, string invalidAmount)
        {
            return new EsbResponse()
            {
                IsBadRequest = isBadRequest,
                RsCode = rsCode,
                InvalidAmount = invalidAmount
            };
        }
    }
}
