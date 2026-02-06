using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models;
using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResultModels;
namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetUserProfile.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response)
        {
            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = new ResultCustomerProfile()
                {
                    FirstName = response.Result.FirstName,
                    LastName = response.Result.LastName,
                    Name = response.Result.Name,
                    Email = response.Result.Email,
                    EmailUnverified = response.Result.EmailUnverified,
                    PhoneNumber = response.Result.PhoneNumber,
                    NationalCodeVerified = response.Result.NationalCodeVerified,
                    NationalCode = response.Result.NationalCode,
                    Gender = response.Result.Gender,
                    ProfileImage = response.Result.ProfileImage,
                    CellphoneNumber = response.Result.CellphoneNumber,
                    CellphoneNumberUnverified = response.Result.CellphoneNumberUnverified,
                    UserId = response.Result.UserId,
                    Iban = response.Result.Sheba,
                    Username = response.Result.Username,
                    ClientMetadata = response.Result.ClientMetadata,
                    SsoId = response.Result.SsoId,
                    SsoIssuerCode = response.Result.SsoIssuerCode,
                    FinancialLevel = Create(response.Result.FinancialLevelSrv),
                    PasargadCustomerNumber = response.Result.PasargadCustomerNumber,
                    CustomerGroupType = response.Result.CustomerGroupType,
                    ShahabCode = response.Result.ShahabCode,
                    RegisteredInSayyah = response.Result.RegisteredInSayyah
                }
            };
        }
        private static ResultFinancialLevel Create(ResponseFinancialLevelSrv data)
        {
            return new ResultFinancialLevel
            {
                Level = data.Level,
                LevelName = data.LevelName,
                Value = data.Value
            };
        }
    }
}
