
using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Inquiry.InquiaryFinalTrxStatusEnd.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Builders
{
    public class AsyncRequestReportBuilder
    {
        public static string BuildAsyncRequestReport
        {
            get
            {
                return new AsyncRequestReportResponseModel
                {
                    IsSuccess = RandomGenerator.BoolMaker.Get(),
                    RsCode = RandomGenerator.IntegerMaker.Get(),
                    Message = RandomGenerator.StringMaker.Get(),
                    ResultData = new ReportResultDataModel
                    {
                        ResultData = new List<ReportResultData>
                        {
                            new ReportResultData
                            {
                                IsSuccess = RandomGenerator.BoolMaker.Get(),
                                RsCode = RandomGenerator.IntegerMaker.Get(),
                                Message = RandomGenerator.StringMaker.Get(),
                                Amount = RandomGenerator.DecimalMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                DestinationIban = RandomGenerator.StringMaker.Get(),
                                EndToEndId = RandomGenerator.StringMaker.Get(),
                                RecieverFullNam = RandomGenerator.StringMaker.Get(),
                                TransactionCode = RandomGenerator.StringMaker.Get(),
                                TransactionDate = RandomGenerator.DateTimeMaker.GetMiladi(),
                                TransactionId = RandomGenerator.StringMaker.Get()
                            },
                            new ReportResultData
                            {
                                IsSuccess = RandomGenerator.BoolMaker.Get(),
                                RsCode = RandomGenerator.IntegerMaker.Get(),
                                Message = RandomGenerator.StringMaker.Get(),
                                Amount = RandomGenerator.DecimalMaker.Get(),
                                Description = RandomGenerator.StringMaker.Get(),
                                DestinationIban = RandomGenerator.StringMaker.Get(),
                                EndToEndId = RandomGenerator.StringMaker.Get(),
                                RecieverFullNam = RandomGenerator.StringMaker.Get(),
                                TransactionCode = RandomGenerator.StringMaker.Get(),
                                TransactionDate = RandomGenerator.DateTimeMaker.GetMiladi(),
                                TransactionId = RandomGenerator.StringMaker.Get()
                            }
                        }
                    }
                }.ToJson();
            }
        }
    }
}
