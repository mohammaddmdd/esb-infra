using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models;
using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetUserProfile.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidSuccessfulModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidSuccessfulModel = BuildSuccessfulModel();
        }

        private static Response BuildSuccessfulModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(0),
                Count = 0,
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseCustomerProfile()
                {
                    CellphoneNumber = RandomGenerator.StringMaker.Get(),
                    CellphoneNumberUnverified = RandomGenerator.StringMaker.Get(),
                    ClientMetadata = RandomGenerator.StringMaker.Get(),
                    CustomerGroupType = RandomGenerator.StringMaker.Get(),
                    FirstName = RandomGenerator.StringMaker.Get(),
                    Email = RandomGenerator.StringMaker.Get(),
                    EmailUnverified = RandomGenerator.StringMaker.Get(),
                    Gender = RandomGenerator.StringMaker.Get(),
                    LastName = RandomGenerator.StringMaker.Get(),
                    Name = RandomGenerator.StringMaker.Get(),
                    NationalCode = RandomGenerator.StringMaker.Get(),
                    NationalCodeVerified = RandomGenerator.StringMaker.Get(),
                    PasargadCustomerNumber = RandomGenerator.StringMaker.Get(),
                    PhoneNumber = RandomGenerator.StringMaker.Get(),
                    ProfileImage = RandomGenerator.StringMaker.Get(),
                    RegisteredInSayyah = RandomGenerator.BoolMaker.Get(),
                    ShahabCode = RandomGenerator.StringMaker.Get(),
                    Sheba = RandomGenerator.StringMaker.Get(),
                    SsoId = RandomGenerator.StringMaker.Get(),
                    SsoIssuerCode = RandomGenerator.LongMaker.Get(),
                    UserId = RandomGenerator.LongMaker.Get(),
                    Username = RandomGenerator.StringMaker.Get(),
                    FinancialLevelSrv = new ResponseFinancialLevelSrv()
                    {
                        Level = RandomGenerator.StringMaker.Get(),
                        LevelName = RandomGenerator.StringMaker.Get(),
                        Value = RandomGenerator.LongMaker.Get()
                    }
                }
            };
        }

        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(0),
                Count = 0,
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseCustomerProfile()
                {
                    CellphoneNumber = null,
                    CellphoneNumberUnverified = null,
                    ClientMetadata = null,
                    CustomerGroupType = null,
                    FirstName = null,
                    Email = null,
                    EmailUnverified = null,
                    Gender = null,
                    LastName = null,
                    Name = null,
                    NationalCode = null,
                    NationalCodeVerified = null,
                    PasargadCustomerNumber = null,
                    PhoneNumber = null,
                    ProfileImage = null,
                    RegisteredInSayyah = null,
                    ShahabCode = null,
                    Sheba = null,
                    SsoId = null,
                    SsoIssuerCode = null,
                    UserId = null,
                    Username = null,
                    FinancialLevelSrv = new ResponseFinancialLevelSrv()
                    {
                        Level = null,
                        LevelName = null,
                        Value = null
                    }
                }
            };
        }
    }
}