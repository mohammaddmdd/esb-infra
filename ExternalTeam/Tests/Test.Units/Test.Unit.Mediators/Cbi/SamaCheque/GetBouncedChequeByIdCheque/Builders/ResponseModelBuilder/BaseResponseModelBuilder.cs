using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequeByIdCheque.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static string StringValidModel { get; }
        public static string StringFailedModel { get; }
        public static string MoreThanOneErrorModel { get; }

        static BaseResponseModelBuilder()
        {
            StringValidModel = BuildStringSuccessfulModel();
            StringFailedModel = BuildStringUnSuccessfulModel();
            MoreThanOneErrorModel = BuildMoreThanOneErrorModel();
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

        public static TheoryData<InputTest> MultiErrorsModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.OperationFailedProblem.ToSafeInt() }, MoreThanOneErrorModel)
                };

                return theoryData;
            }
        }

        private static string BuildStringUnSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <GetBouncedChequeByIdChequeResponse xmlns=""http://tempuri.org/"">
                         <GetBouncedChequeByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                             <a:ErrorList>
                             <a:Error>
                             <a:ErrorCode>chq451</a:ErrorCode>
                             <a:Field/>
                             </a:Error>
                             </a:ErrorList>
                         <a:IsValid>false</a:IsValid>
                         <a:RequestDateTime>2021-12-25T12:45:44.7336212+03:30</a:RequestDateTime>
                         <a:RequestInfo>9151711128</a:RequestInfo>
                         <a:Cheque>
                         <a:Amount>0</a:Amount>
                         <a:BankCode>0</a:BankCode>
                         <a:BouncedAmount>0</a:BouncedAmount>
                         <a:BouncedDate i:nil=""true""/>
                         <a:BouncedReason i:nil=""true"" xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays""/>
                         <a:BranchBounced i:nil=""true""/>
                         <a:BranchOrigin i:nil=""true""/>
                         <a:ChannelKind>0</a:ChannelKind>
                         <a:CurrencyCode i:nil=""true""/>
                         <a:CurrencyRate>0</a:CurrencyRate>
                         <a:DeadlineDate i:nil=""true""/>
                         <a:IBAN i:nil=""true""/>
                         <a:Serial i:nil=""true""/>
                         <a:LetterDate i:nil=""true""/>
                         <a:LetterNumber i:nil=""true""/>
                         <a:BouncedBranchName i:nil=""true""/>
                         <a:IdCheque>0</a:IdCheque>
                         <a:OriginBranchName i:nil=""true""/>
                         </a:Cheque>
                         <a:Customers/>
                         </GetBouncedChequeByIdChequeResult>
                         </GetBouncedChequeByIdChequeResponse>
                         </s:Body>
                        </s:Envelope>";
        }

        private static string BuildMoreThanOneErrorModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                         <GetBouncedChequeByIdChequeResponse xmlns=""http://tempuri.org/"">
                         <GetBouncedChequeByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                              <a:ErrorList>
                              <a:Error>
                                  <a:ErrorCode>chq451</a:ErrorCode>
                                  <a:Field>IdCheque</a:Field>
                              </a:Error>
                              <a:Error>
                                  <a:ErrorCode>chq402</a:ErrorCode>
                                  <a:Field>NationalId</a:Field>
                              </a:Error>
                             </a:ErrorList>
                         <a:IsValid>false</a:IsValid>
                         <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>
                         <a:RequestInfo>{RandomGenerator.IntegerMaker.Get()}</a:RequestInfo>
                         </GetBouncedChequeByIdChequeResult>
                         </GetBouncedChequeByIdChequeResponse>
                         </s:Body>
                     </s:Envelope>";
        }

        private static string BuildStringSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <s:Body>
                             <GetBouncedChequeByIdChequeResponse xmlns=""http://tempuri.org/"">
                                 <GetBouncedChequeByIdChequeResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                 <a:ErrorList/>
                                 <a:IsValid>true</a:IsValid>
                                 <a:RequestDateTime>2021-12-25T13:36:44.8188827+03:30</a:RequestDateTime>
                                 <a:RequestInfo>{RandomGenerator.IntegerMaker.Get()}</a:RequestInfo>
                                 <a:Cheque>
                                 <a:Amount>{RandomGenerator.DecimalMaker.Get()}</a:Amount>
                                 <a:BankCode>{RandomGenerator.IntegerMaker.Get(0,200)}</a:BankCode>
                                 <a:BouncedAmount>{RandomGenerator.DecimalMaker.Get()}</a:BouncedAmount>
                                 <a:BouncedDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:BouncedDate>
                                 <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                 <b:int>{RandomGenerator.IntegerMaker.Get(9, 500)}</b:int>
                                 </a:BouncedReason>
                                 <a:BranchBounced>{RandomGenerator.IntegerMaker.Get(100, 9000)}</a:BranchBounced>
                                 <a:BranchOrigin>{RandomGenerator.IntegerMaker.Get(100, 9000)}</a:BranchOrigin>
                                 <a:ChannelKind>{RandomGenerator.IntegerMaker.Get(1, 20)}</a:ChannelKind>
                                 <a:CurrencyCode>{RandomGenerator.StringMaker.Get()}</a:CurrencyCode>
                                 <a:CurrencyRate>{RandomGenerator.DecimalMaker.Get()}</a:CurrencyRate>
                                 <a:DeadlineDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:DeadlineDate>
                                 <a:IBAN>IR{RandomGenerator.LongMaker.Get()}</a:IBAN>
                                 <a:Serial>{RandomGenerator.IntegerMaker.Get()}</a:Serial>
                                 <a:LetterDate>{RandomGenerator.StringMaker.Get()}</a:LetterDate>
                                 <a:LetterNumber/>
                                 <a:BouncedBranchName>{Faker.Company.Name()}</a:BouncedBranchName>
                                 <a:IdCheque>{RandomGenerator.LongMaker.Get()}</a:IdCheque>
                                 <a:OriginBranchName>{Faker.Company.Name()}</a:OriginBranchName>
                                 </a:Cheque>
                                 <a:Customers>
                                 <a:CustomerModel>
                                 <a:FirstName>{Faker.Name.First()}</a:FirstName>
                                 <a:LastName>{Faker.Name.Last()}</a:LastName>
                                 <a:NationalId>{RandomGenerator.StringMaker.GetNumeric(10)}</a:NationalId>
                                 <a:PersonType>{RandomGenerator.IntegerMaker.Get(1, 4)}</a:PersonType>
                                 <a:CustomerType>{RandomGenerator.IntegerMaker.Get(1, 5)}</a:CustomerType>
                                 </a:CustomerModel>
                                 <a:CustomerModel>
                                 <a:FirstName>{Faker.Name.First()}</a:FirstName>
                                 <a:LastName>{Faker.Name.Last()}</a:LastName>
                                 <a:NationalId>{RandomGenerator.StringMaker.GetNumeric(10)}</a:NationalId>
                                 <a:PersonType>{RandomGenerator.IntegerMaker.Get(1, 4)}</a:PersonType>
                                 <a:CustomerType>{RandomGenerator.IntegerMaker.Get(1, 5)}</a:CustomerType>
                                 </a:CustomerModel>
                                 </a:Customers>
                                 </GetBouncedChequeByIdChequeResult>
                             </GetBouncedChequeByIdChequeResponse>
                         </s:Body>
                        </s:Envelope>";
        }
    }
}
