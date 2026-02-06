using Mediator.In.Bi.GetPersonnelInfo.Input.Models.UsersIdentityModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.GetPersonnelInfo.Input.Models.GetPersonnelInfoModels
{
    public class GetPersonnelInfoInput
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string NationalCode { get; set; }

        public string EmployeeName { get; set; }

        public string PersonnelCode { get; set; }

        public string WorkingStatusName { get; set; }

        public string JobName { get; set; }

        public string DepartmentCode { get; set; }

        public static GetPersonnelInfoInput Create(UsersIdentityResultData usersIdentityResultData)
        {
            if (usersIdentityResultData == null)
                return null;

            return new GetPersonnelInfoInput()
            {
                NationalCode = usersIdentityResultData.NationalCode
            };
        }
    }
}