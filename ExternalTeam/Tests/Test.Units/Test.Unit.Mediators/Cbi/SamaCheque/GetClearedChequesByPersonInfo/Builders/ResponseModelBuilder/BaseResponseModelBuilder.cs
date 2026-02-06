using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequesByPersonInfo.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static string ValidModel { get; }
        public static string TotalValidModel { get; }
        public static string FailedModel { get; }
        public static string MoreThanOneErrorModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessfulModel();
            TotalValidModel = BuildTotalSuccessfulModel();
            FailedModel = BuildUnSuccessfulModel();
            MoreThanOneErrorModel = BuildMoreThanOneErrorModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> TotalSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, TotalValidModel)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidNationalCode.ToSafeInt() }, FailedModel)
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

        private static string BuildTotalSuccessfulModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetClearedChequesByPersonInfoResponse xmlns=""http://tempuri.org/"">
                                <GetClearedChequesByPersonInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:ErrorList/>
                                    <a:IsValid>true</a:IsValid>
                                    <a:RequestDateTime>2021-12-26T11:01:08.2276955+03:30</a:RequestDateTime>
                                    <a:RequestInfo>{RandomGenerator.StringMaker.Get()}</a:RequestInfo>
                                    <a:Cheques>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>{RandomGenerator.DecimalMaker.Get()}</a:Amount>
                                            <a:BankCode>{RandomGenerator.IntegerMaker.Get()}</a:BankCode>
                                            <a:BouncedAmount>{RandomGenerator.DecimalMaker.Get()}</a:BouncedAmount>
                                            <a:BouncedDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>{RandomGenerator.IntegerMaker.Get(9,500)}</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>{RandomGenerator.IntegerMaker.Get(100, 9000)}</a:BranchBounced>
                                            <a:BranchOrigin>{RandomGenerator.IntegerMaker.Get(100, 9000)}</a:BranchOrigin>
                                            <a:ChannelKind>{RandomGenerator.IntegerMaker.Get(1, 20)}</a:ChannelKind>
                                            <a:CurrencyCode>{RandomGenerator.StringMaker.Get()}</a:CurrencyCode>
                                            <a:CurrencyRate>{RandomGenerator.DecimalMaker.Get()}</a:CurrencyRate>
                                            <a:DeadlineDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:DeadlineDate>
                                            <a:IBAN>IR{RandomGenerator.LongMaker.Get()}</a:IBAN>
                                            <a:Serial>{RandomGenerator.IntegerMaker.Get()}</a:Serial>
                                            <a:BouncedBranchName>{Faker.Company.Name()}</a:BouncedBranchName>
                                            <a:CustomerType>{RandomGenerator.IntegerMaker.Get(1,5)}</a:CustomerType>
                                            <a:IdCheque>{RandomGenerator.LongMaker.Get()}</a:IdCheque>
                                            <a:OriginBranchName>{Faker.Company.Name()}</a:OriginBranchName>
                                            <a:ClearedBank>{RandomGenerator.IntegerMaker.Get()}</a:ClearedBank>
                                            <a:ClearedBranch>{RandomGenerator.IntegerMaker.Get()}</a:ClearedBranch>
                                            <a:ClearedBranchName>{Faker.Company.Name()}</a:ClearedBranchName>
                                            <a:ClearedDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:ClearedDate>
                                            <a:ClearedType>{RandomGenerator.IntegerMaker.Get()}</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>{RandomGenerator.DecimalMaker.Get()}</a:Amount>
                                            <a:BankCode>{RandomGenerator.IntegerMaker.Get()}</a:BankCode>
                                            <a:BouncedAmount>{RandomGenerator.LongMaker.Get()}</a:BouncedAmount>
                                            <a:BouncedDate>{RandomGenerator.StringMaker.Get()}</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>{RandomGenerator.IntegerMaker.Get()}</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>{RandomGenerator.StringMaker.Get()}</a:BranchBounced>
                                            <a:BranchOrigin>{RandomGenerator.StringMaker.Get()}</a:BranchOrigin>
                                            <a:ChannelKind>{RandomGenerator.IntegerMaker.Get()}</a:ChannelKind>
                                            <a:CurrencyCode>{RandomGenerator.StringMaker.Get()}</a:CurrencyCode>
                                            <a:CurrencyRate>{RandomGenerator.DecimalMaker.Get()}</a:CurrencyRate>
                                            <a:DeadlineDate>{RandomGenerator.StringMaker.Get()}</a:DeadlineDate>
                                            <a:IBAN>{RandomGenerator.StringMaker.Get()}</a:IBAN>
                                            <a:Serial>{RandomGenerator.StringMaker.Get()}</a:Serial>
                                            <a:BouncedBranchName>{RandomGenerator.StringMaker.Get()}</a:BouncedBranchName>
                                            <a:CustomerType>{RandomGenerator.IntegerMaker.Get()}</a:CustomerType>
                                            <a:IdCheque>{RandomGenerator.LongMaker.Get()}</a:IdCheque>
                                            <a:OriginBranchName>{RandomGenerator.StringMaker.Get()}</a:OriginBranchName>
                                            <a:ClearedBank>{RandomGenerator.IntegerMaker.Get()}</a:ClearedBank>
                                            <a:ClearedBranch>{RandomGenerator.StringMaker.Get()}</a:ClearedBranch>
                                            <a:ClearedBranchName>{RandomGenerator.StringMaker.Get()}</a:ClearedBranchName>
                                            <a:ClearedDate>{RandomGenerator.StringMaker.Get()}</a:ClearedDate>
                                            <a:ClearedType>{RandomGenerator.IntegerMaker.Get()}</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                    </a:Cheques>
                                    <a:Person>
                                        <a:FirstName>{Faker.Name.First()}</a:FirstName>
                                        <a:LastName>{Faker.Name.Last()}</a:LastName>
                                        <a:NationalId>{RandomGenerator.StringMaker.Get(10)}</a:NationalId>
                                        <a:PersonType>{RandomGenerator.IntegerMaker.Get(1, 4)}</a:PersonType>
                                    </a:Person>
                                </GetClearedChequesByPersonInfoResult>
                            </GetClearedChequesByPersonInfoResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildSuccessfulModel()
        {
            return @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetClearedChequesByPersonInfoResponse xmlns=""http://tempuri.org/"">
                                <GetClearedChequesByPersonInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:ErrorList/>
                                    <a:IsValid>true</a:IsValid>
                                    <a:RequestDateTime>2021-12-26T11:01:08.2276955+03:30</a:RequestDateTime>
                                    <a:RequestInfo>9151711128</a:RequestInfo>
                                    <a:Cheques>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000000</a:BouncedAmount>
                                            <a:BouncedDate>14000609</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02035</a:BranchBounced>
                                            <a:BranchOrigin>02035</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000601</a:DeadlineDate>
                                            <a:IBAN>IR280570020302000113118001</a:IBAN>
                                            <a:Serial>0020315054      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58664</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02035</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:ClearedBranchName>
                                            <a:ClearedDate>14000610</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000514</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000514</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>1400555019      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58224</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02035</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:ClearedBranchName>
                                            <a:ClearedDate>14000717</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02035</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017565      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45689</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02035</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>11657</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>11657</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02035</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0020311657      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44845</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>11656</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>11656</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>406</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02035</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0020311656      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44847</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000124</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000124</a:DeadlineDate>
                                            <a:IBAN>IR650570020142500101117001</a:IBAN>
                                            <a:Serial>0000203918      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>1</a:CustomerType>
                                            <a:IdCheque>58377</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000524</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>2</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>2</a:BouncedAmount>
                                            <a:BouncedDate>14000218</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02035</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000218</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0020311648      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45032</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000512</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000514</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000514</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>1400555000      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58208</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000515</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>15000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>14991000</a:BouncedAmount>
                                            <a:BouncedDate>14000514</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000514</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>1400555008      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58218</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000515</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000424</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000424</a:DeadlineDate>
                                            <a:IBAN>IR650570020142500101117001</a:IBAN>
                                            <a:Serial>0000203916      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>1</a:CustomerType>
                                            <a:IdCheque>58375</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000524</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>90000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>90000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110035      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58200</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110038      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58201</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110045      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58202</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>15000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>14993000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110044      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58203</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>15000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>14991000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110047      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58204</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110025      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58175</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>8000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>8000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110028      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58180</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>15000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>14991000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110029      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58181</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>15000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>14991000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110030      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58182</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>15000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>14992000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110032      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58183</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110031      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58184</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110026      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58179</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110034      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58191</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110027      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58164</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000514</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000513</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000513</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0005110024      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58170</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000513</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013587      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45656</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000330</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000330</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013579      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45636</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000331</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000330</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000330</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013580      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45637</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000331</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000421</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000421</a:DeadlineDate>
                                            <a:IBAN>IR650570020142500101117001</a:IBAN>
                                            <a:Serial>0000202702      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>1</a:CustomerType>
                                            <a:IdCheque>47049</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000421</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000422</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000422</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0000881404      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>47090</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000423</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>1</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000319</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017548      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45472</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000331</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000331</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013594      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45625</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000331</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000331</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013567      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45629</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0002029046      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45468</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0002029047      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45469</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013586      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45655</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>3000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>3000007</a:BouncedAmount>
                                            <a:BouncedDate>14000319</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000317</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017523      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45328</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0002029043      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45442</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0002029045      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45443</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000323</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017546      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45461</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017547      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45447</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000323</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000323</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017530      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45448</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000323</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013167      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44870</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1</a:BouncedAmount>
                                            <a:BouncedDate>14000317</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000317</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013553      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45184</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000325</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1</a:BouncedAmount>
                                            <a:BouncedDate>14000318</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>406</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000318</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013572      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45194</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1</a:BouncedAmount>
                                            <a:BouncedDate>14000318</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000318</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013573      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45195</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1</a:BouncedAmount>
                                            <a:BouncedDate>14000317</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000317</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013557      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45185</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1</a:BouncedAmount>
                                            <a:BouncedDate>14000318</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000318</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013575      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45199</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000324</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>20000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>20000</a:BouncedAmount>
                                            <a:BouncedDate>14000205</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                                <b:int>407</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000204</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017459      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44897</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000323</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013158      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44858</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013161      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44861</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0002029019      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44864</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000313</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013165      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44868</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013166      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44869</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013162      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44865</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>2000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1999907</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013163      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44866</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013164      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44867</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000311</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000311</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013144      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44837</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000311</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>406</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013155      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44844</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013169      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44872</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000312</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0020210026      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45709</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000414</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000405</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013601      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45816</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000511</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000408</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000408</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013609      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>46726</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000513</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000408</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000408</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013615      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>58026</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000511</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000000</a:BouncedAmount>
                                            <a:BouncedDate>14000405</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000405</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013600      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>57061</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000513</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000312</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000312</a:DeadlineDate>
                                            <a:IBAN>IR030570020102000101115001</a:IBAN>
                                            <a:Serial>0002029008      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>44849</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02017</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - مرکزی</a:ClearedBranchName>
                                            <a:ClearedDate>14000313</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9</a:BouncedAmount>
                                            <a:BouncedDate>14000319</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000319</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0008000020      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45240</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000703</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000402</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02017</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000402</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0020210029      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45714</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000403</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02035</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017567      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45691</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017572      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45694</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000402</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000402</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0020210027      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45712</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000403</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000502</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000502</a:DeadlineDate>
                                            <a:IBAN>IR650570020142500101117001</a:IBAN>
                                            <a:Serial>0000900208      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>1</a:CustomerType>
                                            <a:IdCheque>57995</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000502</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000904</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000904</a:DeadlineDate>
                                            <a:IBAN>IR390570020102000101116002</a:IBAN>
                                            <a:Serial>0014005500      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>1</a:CustomerType>
                                            <a:IdCheque>95548</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000905</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>991000</a:BouncedAmount>
                                            <a:BouncedDate>14000804</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000804</a:DeadlineDate>
                                            <a:IBAN>IR390570020102000101116002</a:IBAN>
                                            <a:Serial>0000055902      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>1</a:CustomerType>
                                            <a:IdCheque>85201</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000805</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0020210022      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45700</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013581      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45646</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>5</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013582      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45649</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013585      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45653</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000007</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>405</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017568      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45692</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>9000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>9000000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017569      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45693</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>1000</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>1000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013583      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45651</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>900</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>900</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>404</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR190570020102000011639003</a:IBAN>
                                            <a:Serial>0010013584      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45652</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000402</a:ClearedDate>
                                            <a:ClearedType>1</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                        <a:ClearedChequeCustomerModel>
                                            <a:Amount>7000007</a:Amount>
                                            <a:BankCode>57</a:BankCode>
                                            <a:BouncedAmount>7000000</a:BouncedAmount>
                                            <a:BouncedDate>14000401</a:BouncedDate>
                                            <a:BouncedReason xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                                <b:int>402</b:int>
                                            </a:BouncedReason>
                                            <a:BranchBounced>02026</a:BranchBounced>
                                            <a:BranchOrigin>02017</a:BranchOrigin>
                                            <a:ChannelKind>2</a:ChannelKind>
                                            <a:CurrencyCode>IRR</a:CurrencyCode>
                                            <a:CurrencyRate>1</a:CurrencyRate>
                                            <a:DeadlineDate>14000401</a:DeadlineDate>
                                            <a:IBAN>IR370570020102000101114001</a:IBAN>
                                            <a:Serial>0010017573      </a:Serial>
                                            <a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
                                            <a:CustomerType>2</a:CustomerType>
                                            <a:IdCheque>45695</a:IdCheque>
                                            <a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
                                            <a:ClearedBank>57</a:ClearedBank>
                                            <a:ClearedBranch>02026</a:ClearedBranch>
                                            <a:ClearedBranchName>بانک پاسارگاد - بلوار خوردین</a:ClearedBranchName>
                                            <a:ClearedDate>14000401</a:ClearedDate>
                                            <a:ClearedType>2</a:ClearedType>
                                        </a:ClearedChequeCustomerModel>
                                    </a:Cheques>
                                    <a:Person>
                                        <a:FirstName>زمان</a:FirstName>
                                        <a:LastName>احمدي</a:LastName>
                                        <a:NationalId>5399896011</a:NationalId>
                                        <a:PersonType>1</a:PersonType>
                                    </a:Person>
                                </GetClearedChequesByPersonInfoResult>
                            </GetClearedChequesByPersonInfoResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildUnSuccessfulModel()
        {
            return @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetClearedChequesByPersonInfoResponse xmlns=""http://tempuri.org/"">
                                <GetClearedChequesByPersonInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:ErrorList>
                                        <a:Error>
                                            <a:ErrorCode>chq402</a:ErrorCode>
                                            <a:Field/>
                                        </a:Error>
                                    </a:ErrorList>
                                    <a:IsValid>false</a:IsValid>
                                    <a:RequestDateTime>2021-12-26T11:20:59.275425+03:30</a:RequestDateTime>
                                    <a:RequestInfo>9151711128</a:RequestInfo>
                                    <a:Cheques/>
                                    <a:Person>
                                        <a:FirstName i:nil=""true""/>
                                        <a:LastName i:nil=""true""/>
                                        <a:NationalId i:nil=""true""/>
                                        <a:PersonType>0</a:PersonType>
                                    </a:Person>
                                </GetClearedChequesByPersonInfoResult>
                            </GetClearedChequesByPersonInfoResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildMoreThanOneErrorModel()
        {
            return @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetClearedChequesByPersonInfoResponse xmlns=""http://tempuri.org/"">
                                <GetClearedChequesByPersonInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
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
                                    <a:RequestDateTime>2021-12-26T11:20:59.275425+03:30</a:RequestDateTime>
                                    <a:RequestInfo>9151711128</a:RequestInfo>
                                    <a:Cheques/>
                                    <a:Person>
                                        <a:FirstName i:nil=""true""/>
                                        <a:LastName i:nil=""true""/>
                                        <a:NationalId i:nil=""true""/>
                                        <a:PersonType>0</a:PersonType>
                                    </a:Person>
                                </GetClearedChequesByPersonInfoResult>
                            </GetClearedChequesByPersonInfoResponse>
                        </s:Body>
                    </s:Envelope>";
        }
    }
}