using Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResultModel
{
    public class ResultTimeRestriction
    {
        public string SendTime { get; set; }

        public string To { get; set; }

        public string From { get; set; }

        public static ResultTimeRestriction Create(ResponseTimeRestriction data)
        {
            if (data == null)
                return null;

            return new ResultTimeRestriction()
            {
                SendTime = data.SendTime,
                To = data.To,
                From = data.From
            };
        }
    }
}
