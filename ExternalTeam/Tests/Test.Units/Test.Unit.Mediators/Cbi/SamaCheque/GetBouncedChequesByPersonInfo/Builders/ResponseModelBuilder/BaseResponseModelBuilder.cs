using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public string ValidSuccessModel { get; }
        public static string ValidFailedModel { get; }

        public static string FailedMultiError { get; }
        static BaseResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedString();


            FailedMultiError = FailedModelMultiError();
        }
        public static TheoryData<string> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<string>()
                {
                    BuildSuccessModel()
                };

                return theoryData;
            }
        }
        public static TheoryData<string> SuccessString
        {
            get
            {
                var theoryData = new TheoryData<string>()
                {
                    BuildSuccessString()
                };

                return theoryData;
            }
        }



        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.OperationFailedProblem.ToSafeInt() }, ValidFailedModel),
                };

                return theoryData;
            }
        }
        public static TheoryData<string> FailedString
        {
            get
            {
                var theoryData = new TheoryData<string>()
                {
                   BuildFailedString()
                };

                return theoryData;
            }
        }

        public static TheoryData<string> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<string>()
                {
                   BuildInvalidModel()
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnsuccessMultiError
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.OperationFailedProblem.ToSafeInt() }, FailedMultiError),
                };

                return theoryData;
            }
        }

        private static string FailedModelMultiError()
        {
            return $@"<s:Envelope
	xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	<s:Body>
		<GetBouncedChequesByPersonInfoResponse
			xmlns=""http://tempuri.org/"">
			<GetBouncedChequesByPersonInfoResult
				xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				<a:ErrorList>
					<a:Error>
						<a:ErrorCode>chq402</a:ErrorCode>
						<a:Field>NationalId</a:Field>
					</a:Error>
					<a:Error>
						<a:ErrorCode>cdr115</a:ErrorCode>
						<a:Field>PersonType</a:Field>
					</a:Error>
				</a:ErrorList>
				<a:IsValid>false</a:IsValid>
				<a:RequestDateTime>2022-01-04T11:01:48.1266497+03:30</a:RequestDateTime>
				<a:RequestInfo>9151711128</a:RequestInfo>
				<a:Cheques/>
				<a:Person>
					<a:FirstName i:nil=""true""/>
					<a:LastName i:nil=""true""/>
					<a:NationalId i:nil=""true""/>
					<a:PersonType>0</a:PersonType>
				</a:Person>
			</GetBouncedChequesByPersonInfoResult>
		</GetBouncedChequesByPersonInfoResponse>
	</s:Body>
</s:Envelope>";
        }
        private static string BuildFailedString()
        {
            return $@"<s:Envelope
	xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	<s:Body>
		<GetBouncedChequesByPersonInfoResponse
			xmlns=""http://tempuri.org/"">
			<GetBouncedChequesByPersonInfoResult
				xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				<a:ErrorList>
					<a:Error>
						<a:ErrorCode>chq402</a:ErrorCode>
						<a:Field>NationalId</a:Field>
					</a:Error>
				</a:ErrorList>
				<a:IsValid>false</a:IsValid>
				<a:RequestDateTime>2022-01-04T11:01:48.1266497+03:30</a:RequestDateTime>
				<a:RequestInfo>9151711128</a:RequestInfo>
				<a:Cheques/>
				<a:Person>
					<a:FirstName i:nil=""true""/>
					<a:LastName i:nil=""true""/>
					<a:NationalId i:nil=""true""/>
					<a:PersonType>0</a:PersonType>
				</a:Person>
			</GetBouncedChequesByPersonInfoResult>
		</GetBouncedChequesByPersonInfoResponse>
	</s:Body>
</s:Envelope>";
        }
        private static string BuildSuccessString()
        {
            return $@"<s:Envelope
	xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	<s:Body>
		<GetBouncedChequesByPersonInfoResponse
			xmlns=""http://tempuri.org/"">
			<GetBouncedChequesByPersonInfoResult
				xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				<a:ErrorList/>
				<a:IsValid>true</a:IsValid>
				<a:RequestDateTime>2022-01-04T10:53:11.7592739+03:30</a:RequestDateTime>
				<a:RequestInfo>9151711128</a:RequestInfo>
				<a:Cheques>
					<a:BouncedChequeCustomerModel>
						<a:Amount>1</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>1</a:BouncedAmount>
						<a:BouncedDate>14000518</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>405</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02026</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000518</a:DeadlineDate>
						<a:IBAN>IR780570020202000010467001</a:IBAN>
						<a:Serial>0010013305      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100000013</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - بلوار خوردین</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>90</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>90</a:BouncedAmount>
						<a:BouncedDate>13991001</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>403</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>13991001</a:DeadlineDate>
						<a:IBAN>IR190570020102000011639003</a:IBAN>
						<a:Serial>0010013639      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>58518</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>1000000000000002</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>1000000000000002</a:BouncedAmount>
						<a:BouncedDate>14000503</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>402</b:int>
							<b:int>405</b:int>
							<b:int>406</b:int>
						</a:BouncedReason>
						<a:BranchBounced>03236</a:BranchBounced>
						<a:BranchOrigin>03236</a:BranchOrigin>
						<a:ChannelKind>1</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000503</a:DeadlineDate>
						<a:IBAN>IR430570032302000206114001</a:IBAN>
						<a:Serial>1500002040      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - بلوار امام حسن(ع)</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100000012</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - بلوار امام حسن(ع)</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>90000000000000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>89999999993000</a:BouncedAmount>
						<a:BouncedDate>14000904</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>402</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02026</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000904</a:DeadlineDate>
						<a:IBAN>IR390570020102000101116002</a:IBAN>
						<a:Serial>0014005503      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>95550</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14000603</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>405</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000603</a:DeadlineDate>
						<a:IBAN>IR190570020102000011639003</a:IBAN>
						<a:Serial>1639140000      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>58468</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14000603</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>404</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000603</a:DeadlineDate>
						<a:IBAN>IR190570020102000011639003</a:IBAN>
						<a:Serial>1639140003      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>58471</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14000603</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>405</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000603</a:DeadlineDate>
						<a:IBAN>IR390570020102000101116002</a:IBAN>
						<a:Serial>0049001003      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>58475</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14000603</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>404</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000603</a:DeadlineDate>
						<a:IBAN>IR390570020102000101116002</a:IBAN>
						<a:Serial>0049001004      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>58476</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14000416</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>403</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02071</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000416</a:DeadlineDate>
						<a:IBAN>IR650570020142500101117001</a:IBAN>
						<a:Serial>0000090602      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان هفت‌تیر</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100010482</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>99999999999</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>99999999999</a:BouncedAmount>
						<a:BouncedDate>13991219</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>402</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>13991219</a:DeadlineDate>
						<a:IBAN>IR680570020102000101118002</a:IBAN>
						<a:Serial>0009099030      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100010475</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>10000000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>10000000</a:BouncedAmount>
						<a:BouncedDate>14000628</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>403</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000628</a:DeadlineDate>
						<a:IBAN>IR190570020102000011639003</a:IBAN>
						<a:Serial>0116392032      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>73754</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000000</a:BouncedAmount>
						<a:BouncedDate>14000904</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>402</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02026</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000904</a:DeadlineDate>
						<a:IBAN>IR390570020102000101116002</a:IBAN>
						<a:Serial>0014005501      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>95549</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14001006</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>404</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02026</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14001006</a:DeadlineDate>
						<a:IBAN>IR650570020142500101117001</a:IBAN>
						<a:Serial>0014002201      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100010495</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9</a:BouncedAmount>
						<a:BouncedDate>14001007</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>404</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02026</a:BranchBounced>
						<a:BranchOrigin>02017</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14001007</a:DeadlineDate>
						<a:IBAN>IR650570020142500101117001</a:IBAN>
						<a:Serial>0014002204      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - بلوار خوردین</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100010512</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - مرکزی</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>10000000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>10000000</a:BouncedAmount>
						<a:BouncedDate>14000609</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>402</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02035</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000509</a:DeadlineDate>
						<a:IBAN>IR280570020302000113118001</a:IBAN>
						<a:Serial>0020315055      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>58671</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>12122</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>12122</a:BouncedAmount>
						<a:BouncedDate>14000611</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>411</b:int>
							<b:int>404</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02035</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000611</a:DeadlineDate>
						<a:IBAN>IR280570020302000113118001</a:IBAN>
						<a:Serial>0020315075      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>58740</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>1000007</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>1000007</a:BouncedAmount>
						<a:BouncedDate>14000824</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>402</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02035</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000824</a:DeadlineDate>
						<a:IBAN>IR280570020302000113118001</a:IBAN>
						<a:Serial>0020315087      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>85439</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>10</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>10</a:BouncedAmount>
						<a:BouncedDate>14000503</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>411</b:int>
							<b:int>403</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02035</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000503</a:DeadlineDate>
						<a:IBAN>IR560570020302000117117001</a:IBAN>
						<a:Serial>1171175008      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100000010</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>1000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>1000</a:BouncedAmount>
						<a:BouncedDate>14000503</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>403</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02035</a:BranchBounced>
						<a:BranchOrigin>02035</a:BranchOrigin>
						<a:ChannelKind>1</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000503</a:DeadlineDate>
						<a:IBAN>IR560570020302000117117001</a:IBAN>
						<a:Serial>1171175030      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - میدان سعادت آباد</a:BouncedBranchName>
						<a:CustomerType>1</a:CustomerType>
						<a:IdCheque>100000016</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
					<a:BouncedChequeCustomerModel>
						<a:Amount>9000</a:Amount>
						<a:BankCode>57</a:BankCode>
						<a:BouncedAmount>9000</a:BouncedAmount>
						<a:BouncedDate>14000611</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>404</b:int>
						</a:BouncedReason>
						<a:BranchBounced>02017</a:BranchBounced>
						<a:BranchOrigin>02035</a:BranchOrigin>
						<a:ChannelKind>2</a:ChannelKind>
						<a:CurrencyCode>IRR</a:CurrencyCode>
						<a:CurrencyRate>1</a:CurrencyRate>
						<a:DeadlineDate>14000611</a:DeadlineDate>
						<a:IBAN>IR280570020302000113118001</a:IBAN>
						<a:Serial>0030000060      </a:Serial>
						<a:BouncedBranchName>بانک پاسارگاد - مرکزی</a:BouncedBranchName>
						<a:CustomerType>2</a:CustomerType>
						<a:IdCheque>58745</a:IdCheque>
						<a:OriginBranchName>بانک پاسارگاد - میدان سعادت آباد</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>
				</a:Cheques>
				<a:Person>
					<a:FirstName>زمان</a:FirstName>
					<a:LastName>احمدي</a:LastName>
					<a:NationalId>5399896011</a:NationalId>
					<a:PersonType>1</a:PersonType>
				</a:Person>
			</GetBouncedChequesByPersonInfoResult>
		</GetBouncedChequesByPersonInfoResponse>
	</s:Body>
</s:Envelope>";
        }


        private static string GetBouncedChequeCustomerModel()
        {
            return $@"<a:BouncedChequeCustomerModel>
						<a:Amount>{RandomGenerator.DecimalMaker.Get()}</a:Amount>
						<a:BankCode>{RandomGenerator.IntegerMaker.Get(10, 99)}</a:BankCode>
						<a:BouncedAmount>{RandomGenerator.DecimalMaker.Get()}</a:BouncedAmount>
						<a:BouncedDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:BouncedDate>
						<a:BouncedReason
							xmlns:b=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
							<b:int>{RandomGenerator.IntegerMaker.Get(100, 900)}</b:int>
						</a:BouncedReason>
						<a:BranchBounced>{RandomGenerator.IntegerMaker.Get(100, 900)}</a:BranchBounced>
						<a:BranchOrigin>{RandomGenerator.IntegerMaker.Get(100, 900)}</a:BranchOrigin>
						<a:ChannelKind>{RandomGenerator.IntegerMaker.Get(1, 10)}</a:ChannelKind>
						<a:CurrencyCode>{Faker.Currency.Name()}</a:CurrencyCode>
						<a:CurrencyRate>{RandomGenerator.IntegerMaker.Get(1, 5)}</a:CurrencyRate>
						<a:DeadlineDate>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyyMMdd")}</a:DeadlineDate>
						<a:IBAN>IR{RandomGenerator.LongMaker.Get()}</a:IBAN>
						<a:Serial>00{RandomGenerator.LongMaker.Get()}</a:Serial>
						<a:BouncedBranchName>{Faker.Company.Name()}</a:BouncedBranchName>
						<a:CustomerType>{RandomGenerator.IntegerMaker.Get(1, 5)}</a:CustomerType>
						<a:IdCheque>{RandomGenerator.LongMaker.Get()}</a:IdCheque>
						<a:OriginBranchName>{Faker.Company.Name()}</a:OriginBranchName>
					</a:BouncedChequeCustomerModel>";
        }

        private static string BuildSuccessModel()
        {
            return $@"<s:Envelope
	xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	<s:Body>
		<GetBouncedChequesByPersonInfoResponse
			xmlns=""http://tempuri.org/"">
			<GetBouncedChequesByPersonInfoResult
				xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				<a:ErrorList/>
				<a:IsValid>true</a:IsValid>
				<a:RequestDateTime>{RandomGenerator.DateTimeMaker.GetMiladi()}</a:RequestDateTime>
				<a:RequestInfo>{RandomGenerator.LongMaker.Get()}</a:RequestInfo>
				<a:Cheques>{GetBouncedChequeCustomerModel()}{GetBouncedChequeCustomerModel()}{GetBouncedChequeCustomerModel()}
				</a:Cheques>
				<a:Person>
					<a:FirstName>{Faker.Name.First()}</a:FirstName>
					<a:LastName>{Faker.Name.Last()}</a:LastName>
					<a:NationalId>{RandomGenerator.StringMaker.GetNumeric(10)}</a:NationalId>
					<a:PersonType>{RandomGenerator.IntegerMaker.Get(1, 4)}</a:PersonType>
				</a:Person>
			</GetBouncedChequesByPersonInfoResult>
		</GetBouncedChequesByPersonInfoResponse>
	</s:Body>
</s:Envelope>";
        }

        private static string BuildFailedModel()
        {
            return $@"<s:Envelope
	xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	<s:Body>
		<GetBouncedChequesByPersonInfoResponse
			xmlns=""http://tempuri.org/"">
			<GetBouncedChequesByPersonInfoResult
				xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				<a:ErrorList>
					<a:Error>
						<a:ErrorCode>chq402</a:ErrorCode>
						<a:Field>NationalId</a:Field>
					</a:Error>
				</a:ErrorList>
				<a:IsValid>false</a:IsValid>
				<a:RequestDateTime>{RandomGenerator.DateTimeMaker.GetMiladi()}</a:RequestDateTime>
				<a:RequestInfo>{RandomGenerator.LongMaker.Get()}</a:RequestInfo>
				<a:Cheques/>
				<a:Person>
					<a:FirstName i:nil=""true""/>
					<a:LastName i:nil=""true""/>
					<a:NationalId i:nil=""true""/>
					<a:PersonType>{RandomGenerator.IntegerMaker.Get(0, 9)}</a:PersonType>
				</a:Person>
			</GetBouncedChequesByPersonInfoResult>
		</GetBouncedChequesByPersonInfoResponse>
	</s:Body>
</s:Envelope>";
        }


        private static string BuildInvalidModel()
        {
            return $@"<s:Envelope
	xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
	<s:Body>
		<GetBouncedChequesByPersonInfoResponse
			xmlns=""http://tempuri.org/"">
			<ChequesByPersonInfoResult
				xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models""
				xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
				<a:ErrorList/>
				<a:IsValid>true</a:IsValid>
				<a:RequestDateTime>{RandomGenerator.DateTimeMaker.GetMiladi()}</a:RequestDateTime>
				<a:RequestInfo>{RandomGenerator.LongMaker.Get()}</a:RequestInfo>
				<a:Cheques>
					{GetBouncedChequeCustomerModel()}
					{GetBouncedChequeCustomerModel()}
					{GetBouncedChequeCustomerModel()}
				</a:Cheques>
			</ChequesByPersonInfoResult>
		</GetBouncedChequesByPersonInfoResponse>
	</s:Body>
</s:Envelope>";
        }
    }
}
