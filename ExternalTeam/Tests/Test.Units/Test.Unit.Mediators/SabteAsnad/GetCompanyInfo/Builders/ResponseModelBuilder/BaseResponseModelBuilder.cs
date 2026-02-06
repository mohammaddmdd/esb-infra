using Mediator.SabtService.GetCompanyInfo.Models;
using Mediator.SabtService.GetCompanyInfo.Models.ResponseModels;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SabteAsnad.GetCompanyInfo.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        #region PrivateFileds

        private static string _successModel = @"{ ""CBIResponse"": { ""accessNo"": ""2676134208292935192"", ""respCode"": 0 }, ""SSAAResponse"": { ""name"": ""سعادت رهايي هماي"", ""accessNo"": ""2676134208292935192"", ""theCICompanyType"": { ""code"": ""009"", ""state"": ""Valid"", ""title"": ""موسسه غير تجاري"" }, ""theReceiveUnit"": { ""code"": ""00901"", ""unitName"": ""اداره ثبت شركت ها و موسسات غيرتجاري تهران"", ""state"": ""Valid"" }, ""finalAcceptanceDate"": ""1400/07/19"" } }";

        #endregion
        public static Response ValidModel { get; }
        public static string StringValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
            StringValidModel = _successModel;
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, _successModel)
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                CBIResponse = new ResponseCBIResponse
                {
                    AccessNo = RandomGenerator.StringMaker.Get(),
                    RespCode = 0,
                    Error = RandomGenerator.StringMaker.Get()
                },
                SSAAResponse = new ResponseSSAAResponse
                {
                    Name = RandomGenerator.StringMaker.Get(),
                    AccessNo = RandomGenerator.StringMaker.GetNumeric(10),
                    TheCICompanyType = new ResponseTheCICompanyType
                    {
                        Code = RandomGenerator.StringMaker.GetNumeric(3),
                        State = RandomGenerator.StringMaker.Get(),
                        Title = RandomGenerator.StringMaker.Get()
                    },
                    TheReceiveUnit = new ResponseTheReceiveUnit
                    {
                        Code = RandomGenerator.StringMaker.GetNumeric(5),
                        UnitName = RandomGenerator.StringMaker.Get(),
                        State = RandomGenerator.StringMaker.Get()
                    },
                    FinalAcceptanceDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")
                }
            };
        }
    }
}
