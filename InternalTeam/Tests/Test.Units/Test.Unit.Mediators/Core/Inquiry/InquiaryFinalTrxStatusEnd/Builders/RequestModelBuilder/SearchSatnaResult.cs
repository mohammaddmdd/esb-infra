
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Builders
{
    public class SearchSatnaResult
    {
        public static string BuildSatnaResultSuccess
        {
            get
            {
                return $@"{{""IsSuccess"":true,
                            ""Message"":""عمليات با موفقيت انجام شد"",
                            ""RsCode"":1,
                            ""Count"":1,
                            ""ResultData"":
                                [{{""SourceReturnDepositNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SourceCustomerNumber"":""{RandomGenerator.IntegerMaker.Get()}"",
                                ""SourceName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SourceLastName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""Amount"":""{RandomGenerator.IntegerMaker.Get()}"",
                                ""RecieverName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""RecieverLastName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DestinationBankName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DestinationBranchName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""RecieverDepositNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""UserReferenceNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""ReferenceNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""CreationTime"":""{RandomGenerator.StringMaker.GetTimeNow()}"",
                                ""CreationDate"":""{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}"",
                                ""UserName"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SendDate"":null,
                                ""SendTime"":null,
                                ""StatusCode"":""{RandomGenerator.StringMaker.Get()}"",
                                ""StatusValue"":""{RandomGenerator.StringMaker.Get()}"",
                                ""TransactionChannelType"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SourceIban"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DueDate"":""{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}"",
                                ""DocumentNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""TransactionNumber"":""{RandomGenerator.StringMaker.Get()}"",
                                ""DestinationBankCode"":""{RandomGenerator.IntegerMaker.Get()}"",
                                ""DestinationBankSwiftCode"":""{RandomGenerator.StringMaker.Get()}"",
                                ""SenderDepositNumber"":""{RandomGenerator.StringMaker.Get()}""}}]}}";
            }
        }
        public static string BuildSatnaResultUnSuccess
        {
            get
            {
                return $@"{{""IsSuccess"":false,""Message"":""کد تراکنش وارد شده نامعتبر است"",""RsCode"":1122,""Count"":null}}";
            }
        }
    }
}
