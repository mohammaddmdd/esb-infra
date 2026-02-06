using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.ResponseModels
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                     {
                        RsCode = new[] { RsCodeResource.InvalidNationalCode.ToInt() },
                        RequestBody = BuildInvalidValidNationalCode()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.BuyerNationalCodeIDEmpty.ToInt() },
                        RequestBody = BuildInvalidBuyerCode()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.VendorCodeNationalIDEmpty.ToInt() },
                        RequestBody = BuildInvalidSellerCode()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SubmissionDateMustSolarWithoutCharacters.ToInt() },
                        RequestBody = BuildInvalidDocumentDate()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.DocumentHistoryFieldEmpty.ToInt() },
                        RequestBody = BuildEmptyDocumentDate()
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                        RequestBody = BuildNotFoundData()
                    },                    
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.AuthenticationFailed.ToInt() },
                        RequestBody = BuildUnAuthorized()
                    }
                };

                return theoryData;
            }
        }

        #region PrivateMethods

        private static string BuildInvalidValidNationalCode()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                    <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                    <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                    <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">132</ResultCode>
                                    <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">کد ملی نامعتبر است</ResultMessage>
                                    <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                </GetSellDetails_Business_SIResult>
                            </GetSellDetails_Business_SIResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildInvalidBuyerCode()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                    <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                    <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                    <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">2110311330</ResultCode>
                                    <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">فیلد کد/شناسه ملی خریدار خالی است</ResultMessage>
                                    <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                </GetSellDetails_Business_SIResult>
                            </GetSellDetails_Business_SIResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildInvalidSellerCode()
        {
            return $@" <s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                    <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                    <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                    <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">2110311331</ResultCode>
                                    <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">فیلد کد/شناسه ملی فروشنده خالی است</ResultMessage>
                                    <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                </GetSellDetails_Business_SIResult>
                            </GetSellDetails_Business_SIResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildInvalidDocumentDate()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                    <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                    <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                    <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">1</ResultCode>
                                    <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">خطا در سامانه&lt;br/&gt;تاریخ ارسالی باید شمسی و بدون کاراکتر باشد مثال 13970805</ResultMessage>
                                    <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                </GetSellDetails_Business_SIResult>
                            </GetSellDetails_Business_SIResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildEmptyDocumentDate()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                    <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                    <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                    <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">2110311332</ResultCode>
                                    <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">فیلد تاریخ سند خالی است</ResultMessage>
                                    <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                </GetSellDetails_Business_SIResult>
                            </GetSellDetails_Business_SIResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildNotFoundData()
        {
            return $@" <s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <s:Body>
                                <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                    <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                        <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                        <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                        <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                        <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">3</ResultCode>
                                        <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">اطلاعات یافت نشد</ResultMessage>
                                        <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                    </GetSellDetails_Business_SIResult>
                                </GetSellDetails_Business_SIResponse>
                            </s:Body>
                        </s:Envelope>";
        }

        private static string BuildFaultError()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <s:Fault>
                                <faultcode xmlns:a=""http://schemas.microsoft.com/net/2005/12/windowscommunicationfoundation/dispatcher"">a:DeserializationFailed</faultcode>
                                <faultstring xml:lang=""en-US"">The formatter threw an exception while trying to deserialize the message: There was an error while trying to deserialize parameter http://tempuri.org/:sellTRDId. The InnerException message was 'There was an error deserializing the object of type System.Nullable`1[[System.Int64, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]. The value '' cannot be parsed as the type 'Int64'.'.  Please see InnerException for more details.</faultstring>
                            </s:Fault>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string BuildUnAuthorized()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
                                <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Code>
                                    <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</Key>
                                    <ObjList i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs""/>
                                    <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">9999</ResultCode>
                                    <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">خطا در احراز هویت سرویس</ResultMessage>
                                    <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</TotalCount>
                                </GetSellDetails_Business_SIResult>
                            </GetSellDetails_Business_SIResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        #endregion
    }
}
