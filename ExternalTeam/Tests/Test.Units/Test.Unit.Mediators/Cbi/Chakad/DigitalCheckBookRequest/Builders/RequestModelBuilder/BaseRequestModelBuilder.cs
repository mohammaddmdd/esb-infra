using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels;

namespace Test.Unit.Mediators.Cbi.Chakad.DigitalCheckBookRequest.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                BookRequest = new Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels.BookRequest()
                {
                    AccountOwners = RandomGenerator.ListMaker.GetString(16,2),
                    BankCode = RandomGenerator.StringMaker.Get(2),
                    BranchCode = RandomGenerator.StringMaker.GetNumeric(7),
                    CoreRequestId = RandomGenerator.StringMaker.Get(20),
                    Iban = RandomGenerator.StringMaker.Get(26),
                    PageCount = RandomGenerator.LongMaker.Get(),
                    RequestDateTime = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                    Signers = RandomGenerator.ListMaker.GetString(16,2)
                },
                Sign = new Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels.Sign()
                {
                    Cms = RandomGenerator.StringMaker.Get(),
                    LegalStamp = RandomGenerator.IntegerMaker.Get(1,9),
                    SignDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                    SignerOrganizationShahabId = RandomGenerator.StringMaker.Get(16),
                    SignerShahabId = RandomGenerator.StringMaker.Get(16),
                    SigningStatus = RandomGenerator.IntegerMaker.Get(),
                    TokenType = RandomGenerator.IntegerMaker.Get()
                }
            };
        }
    }
}
