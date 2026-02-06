using System.Collections.Generic;
using Mediator.Pichak.ChequeRevoke;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.RequestModelBuilder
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
                RevokeDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                Revoker = new Revoker
                {
                    IdCode = RandomGenerator.StringMaker.Get(),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.Get(16),
                },
                RevokerAgent = new RevokerAgent
                {
                    IdCode = RandomGenerator.StringMaker.Get(),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.Get(16),
                }
            };
        }
    }
}
