using Mediator.In.Cms.IssueVirtualCard.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.Card.IssueVirtualCard.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidCustomerNumber().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidCard().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidBranchCode().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidDeposit().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildSepecialDeposit().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidDepositGroup().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildDeactiveCardNumber().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidFeePayType().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidCardGroupCode().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidResponse().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildInvalidInvalidServiceForSecondaryCustomer().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildTransactionIdIsAlreadyUsed().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildCardHolderAgeIsLessThanDeterminedAgeByGroup().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsupportedCustomerType().ToJson()),
                  InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildUnsupportedService().ToJson()),
                };
                return theoryData;
            }
        }
        #region PrivateMethods
        private static ResponseModel BuildInValidCustomerNumber()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 17,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInValidCard()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 268,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInValidBranchCode()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 8,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInValidDeposit()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 269,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildSepecialDeposit()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 106,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInValidDepositGroup()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 95,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildDeactiveCardNumber()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 67,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInValidFeePayType()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 51,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInValidCardGroupCode()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 227,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInvalidResponse()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 13,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildInvalidInvalidServiceForSecondaryCustomer()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 83,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildTransactionIdIsAlreadyUsed()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 144,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildCardHolderAgeIsLessThanDeterminedAgeByGroup()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 69,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildUnsupportedCustomerType()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 267,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        private static ResponseModel BuildUnsupportedService()
        {
            return new ResponseModel()
            {
                ServiceRsCode = 9,
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
            };
        }
        #endregion
    }
}

