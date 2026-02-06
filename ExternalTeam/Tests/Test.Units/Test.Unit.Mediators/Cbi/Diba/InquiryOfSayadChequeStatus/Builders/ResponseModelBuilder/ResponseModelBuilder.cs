using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Models;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        #region Properties
        public static DibaResponse FailedModel { get; }
        public static DibaResponse SuccessdModel { get; }

        public static TheoryData<InputTest> FailedTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.ChequeSerialIsNotFound.ToSafeInt() }, FailedModel.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, SuccessdModel.ToJson())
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
        private static DibaResponse MakeFailedModel()
        {
            var chequeSerial = RandomGenerator.StringMaker.Get(25);
            return new DibaResponse
            {
                RequestData = new RequestData
                {
                    ChequeSerial = chequeSerial
                },
                ResponseData = new ResponseData
                {
                    ChequeSerial = chequeSerial,
                    TrackId = RandomGenerator.StringMaker.Get(13),
                    ChequeInquiryStatus = ChequeInquiryStatus.CreateFailed()
                }
            };
        }
        private static DibaResponse MakeSuccessModel()
        {
            var chequeSerial = RandomGenerator.StringMaker.Get(16);
            return new DibaResponse
            {
                RequestData = new RequestData
                {
                    ChequeSerial = chequeSerial
                },
                ResponseData = new ResponseData
                {
                    ChequeSerial = chequeSerial,
                    TrackId = RandomGenerator.StringMaker.Get(13),
                    ChequeInquiryStatus = ChequeInquiryStatus.CreateSuccess()
                }
            };
        }

        #endregion
    }
}
