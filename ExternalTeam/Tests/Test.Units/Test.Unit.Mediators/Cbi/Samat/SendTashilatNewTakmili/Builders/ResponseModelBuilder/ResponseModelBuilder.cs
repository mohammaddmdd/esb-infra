using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {

        #region Properties
        public static string FailedModel { get; }
        public static string SuccessdModel { get; }

        public static TheoryData<InputTest> FailedTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, FailedModel)
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> SuccessTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, SuccessdModel)
                };

                return theoryData;
            }
        }

        #endregion

        #region Constructor
        static ResponseModelBuilder()
        {
            SuccessdModel = MakeSuccessModel();
            FailedModel = MakeFailedModel();
        }
        #endregion

        #region PrivateMethods
        private static string MakeFailedModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <SendTashilatNewTakmiliResponse xmlns=""http://tempuri.org/"">
                                <SendTashilatNewTakmiliResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors>
                                        <a:Error>
                                            <a:ErrorCd>{Constant.ResponseError110}</a:ErrorCd>
                                            <a:ErrorDsc>{RandomGenerator.StringMaker.Get()}</a:ErrorDsc>
                                        </a:Error>
                                    </a:Errors>
                                    <a:HasError>true</a:HasError>
                                    <a:ReturnValue>false</a:ReturnValue>
                                </SendTashilatNewTakmiliResult>
                            </SendTashilatNewTakmiliResponse>
                        </s:Body>
                    </s:Envelope>";
        }
        private static string MakeSuccessModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <SendTashilatNewTakmiliResponse xmlns=""http://tempuri.org/"">
                                <SendTashilatNewTakmiliResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors></a:Errors>
                                    <a:HasError>false</a:HasError>
                                    <a:ReturnValue>true</a:ReturnValue>
                                </SendTashilatNewTakmiliResult>
                            </SendTashilatNewTakmiliResponse>
                        </s:Body>
                    </s:Envelope>";
        }
        #endregion

    }
}
