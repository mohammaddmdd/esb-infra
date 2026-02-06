using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResultModels
{
    public class ResultTimeRestriction
    {
        public string SendTime { get; set; }

        public string To { get; set; }

        public string From { get; set; }

        internal static ResultTimeRestriction Create(ResponseTimeRestriction data)
        {
            if (data == null)
                return null;

            return new ResultTimeRestriction()
            {
                SendTime = data.SendTime.ToSafeString(),
                To = data.To.ToSafeString(),
                From = data.From.ToSafeString()
            };
        }
    }
}
