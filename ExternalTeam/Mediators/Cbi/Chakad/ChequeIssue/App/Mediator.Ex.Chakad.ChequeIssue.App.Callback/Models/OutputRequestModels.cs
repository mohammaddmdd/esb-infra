using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;

namespace Mediator.Ex.Chakad.ChequeIssue.App.Callback.Models;

public class OutputRequest : QueueResponseMessageModel
{
    public static OutputRequest Create(string trackingCode, string idCode, string signature, string signDate)
    {
        return new OutputRequest
        {
            Body = BodyOutputRequest.Create(trackingCode, idCode, signature, signDate)
        };
    }
}

public class BodyOutputRequest
{
    public string Signature { get; set; }

    public string TrackingCode { get; set; }

    public string IdCode { get; set; }

    public string SignDate { get; set; }

    public static BodyOutputRequest Create(string trackingCode, string idCode, string signature, string signDate)
    {
        return new BodyOutputRequest
        {
            TrackingCode = trackingCode,
            Signature = signature,
            IdCode = idCode,
            SignDate = signDate
        };
    }

    public class ChakadOutputRequest
    {
        public string Kind { get; set; }

        public string Body { get; set; }

        public static ChakadOutputRequest Create(object body, string kind)
        {
            if (body == null || string.IsNullOrWhiteSpace(kind))
                return null;

            return new ChakadOutputRequest
            {
                Kind = kind,
                Body = body.ToJson()
            };
        }
    }
}