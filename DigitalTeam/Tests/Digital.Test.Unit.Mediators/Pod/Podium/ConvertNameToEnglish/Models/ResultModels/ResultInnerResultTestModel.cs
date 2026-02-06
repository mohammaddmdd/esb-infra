using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResultModels
{
    public class ResultInnerResultTest
    {
        public bool? PaidCall { get; set; }

        public string MessageAi { get; set; }

        public string Tracker { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Prefix { get; set; }

        public string Postfix { get; set; }

        public static ResultInnerResultTest Create(ResponseInnerResultTest data)
        {
            if (data == null)
                return null;

            return new ResultInnerResultTest()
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
