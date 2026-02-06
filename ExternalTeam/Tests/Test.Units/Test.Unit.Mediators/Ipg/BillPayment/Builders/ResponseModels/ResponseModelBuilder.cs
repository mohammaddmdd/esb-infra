using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Ipg.BillPayment.Builders.ResponseModels
{
    public class ResponseModelBuilder
    {
        public string SuccessModel { get; }
        public string FailedModel { get; }

        public ResponseModelBuilder()
        {
            SuccessModel = BuildValidSuccessModel();
            FailedModel = BuildValidFailedModel();
        }

        private string BuildValidSuccessModel()
        {
            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                        <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                            <soap:Body>
                                <BillPaymentActionResponse xmlns=""http://gateway.fanap.co.ir/"">
                                    <BillPaymentActionResult>
                                        <IsSuccess>true</IsSuccess> 
                                        <Message>عملیات با موفقیت انجام شد#عمليات با موفقيت انجام شد</Message>
                                        <SeqNumber>{RandomGenerator.StringMaker.GetNumeric(5)}</SeqNumber>
                                        <RefrenceNumber>{RandomGenerator.StringMaker.GetNumeric(10)}</RefrenceNumber>
                                        <TransDate>{RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss")}</TransDate>
                                        <Result>Success</Result>
                                    </BillPaymentActionResult>
                                </BillPaymentActionResponse>
                            </soap:Body>
                        </soap:Envelope>";
        }

        private string BuildValidFailedModel()
        {
            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                        <soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                            <soap:Body>
                                <BillPaymentActionResponse xmlns=""http://gateway.fanap.co.ir/"">
                                    <BillPaymentActionResult>
                                        <IsSuccess>false</IsSuccess>
                                        <Message>هيچ پاسخي از بانک شما دريافت نشد.</Message>
                                        <SeqNumber>{RandomGenerator.StringMaker.GetNumeric(5)}</SeqNumber>
                                        <RefrenceNumber>{RandomGenerator.StringMaker.GetNumeric(10)}</RefrenceNumber>
                                        <Result>NotSend</Result>
                                    </BillPaymentActionResult>
                                </BillPaymentActionResponse>
                            </soap:Body>
                        </soap:Envelope>";
        }
    }
}
