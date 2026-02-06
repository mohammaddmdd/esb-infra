using Digital.Test.Unit.Infrastructure;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileEvents.Builders.ResultModelBuilder
{
    public class ResultTimeRestrictionTest
    {
        public string SendTime { get; set; }

        public string To { get; set; }

        public string From { get; set; }

        internal static ResultTimeRestrictionTest Create(ResponseTimeRestriction data)
        {
            return new ResultTimeRestrictionTest()
            {
                SendTime = data.SendTime.ToSafeString(),
                To = data.To.ToSafeString(),
                From = data.From.ToSafeString()
            };
        }
    }
}