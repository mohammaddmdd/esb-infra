using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models.ResultModels
{
    public class ResultStreamType
    {
        public string Name { get; set; }

        public long? Type { get; set; }

        public static ResultStreamType Create(ResponseStreamType data)
        {
            if (data == null)
                return null;

            return new ResultStreamType()
            {
                Name = data.Name,
                Type = data.Value
            };
        }
    }
}