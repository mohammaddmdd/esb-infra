
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Builders
{
    public class SearchPayaResult
    {
        

        public static string BuildPayaResultSuccess
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""RsCode"":1,
                            ""ResultData"":
                                [{{""RefrenceNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""ExecutionDate"":""{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}"",
                                ""TransactionDateTime"":""{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:MM.ss.fff")}"",
                                ""Amount"":""{RandomGenerator.StringMaker.GetNumeric(10)}"",
                                ""BankSwiftCode"":""{RandomGenerator.StringMaker.Get()}"",
                                ""State"":""{RandomGenerator.StringMaker.Get()}"",
                                ""BranchCode"":""{RandomGenerator.IntegerMaker.Get()}"",
                                ""SourceIban"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SourceDepositNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DestinationIban"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SourceComment"":""{RandomGenerator.StringMaker.Get()}"",
                                ""AccountName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""NewFormatState"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DocumentNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""TransactionNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DestinationBankCode"":""{RandomGenerator.IntegerMaker.Get()}"",
                                ""DestinationBankName"":""{RandomGenerator.StringMaker.Get()}""}}]}}";
            }
        }

        public static string BuildPayaResultUnSuccess
        {
            get
            {
                return $@"{{""IsSuccess"":false,""Message"":""رکوردی یافت نشد"",""RsCode"":1122}}";
            }
        }
    }
}
