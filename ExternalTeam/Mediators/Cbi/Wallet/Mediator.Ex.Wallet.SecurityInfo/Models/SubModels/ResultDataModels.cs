
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{
    public class ResultData
    {
        public PersonalInformationResult PersonalInformation { get; set; }

        public static ResultData Create(MessageResponse response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                PersonalInformation = PersonalInformationResult.Create(response)
            };
        }
    }
}
