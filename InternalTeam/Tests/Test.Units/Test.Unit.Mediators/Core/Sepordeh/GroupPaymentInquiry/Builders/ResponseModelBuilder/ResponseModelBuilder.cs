using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessResponseWhenFileHasError()),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessResponseWhenInvalidCustomerNumber()),
                    InputTest.Set(new [] { RsCodeResource.InvalidExceptionType.ToSafeInt() }, BuildUnsuccessResponse())
                };
            }
        }

        public static TheoryData<InputTest> InvalidDataWithErrorFilePath
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsuccessResponseWhenFileHasErrorWithErrorFilePath()),
                };
            }
        }

        public static TheoryData<InputTest> ValidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessResponseWhenUploadingFile()),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessResponseAfter15Seconds()),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessResponseAfter15SecondsWithCommission())
                };
            }
        }

        #region PrivateMethods
        private static string BuildUnsuccessResponseWhenFileHasError()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <rsCode>DE_448</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }

        private static string BuildUnsuccessResponseWhenFileHasErrorWithErrorFilePath()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <rsCode>DE_472</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <errorFilePath>{RandomGenerator.StringMaker.Get()}</errorFilePath>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }

        private static string BuildUnsuccessResponseWhenInvalidCustomerNumber()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <rsCode>DE_28</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }

        private static string BuildUnsuccessResponse()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <rsCode>DE_29</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }

        private static string BuildSuccessResponseWhenUploadingFile()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <fileName>{RandomGenerator.StringMaker.Get()}</fileName>
  <DateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</DateTime>
  <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
  <state>{RandomGenerator.StringMaker.Get()}</state>
  <description>{RandomGenerator.StringMaker.Get()}</description>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }

        private static string BuildSuccessResponseAfter15Seconds()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <fileName>{RandomGenerator.StringMaker.Get()}</fileName>
  <DateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</DateTime>
  <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
  <state>{RandomGenerator.StringMaker.Get()}</state>
  <lineCount>{RandomGenerator.IntegerMaker.Get()}</lineCount>
  <totalAmount>{RandomGenerator.IntegerMaker.Get()}</totalAmount>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }

        private static string BuildSuccessResponseAfter15SecondsWithCommission()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>
  <fileName>{RandomGenerator.StringMaker.Get()}</fileName>
  <DateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</DateTime>
  <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
  <state>{RandomGenerator.StringMaker.Get()}</state>
  <lineCount>{RandomGenerator.IntegerMaker.Get()}</lineCount>
  <totalAmount>{RandomGenerator.IntegerMaker.Get()}</totalAmount>
  <rsCode>DE_01</rsCode>
  <transactionCode>-1</transactionCode>
  <totalCommissionACHAmount>{RandomGenerator.IntegerMaker.Get()}</totalCommissionACHAmount>
  <totalCommissionSatnaAmount>{RandomGenerator.IntegerMaker.Get()}</totalCommissionSatnaAmount>
  <smsDescription>{RandomGenerator.StringMaker.Get()}</smsDescription>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO>";
        }
        #endregion
    }
}
