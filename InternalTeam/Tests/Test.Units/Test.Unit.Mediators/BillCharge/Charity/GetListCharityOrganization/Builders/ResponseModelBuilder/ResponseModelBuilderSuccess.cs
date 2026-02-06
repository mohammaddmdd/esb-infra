using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Builders.ResponseModelBuilder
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
            return $@"{{""Guid"":""esbfn9202207120919003334445555555555"",""RsCode"":0,""Error"":"""",""Packages"":""[
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":null}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":null}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":null}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":null}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":null,\""CompanyNameEn\"":null}},
{{\""CompanyCode\"":{RandomGenerator.IntegerMaker.Get()},\""CompanyName\"":\""{RandomGenerator.StringMaker.Get()}\"",\""CompanyNameEn\"":\""{RandomGenerator.StringMaker.Get()}\""}}]""}}";
        }
        #endregion
    }
}