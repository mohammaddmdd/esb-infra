using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Switch.AtmReportChanges.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"[{{""careStatus"":""{RandomGenerator.StringMaker.Get()}"",""relocationDate"":""20221017124929"",""code"":""{RandomGenerator.StringMaker.Get()}"",""configuration"":""{RandomGenerator.StringMaker.Get()}"",""contractType"":""{RandomGenerator.StringMaker.Get()}"",""groupTitle"":""{RandomGenerator.StringMaker.Get()}"",""description"":""{RandomGenerator.StringMaker.Get()}"",""bankName"":""{RandomGenerator.StringMaker.Get()}"",""regionTitle"":""{RandomGenerator.StringMaker.Get()}"",""ownerId"":""{RandomGenerator.StringMaker.Get()}1"",""enabled"":true,""ownerName"":""{RandomGenerator.StringMaker.Get()}"",""cashClass"":""{RandomGenerator.StringMaker.Get()}"",""antiSkimmer"":""{RandomGenerator.BoolMaker.Get()}"",""atmName"":""{RandomGenerator.StringMaker.Get()}"",""branchFirstATM"":""{RandomGenerator.BoolMaker.Get()}"",""camera"":""{RandomGenerator.StringMaker.Get()}"",""group"":""{RandomGenerator.StringMaker.Get()}"",""serialNumber"":""{RandomGenerator.StringMaker.Get()}"",""devicePlace"":""{RandomGenerator.StringMaker.Get()}"",""ip"":""{RandomGenerator.StringMaker.Get()}"",""installationDate"":""20221017124929"",""officeHours"":""{RandomGenerator.BoolMaker.Get()}"",""screenConverter"":""{RandomGenerator.StringMaker.Get()}"",""producer"":""{RandomGenerator.StringMaker.Get()}"",""atmModel"":""{RandomGenerator.StringMaker.Get()}"",""region"":""{RandomGenerator.StringMaker.Get()}"",""atmAddress"":""{RandomGenerator.StringMaker.Get()}"",""status"":""{RandomGenerator.StringMaker.Get()}"",""screenConverterString"":""{RandomGenerator.StringMaker.Get()}""}}]";
        }
        #endregion
        }
}