using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Share;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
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
        static BaseResponseModelBuilder()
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
                                <TransferAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                    <TransferAccountOwnerResult>
                                        <Errors xmlns=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                                            <Error>
                                                <ErrorCd>{Constance.ErroCode123}</ErrorCd>
                                                <ErrorDsc>{RandomGenerator.StringMaker.Get()}</ErrorDsc>
                                            </Error>
                                        </Errors>
                                        <HasError xmlns=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">true</HasError>
                                        <ReturnValue xmlns=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">false</ReturnValue>
                                    </TransferAccountOwnerResult>
                                </TransferAccountOwnerResponse>
                            </Body>
                        </Envelope>";
        }
        private static string MakeSuccessModel()
        {
            return $@"<Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <Body>
                                <TransferAccountOwnerResponse xmlns=""http://tempuri.org/"">
                                    <TransferAccountOwnerResult>
                                        <Errors></Errors>
                                        <HasError xmlns=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">false</HasError>
                                        <ReturnValue xmlns=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">true</ReturnValue>
                                    </TransferAccountOwnerResult>
                                </TransferAccountOwnerResponse>
                            </Body>
                        </Envelope>";
        }

        #endregion

    }
}
