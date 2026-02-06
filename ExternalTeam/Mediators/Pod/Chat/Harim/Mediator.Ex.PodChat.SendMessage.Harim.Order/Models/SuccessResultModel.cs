
namespace Mediator.Ex.PodChat.SendMessage.Harim.Order.Models
{
    public class SuccessResult
    {
        public string MobileNumber { get; set; }

        public string OtpTimeout { get; set; }

        public static SuccessResult Create(GenerateOtpResponse generateOtpResponse)
        {
            if (generateOtpResponse == null || (string.IsNullOrWhiteSpace(generateOtpResponse.MobileNumber) && string.IsNullOrWhiteSpace(generateOtpResponse.OtpTimeout)))
                return null;

            return new SuccessResult
            {
                MobileNumber = generateOtpResponse.MobileNumber,
                OtpTimeout = generateOtpResponse.OtpTimeout,
            };
        }
    }
}
