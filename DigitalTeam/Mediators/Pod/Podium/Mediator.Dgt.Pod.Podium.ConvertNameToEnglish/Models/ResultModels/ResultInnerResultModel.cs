using Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models.ResultModels
{
    internal class ResultInnerResult
    {
        public bool? PaidCall { get; set; }

        public string MessageAi { get; set; }

        public string Tracker { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Prefix { get; set; }

        public string Postfix { get; set; }

        public static ResultInnerResult Create(ResponseInnerResult data)
        {
            if (data == null)
                return null;

            return new ResultInnerResult()
            {
                PaidCall = data.PaidCall,
                MessageAi = data.MessageAi,
                Tracker = data.Tracker,
                FirstName = data.FirstName,
                LastName = data.LastName,
                Prefix = data.Pishvand,
                Postfix = data.Pasvand
            };
        }
    }
}
