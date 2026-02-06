using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Shares;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static string StringValidModel { get; }

        public static string StringFailedModel { get; }

        public static string StringFailedModelMultiError { get; }

        static BaseResponseModelBuilder()
        {
            StringValidModel = BuildStringSuccessfulModel();
            StringFailedModel = BuildStringUnSuccessfulModel();
            StringFailedModelMultiError = BuildStringUnSuccessfulModelMultiError();
        }

        public static TheoryData<InputTest> StringSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, StringValidModel)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringUnSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.ChequeNotFound.ToSafeInt() }, StringFailedModel)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringUnSuccessfulModelMultiError
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { 1651 }, StringFailedModelMultiError),
                };

                return theoryData;
            }
        }

        private static string BuildStringSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetMinimumChequeInfoByIdChequeResponse xmlns=""http://tempuri.org/"">
            <GetMinimumChequeInfoByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <a:ErrorList/>
                <a:IsValid>true</a:IsValid>
                <a:RequestDateTime>{RandomGenerator.DateTimeMaker.GetMiladi().ToString("yyyy-MM-ddThh:mm:ss.ffffff")}</a:RequestDateTime>
                <a:RequestInfo>{RandomGenerator.StringMaker.GetNumeric(8)}</a:RequestInfo>
                <a:Cheque>
                    <a:Amount>{RandomGenerator.StringMaker.GetNumeric(11)}</a:Amount>
                    <a:BankCode>{RandomGenerator.StringMaker.GetNumeric(2)}</a:BankCode>
                    <a:BouncedAmount>{RandomGenerator.StringMaker.GetNumeric(11)}</a:BouncedAmount>
                    <a:BouncedDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd")}</a:BouncedDate>
                    
<a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                        <b:int>402</b:int>
                    </a:BouncedReason>
                    <a:BranchBounced>{RandomGenerator.IntegerMaker.Get(13000, 14000)}</a:BranchBounced>
                    <a:BranchOrigin>{RandomGenerator.IntegerMaker.Get(13000, 14000)}</a:BranchOrigin>
                    <a:ChannelKind>{RandomGenerator.IntegerMaker.Get(1, 9)}</a:ChannelKind>
                    <a:CurrencyCode>{Faker.Currency.Name()}</a:CurrencyCode>
                    <a:CurrencyRate>{RandomGenerator.IntegerMaker.Get(1, 9)}</a:CurrencyRate>
                    <a:DeadlineDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd")}</a:DeadlineDate>
                    <a:IBAN>IR{RandomGenerator.StringMaker.GetNumeric(24)}</a:IBAN>
                    <a:Serial>{RandomGenerator.StringMaker.GetNumeric(10)}</a:Serial>
                    <a:LetterDate>0</a:LetterDate>
                    <a:LetterNumber/>
                    <a:BouncedBranchName>{Faker.Address.StreetAddress()}</a:BouncedBranchName>
                    <a:IdCheque>{RandomGenerator.IntegerMaker.Get(100, 999)}</a:IdCheque>
                    <a:OriginBranchName>{Faker.Address.StreetAddress()}</a:OriginBranchName>
                </a:Cheque>
                <a:ClearDate/>
                <a:IsCleared>{(Faker.Boolean.Random()).ToString().ToLower()}</a:IsCleared>
            </GetMinimumChequeInfoByIdChequeResult>
        </GetMinimumChequeInfoByIdChequeResponse>
    </s:Body>
</s:Envelope>";
        }

        private static string BuildStringUnSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetMinimumChequeInfoByIdChequeResponse xmlns=""http://tempuri.org/"">
            <GetMinimumChequeInfoByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <a:ErrorList>
                    <a:Error>
                        <a:ErrorCode>{MediatorConstTest.Chq451}</a:ErrorCode>
                        <a:Field/>
                    </a:Error>
                </a:ErrorList>
                <a:IsValid>{MediatorConstTest.False}</a:IsValid>
                <a:RequestDateTime>{RandomGenerator.DateTimeMaker.GetMiladi().ToString("yyyy-MM-dd")}</a:RequestDateTime>
                <a:RequestInfo>{RandomGenerator.StringMaker.GetNumeric(6)}</a:RequestInfo>
                <a:Cheque i:nil=""true""/>
                <a:ClearDate i:nil=""true""/>
                <a:IsCleared>{(Faker.Boolean.Random()).ToString().ToLower()}</a:IsCleared>
            </GetMinimumChequeInfoByIdChequeResult>
        </GetMinimumChequeInfoByIdChequeResponse>
    </s:Body>
</s:Envelope>";
        }

        private static string BuildStringUnSuccessfulModelMultiError()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetMinimumChequeInfoByIdChequeResponse xmlns=""http://tempuri.org/"">
            <GetMinimumChequeInfoByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <a:ErrorList>
                    <a:Error>
                        <a:ErrorCode>{MediatorConstTest.Chq451}</a:ErrorCode>
                        <a:Field/>
                    </a:Error>
                    <a:Error>
                        <a:ErrorCode>{MediatorConstTest.Cdr109}</a:ErrorCode>
                        <a:Field/>
                    </a:Error>
                </a:ErrorList>
                <a:IsValid>{MediatorConstTest.False}</a:IsValid>
                <a:RequestDateTime>{RandomGenerator.DateTimeMaker.GetMiladi().ToString("yyyy-MM-dd")}</a:RequestDateTime>
                <a:RequestInfo>{RandomGenerator.StringMaker.GetNumeric(6)}</a:RequestInfo>
                <a:Cheque i:nil=""true""/>
                <a:ClearDate i:nil=""true""/>
                <a:IsCleared>{(Faker.Boolean.Random()).ToString().ToLower()}</a:IsCleared>
            </GetMinimumChequeInfoByIdChequeResult>
        </GetMinimumChequeInfoByIdChequeResponse>
    </s:Body>
</s:Envelope>";
        }
    }
}
