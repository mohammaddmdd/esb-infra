using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class ResultData
    {
        public long? Trace { get; set; }

        public long? Status { get; set; }

        public string Description { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        public long? TokenRequestorId { get; set; }

        public string CorrelationId { get; set; }

        public string TokenUniqueReference { get; set; }

        public DigitalEnvelopeResult EncProvisioningData { get; set; }

        public List<ActivationMethodResult> ActivationMethods { get; set; }

        public CardInfoMetaDataResult CardInfoMetaData { get; set; }

        public string DataValidUntilTimestamp { get; set; }

        public string NextSessionKey { get; set; }

        public long? Issuer { get; set; }

        public long? CardProduct { get; set; }

        public static SuccessResultData Create(SuccessResponse response)
        {
            if (response?.Result is null)
                return null;

            return new SuccessResultData
            {
                Trace = response.Result.Trace.ToSafeLong(),
                TokenRequestorId = response.Result.TokenRequestorId.ToSafeLong(),
                ActivationMethods = response.Result.ActivationMethods != null && response.Result.ActivationMethods.Any() ? response.Result.ActivationMethods.Select(ActivationMethodResult.Create).ToList() : null,
                CardInfoMetaData = CardInfoMetaDataResult.Create(response.Result.CardInfoMetaData),
                CardProduct = response.Result.CardProduct,
                CorrelationId = response.Result.CorrelationId,
                TokenUniqueReference = response.Result.TokenUniqueReference,
                DataValidUntilTimestamp = response.Result.DataValidUntilTimestamp,
                Issuer = response.Result.Issuer,                
                NextSessionKey = Convert.ToBase64String(response.Result.NextSessionKey.ConvertToBytes()),
                EncProvisioningData = DigitalEnvelopeResult.Create(response.Result.ProvisioningData),
                Status = response.Status,
                Description = response.Description,
            };
        }
    }

    public class UnsuccessResultData : ResultData
    {
        public static UnsuccessResultData Create(long trace, Response response = null) => new() { Trace = trace, Status = response?.Status, Description = response?.Description };
    }
}
