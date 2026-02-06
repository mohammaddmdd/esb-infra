using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Models;
using Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Shareds;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ScoreUsage
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.ScoreUsage.Mediator>
    {
        #region Private Methods

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.Username] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.Password] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.IP] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.CurrentBranch] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var transaction = DispatcherMessage.Transactions.Last();
            var transactionObject = (ScoreUsageTransaction)transaction.TransactionObject;

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Username], actual.Elements("usecases").Select(x => x.Attribute("username").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Password], actual.Elements("usecases").Select(x => x.Attribute("password").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.IP], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.CurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).Single());
            Assert.Equal(DispatcherMessage.X_Www_Form_Urlencoded_Content, OutputRequestTest.Create(BaseRequestModelBuilder.ValidModel,
                 DispatcherMessage.ApiOptions[Settings.Username],
                 DispatcherMessage.ApiOptions[Settings.Password],
                 DispatcherMessage.ApiOptions[Settings.IP],
                 DispatcherMessage.ApiOptions[Settings.CurrentBranch],
                 transactionObject.TransactionId));
            Assert.Equal(BaseRequestModelBuilder.ValidModel.DepositNumber, transactionObject.DepositNumber);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.FileNumber, transactionObject.FileNumber);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.FromDate, transactionObject.FromDate);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.ToDate, transactionObject.ToDate);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.Score, transactionObject.Score);
            Assert.Equal(BaseRequestModelBuilder.ValidModel.TransactionId, transactionObject.TransactionId);
        }

        [Theory]
        [MemberData(nameof(FromDate.InvalidModel), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvalidFromDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ToDate.InvalidModel), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateInvalidToDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(DepositNumber.InvalidModel), MemberType = typeof(DepositNumber))]
        public async Task MediateInFlow_GenerateInavlidDepositNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(FileNumber.InvalidModel), MemberType = typeof(FileNumber))]
        public async Task MediateInFlow_GenerateInavlidFileNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(DepositLoanType.InvalidModel), MemberType = typeof(DepositLoanType))]
        public async Task MediateInFlow_GenerateInavlidDepositLoanType_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(DepositLoanName.InvalidModel), MemberType = typeof(DepositLoanName))]
        public async Task MediateInFlow_GenerateInavlidDepositLoanName_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(LoanTypeCode.InvalidModel), MemberType = typeof(LoanTypeCode))]
        public async Task MediateInFlow_GenerateInavlidLoanTypeCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ReturnTerm.InvalidModel), MemberType = typeof(ReturnTerm))]
        public async Task MediateInFlow_GenerateInavlidReturnTerm_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(LoanRate.InvalidModel), MemberType = typeof(LoanRate))]
        public async Task MediateInFlow_GenerateInavlidLoanRate_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(WaitingTerm.InvalidModel), MemberType = typeof(WaitingTerm))]
        public async Task MediateInFlow_GenerateInavlidWaitingTerm_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Score.InvalidModel), MemberType = typeof(Score))]
        public async Task MediateInFlow_GenerateInavlidScore_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(MaxLoanAmount.InvalidModel), MemberType = typeof(MaxLoanAmount))]
        public async Task MediateInFlow_GenerateInavlidMaxLoanAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(AmountCalculated.InvalidModel), MemberType = typeof(AmountCalculated))]
        public async Task MediateInFlow_GenerateInavlidAmountCalculated_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Location.InvalidModel), MemberType = typeof(Location))]
        public async Task MediateInFlow_GenerateInavlidLocation_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(TransactionId.InvalidModel), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInavlidTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
    }
}