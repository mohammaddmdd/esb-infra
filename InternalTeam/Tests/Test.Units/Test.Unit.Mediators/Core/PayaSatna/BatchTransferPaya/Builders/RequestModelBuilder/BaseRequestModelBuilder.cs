using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Models;

namespace Test.Unit.Mediators.Core.PayaSatna.BatchTransferPaya.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModel ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequestModel BuildValidModel()
        {
            return new InputRequestModel()
            {
                FileContent = "MS4xMC4yMDEwLjIJMTA1MDQJMjA0CTIyCdi52YTbjCDYp9it2YXYr9uMCdio2KfYqNiqINmC2KjYtglJUjI3MDIyMDE4MDIwNTExMjQ1MjMyMDAwMQkxNDAxLzA5LzE5CTExMAoxLjEwLjIwMTAuMgkxMDUwNAkyMDUJMjIJ2LnZhNuMINin2K3Zhdiv24wJ2KjYp9io2Kog2YLYqNi2CUlSMjcwMjIwMTgwMjA1MTEyNDUyMzIwMDAxCTE0MDEvMDkvMTkKMS4xMC4yMDEwLjIJMTA1MDQJMjA2CTIyCdi52YTbjCDYp9it2YXYr9uMCdio2KfYqNiqINmC2KjYtglJUjI3MDIyMDE4MDIwNTExMjQ1MjMyMDAwMQkxNDAxLzA5LzE5CjEuMTAuMjAxMC4yCTEwNTA0CTIwNwkyMgnYudmE24wg2KfYrdmF2K/bjAnYqNin2KjYqiDZgtio2LYJSVIyNzAyMjAxODAyMDUxMTI0NTIzMjAwMDEJMTQwMS8wOS8xOQoxLjEwLjIwMTAuMgkxMDUwNAkyMDgJMjIJ2LnZhNuMINin2K3Zhdiv24wJ2KjYp9io2Kog2YLYqNi2CUlSMjcwMjIwMTgwMjA1MTEyNDUyMzIwMDAxCTE0MDEvMDkvMTkKMS4xMC4yMDEwLjIJMTA1MDQJMjA3CTIyCdi52YTbjCDYp9it2YXYr9uMCdio2KfYqNiqINmC2KjYtglJUjI3MDIyMDE4MDIwNTExMjQ1MjMyMDAwMQkxNDAxLzA5LzE5CjEuMTAuMjAxMC4yCTEwNTA0CTIwOAkyMgnYudmE24wg2KfYrdmF2K/bjAnYqNin2KjYqiDZgtio2LYJSVIyNzAyMjAxODAyMDUxMTI0NTIzMjAwMDEJMTQwMS8wOS8xOQoxLjEwLjIwMTAuMgkxMDUwNAkyMDcJMjIJ2LnZhNuMINin2K3Zhdiv24wJ2KjYp9io2Kog2YLYqNi2CUlSMjcwMjIwMTgwMjA1MTEyNDUyMzIwMDAxCTE0MDEvMDkvMTkKMS4xMC4yMDEwLjIJMTA1MDQJMjA4CTIyCdi52YTbjCDYp9it2YXYr9uMCdio2KfYqNiqINmC2KjYtglJUjI3MDIyMDE4MDIwNTExMjQ1MjMyMDAwMQkxNDAxLzA5LzE5CjEuMTAuMjAxMC4yCTEwNTA0CTIwNwkyMgnYudmE24wg2KfYrdmF2K/bjAnYqNin2KjYqiDZgtio2LYJSVIyNzAyMjAxODAyMDUxMTI0NTIzMjAwMDEJMTQwMS8wOS8xOQoxLjEwLjIwMTAuMgkxMDUwNAkyMDgJMjIJ2LnZhNuMINin2K3Zhdiv24wJ2KjYp9io2Kog2YLYqNi2CUlSMjcwMjIwMTgwMjA1MTEyNDUyMzIwMDAxCTE0MDEvMDkvMTk=",
                FileUniqueIdentifier = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
            };
        }
    }
}
