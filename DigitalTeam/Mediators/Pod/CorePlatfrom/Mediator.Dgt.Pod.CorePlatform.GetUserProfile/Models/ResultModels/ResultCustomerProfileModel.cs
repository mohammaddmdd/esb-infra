using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResponseModels;
namespace Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResultModels
{
    public class ResultCustomerProfile
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string EmailUnverified { get; set; }

        public string PhoneNumber { get; set; }

        public string NationalCodeVerified { get; set; }

        public string NationalCode { get; set; }

        public string Gender { get; set; }

        public string ProfileImage { get; set; }

        public string CellphoneNumber { get; set; } 

        public string CellphoneNumberUnverified { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string Username { get; set; }

        public string ClientMetadata { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public ResultFinancialLevel FinancialLevel { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string CustomerGroupType { get; set; }

        public string ShahabCode { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        internal static ResultCustomerProfile Create(ResponseCustomerProfile data)
        {
            if (data == null)
                return null;

            return new ResultCustomerProfile()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                Name = data.Name,
                Email = data.Email,
                EmailUnverified=data.EmailUnverified,
                PhoneNumber = data.PhoneNumber,
                NationalCodeVerified = data.NationalCodeVerified,
                NationalCode = data.NationalCode,
                Gender = data.Gender,
                ProfileImage = data.ProfileImage,
                CellphoneNumber = data.CellphoneNumber,
                CellphoneNumberUnverified = data.CellphoneNumberUnverified,
                UserId = data.UserId,
                Iban = data.Sheba,
                Username = data.Username,
                ClientMetadata = data.ClientMetadata,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                FinancialLevel = ResultFinancialLevel.Create(data.FinancialLevelSrv),
                PasargadCustomerNumber = data.PasargadCustomerNumber,
                CustomerGroupType = data.CustomerGroupType,
                ShahabCode = data.ShahabCode,
                RegisteredInSayyah = data.RegisteredInSayyah
            };
        }
    }
}
