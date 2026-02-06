using Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models.ResultModels
{
    internal class ResultOtpType
    {
        public string Name { get; set; }

        public long? Type { get; set; }

        public static ResultOtpType Create(ResponseOtpType data)
        {
            if (data == null)
                return null;

            return new ResultOtpType()
            {
               Name  = data.Name,
               Type = data.Value
            };
        }
    }
}
