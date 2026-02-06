using Mediator.Ipg.CardAuthenticateFromSwitch;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Ipg.CardAuthenticateFromSwitch.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static string ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel)
                };

                return theoryData;
            }
        }

        private static string BuildSuccessModel()
        {
            return @"<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                            <soap:Body> 
                                <CardAuthenticateFromSwitchResponse xmlns=""http://gateway.fanap.co.ir/"">
                                    <CardAuthenticateFromSwitchResult>
                                        <IsSuccess>true</IsSuccess>
                                        <Message>عملیات با موفقیت انجام شد#عمليات با موفقيت انجام شد</Message>
                                        <SeqNumber>5255</SeqNumber>
                                        <RefrenceNumber>541041155547</RefrenceNumber>
                                        <TransDate>2021/10/27 17:11:49</TransDate>
                                        <Result>Success</Result>
                                        <ResultData>1</ResultData>
                                    </CardAuthenticateFromSwitchResult>
                                </CardAuthenticateFromSwitchResponse>
                            </soap:Body>
                        </soap:Envelope>";
        }
    }   
}
