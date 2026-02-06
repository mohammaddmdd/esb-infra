using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response ValidBaseNullModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidBaseNullModel = BuildBaseNullModel();
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                ServiceRsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                FileNumbers = new List<ResponseFileNumbers>()
                {
                    new ResponseFileNumbers()
                    {
                        FileNumber = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        private static Response BuildBaseNullModel()
        {
            return new Response()
            {
                ServiceRsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ServiceRsCodeString = null,
                Message = null,
                FileNumbers = new List<ResponseFileNumbers>()
                {
                    new ResponseFileNumbers()
                    {
                        FileNumber = null
                    }
                }
            };
        }
    }
}