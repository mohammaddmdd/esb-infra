using System.Collections.Generic;
using Mediator.Pichak.CashingInquiry;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        #region Properties
        public static RequestModel ValidModel { get; }
        #endregion

        #region Constructor
        static RequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        public static TheoryData<InputTest> SuccessfullyTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static RequestModel BuildValidModel()
        {
            return new RequestModel
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                SerialNo = RandomGenerator.StringMaker.Get(20),
                FromIban = RandomGenerator.StringMaker.Get(26),
                CashingAmount = RandomGenerator.IntegerMaker.Get(0, 99999999),
                ChequeType = RandomGenerator.IntegerMaker.Get(1, 2),
                ChequeMedia = RandomGenerator.IntegerMaker.Get(1, 3),
                CashierBranchCode = RandomGenerator.StringMaker.Get(7),
                CashierBankCode = RandomGenerator.StringMaker.Get(2),
                CashingDueDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                RequestDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Holders = new List<Holder>
                {
                    new Holder
                    {
                        IdCode = RandomGenerator.StringMaker.Get(),
                        IdType = RandomGenerator.IntegerMaker.Get(),
                        ShahabId = RandomGenerator.StringMaker.Get(16),
                    },
                    new Holder
                    {
                        IdCode = RandomGenerator.StringMaker.Get(),
                        IdType = RandomGenerator.IntegerMaker.Get(),
                        ShahabId = RandomGenerator.StringMaker.Get(16),
                    }
                },
            };
        }
    }
}
