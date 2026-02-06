using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {

        #region Properties
        public static string FailedModelWith149 { get; }
        public static string FailedModelWith426 { get; }
        public static string FailedModelWith435 { get; }
        public static string FailedModelWith436 { get; }
        public static string SuccessdModel { get; }

        public static TheoryData<InputTest> FailedTheoryOf149
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, FailedModelWith149)
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> FailedTheoryOf426
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, FailedModelWith426)
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> FailedTheoryOf435
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, FailedModelWith435)
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> FailedTheoryOf436
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, FailedModelWith436)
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
            FailedModelWith149 = MakeFailedModelWithErrorCode(Constant.ResponseError149);
            FailedModelWith426 = MakeFailedModelWithErrorCode(Constant.ResponseError426);
            FailedModelWith435 = MakeFailedModelWithErrorCode(Constant.ResponseError435);
            FailedModelWith436 = MakeFailedModelWithErrorCode(Constant.ResponseError436);
        }
        #endregion

        #region PrivateMethods
        private static string MakeFailedModelWithErrorCode(int errCode)
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <SendTashilatVarizResponse xmlns=""http://tempuri.org/"">
                                <SendTashilatVarizResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors>
                                        <a:Error>
                                            <a:ErrorCd>{errCode}</a:ErrorCd>
                                            <a:ErrorDsc>{RandomGenerator.StringMaker.Get()}</a:ErrorDsc>
                                        </a:Error>
                                    </a:Errors>
                                    <a:HasError>true</a:HasError>
                                    <a:ReturnValue>false</a:ReturnValue>
                                </SendTashilatVarizResult>
                            </SendTashilatVarizResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        private static string MakeSuccessModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <s:Body>
                            <SendTashilatVarizResponse xmlns=""http://tempuri.org/"">
                                <SendTashilatVarizResult xmlns:a=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                    <a:Errors></a:Errors>
                                    <a:HasError>false</a:HasError>
                                    <a:ReturnValue>true</a:ReturnValue>
                                </SendTashilatVarizResult>
                            </SendTashilatVarizResponse>
                        </s:Body>
                    </s:Envelope>";
        }

        #endregion

    }
}
