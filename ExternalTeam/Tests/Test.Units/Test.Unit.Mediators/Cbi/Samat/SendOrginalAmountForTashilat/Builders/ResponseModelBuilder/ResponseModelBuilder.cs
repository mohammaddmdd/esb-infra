using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.Response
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
            return $@"<Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <Body>
                                <SendOrginalAmountForTashilatResponse xmlns=""http://tempuri.org/"">
                                    <SendOrginalAmountForTashilatResult>
                                        <Errors xmlns=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                                            <Error>
                                                <ErrorCd>11</ErrorCd>
                                                <ErrorDsc />
                                            </Error>
                                            <Error>
                                                <ErrorCd>23</ErrorCd>
                                                <ErrorDsc />
                                            </Error>
                                        </Errors>
                                        <HasError xmlns=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">true</HasError>
                                        <ReturnValue xmlns=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">false</ReturnValue>
                                    </SendOrginalAmountForTashilatResult>
                                </SendOrginalAmountForTashilatResponse>
                            </Body>
                        </Envelope>";
        }
        private static string MakeSuccessModel()
        {
            return $@"<Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <Body>
                                <SendOrginalAmountForTashilatResponse xmlns=""http://tempuri.org/"">
                                    <SendOrginalAmountForTashilatResult>
                                        <Errors></Errors>
                                        <HasError xmlns=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">false</HasError>
                                        <ReturnValue xmlns=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">true</ReturnValue>
                                    </SendOrginalAmountForTashilatResult>
                                </SendOrginalAmountForTashilatResponse>
                            </Body>
                        </Envelope>";
        }

        #endregion

    }
}
