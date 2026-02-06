using Mediator.Dgt.Pod.SSO.ResetUserPassword.Models.ResultModels;

namespace Mediator.Dgt.Pod.SSO.ResetUserPassword.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public ResultResetPasswordInfo ResetPasswordInfo { get; set; }

        public static ResultData Create(Response data, string referenceNumber)
        {
            if (data == null && referenceNumber == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = referenceNumber,
                ResetPasswordInfo = ResultResetPasswordInfo.Create(data)
            };
        }
    }
}