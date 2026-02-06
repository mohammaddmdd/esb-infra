using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BTM.AsyncRequestReport.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BTM.AsyncRequestReport.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static TheoryData<InputTest> OutFlowSuccessResponse
        {
            get
            {
                return new TheoryData<InputTest>()
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToInt() },
                        requestBody: BuildSuccessValidModel()),
                };
            }
        }

        public static TheoryData<InputTest> OutFlowFailedResponse
        {
            get
            {
                return new TheoryData<InputTest>()
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToInt() },
                        requestBody: BuildFailedValidModel())
                };
            }
        }

        public static InputTest OutFlowAsyncTrackerIdNotFoundResponse
        {
            get
            {
                return InputTest.Set(
                        rsCode: new[] { RsCodeResource.TransactionNotFound.ToInt() },
                        requestBody: BuildFailedValidModelWhenAsyncTrackerIdNotFound());
            }
        }

        #region PrivateMethods
        private static string BuildSuccessValidModel()
        {
            return new ResponseModelTest
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 1,
                ResultData = new ReportResultDataModel
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = 1,
                    ResultData = new List<ReportResultData>
                    {
                        new ReportResultData
                        {
                            IsSuccess = true,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode = 1,
                            Amount = RandomGenerator.DecimalMaker.Get(),
                            RecieverFullNam = RandomGenerator.StringMaker.Get(),
                            DestinationIban = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            TransactionDate = RandomGenerator.DateTimeMaker.GetMiladi(),
                            TransactionId = RandomGenerator.StringMaker.Get(),
                            EndToEndId = RandomGenerator.StringMaker.Get(),
                            TransactionCode = RandomGenerator.StringMaker.Get()
                        },
                        new ReportResultData
                        {
                            IsSuccess = true,
                            Message = RandomGenerator.StringMaker.Get(),
                            RsCode = 1,
                            Amount = RandomGenerator.DecimalMaker.Get(),
                            RecieverFullNam = RandomGenerator.StringMaker.Get(),
                            DestinationIban = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            TransactionDate = RandomGenerator.DateTimeMaker.GetMiladi(),
                            TransactionId = RandomGenerator.StringMaker.Get(),
                            EndToEndId = RandomGenerator.StringMaker.Get(),
                            TransactionCode = RandomGenerator.StringMaker.Get()
                        }
                    }
                }
            }.ToJson();
        }

        private static string BuildFailedValidModel()
        {
            return new ResponseModelTest
            {
                IsSuccess = false,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 0,
                ResultData = null
            }.ToJson();
        }

        private static string BuildFailedValidModelWhenAsyncTrackerIdNotFound()
        {
            return new ResponseModelTest
            {
                IsSuccess = false,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 1108,
                ResultData = null
            }.ToJson();
        }
        #endregion
    }
}
