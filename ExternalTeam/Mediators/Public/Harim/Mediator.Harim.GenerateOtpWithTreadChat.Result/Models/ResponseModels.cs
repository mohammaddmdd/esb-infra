using System;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Result.Models
{
    public class HarimGeneralV2ResponseBase
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
    }
    public class SuccessHarimGeneralV2Response : HarimGeneralV2ResponseBase
    {
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }
    }
    public class UnsuccessHarimGeneralV2Response : HarimGeneralV2ResponseBase
    {
        public static UnsuccessHarimGeneralV2Response Create(SuccessHarimGeneralV2Response response)
        {
            if (response == null)
                return null;
            return new UnsuccessHarimGeneralV2Response
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RsCode = response.RsCode
            };
        }
    }
}
