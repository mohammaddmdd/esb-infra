using Mediator.Ex.Adonis.InsertUpdateTerminal.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Public.Adonis.Builders.RequestModelBuilder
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
                    InputTest.Set(new []{ RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };
                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                SerialNumber = RandomGenerator.StringMaker.Get(),
                TerminalGroup = RandomGenerator.StringMaker.Get(),
                TerminalModel = RandomGenerator.StringMaker.Get(),
                AtmAddress = RandomGenerator.StringMaker.Get(),
                IsActive = RandomGenerator.BoolMaker.Get(),
                OfficeHours = RandomGenerator.BoolMaker.Get(),
                BranchFirstATM = RandomGenerator.BoolMaker.Get(),
                Region = RandomGenerator.StringMaker.Get(),
                Longitude = RandomGenerator.DecimalMaker.Get(),
                Latitude = RandomGenerator.DecimalMaker.Get(),
                InstallationDate = RandomGenerator.DateTimeMaker.GetMiladi().ToString("yyyy-MM-dd HH:MM:ss"),
                RelocationDateTime = RandomGenerator.DateTimeMaker.GetMiladi().ToString("yyyy-MM-dd HH:MM:ss")
            };
        }
    }
}
