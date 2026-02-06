using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder.Properties.Creditors;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder.Properties.DocumentItems;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Shared;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Core.IssueDocument.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.AuthSchema = string.Empty;
        }

        #region Creditors
        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.Creditors.BranchCode.InFlowInvalidData), MemberType = typeof(Builders.RequestModelBuilder.Properties.Creditors.BranchCode))]
        public async Task MediateInFlow_InvalidBranchCodeInCreditorsWhenDocumentItemTypeIsVirtualBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(DestinationAccount.InFlowInvalidData), MemberType = typeof(DestinationAccount))]
        public async Task MediateInFlow_InvalidDestinationAccountInCreditorsWhenDocumentItemTypeIsBoxOrVirtualBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(DestinationComment.InFlowInvalidData), MemberType = typeof(DestinationComment))]
        public async Task MediateInFlow_InvalidDestinationCommentInCreditors_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.Creditors.PersonnelCode.InFlowInvalidData), MemberType = typeof(Builders.RequestModelBuilder.Properties.Creditors.PersonnelCode))]
        public async Task MediateInFlow_InvalidPersonnelCodeInCreditors_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }
        #endregion

        #region DocumentItems
        [Theory]
        [MemberData(nameof(AccountNumber.InFlowInvalidData), MemberType = typeof(AccountNumber))]
        public async Task MediateInFlow_AccountNumberInDocumentItemIsNullOrEmptyWhenDocumentItemTypeIsNotBoxAndVirtualBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(Amount.InFlowInvalidData), MemberType = typeof(Amount))]
        public async Task MediateInFlow_InvalidAmountInDocumentItem_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.DocumentItems.BranchCode.InFlowInvalidData), MemberType = typeof(Builders.RequestModelBuilder.Properties.DocumentItems.BranchCode))]
        public async Task MediateInFlow_BranchCodeInDocumentItemIsNullOrEmptyWhenDocumentItemTypeIsVirtualBoxOrTopic_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(Comment.InFlowInvalidData), MemberType = typeof(Comment))]
        public async Task MediateInFlow_InvalidCommentInDocumentItem_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(DocumentItemType.InFlowInvalidData), MemberType = typeof(DocumentItemType))]
        public async Task MediateInFlow_InvalidDocumentItemTypeInDocumentItem_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(ItemSOC.InFlowInvalidData), MemberType = typeof(ItemSOC))]
        public async Task MediateInFlow_ItemSOCInDocumentItemIsNullOrEmptyWhenIsoCodeHasValue_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.PersonnelCode.InFlowInvalidData), MemberType = typeof(Builders.RequestModelBuilder.Properties.PersonnelCode))]
        public async Task MediateInFlow_PersonnelCodeIsNullOrEmptyWhenDocumentItemTypeIsVirtualBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }
        #endregion

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.BranchCode.InFlowInvalidData), MemberType = typeof(Builders.RequestModelBuilder.Properties.BranchCode))]
        public async Task MediateInFlow_BranchCodeIsNullOrEmptyWhenDocumentItemTypeIsVirtualBoxOrTopic_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(DocumentTitle.InFlowInvalidData), MemberType = typeof(DocumentTitle))]
        public async Task MediateInFlow_InvalidDocumentTitle_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilder.Properties.DocumentItems.PersonnelCode.InFlowInvalidData), MemberType = typeof(Builders.RequestModelBuilder.Properties.DocumentItems.PersonnelCode))]
        public async Task MediateInFlow_PersonnelCodeInDocumentItemIsNullOrEmptyWhenDocumentItemTypeIsVirtualBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(SourceAccount.InFlowInvalidData), MemberType = typeof(SourceAccount))]
        public async Task MediateInFlow_InvalidSourceAccountWhenDocumentItemTypeIsNotBoxAndVirtualBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(SourceAmount.InFlowInvalidData), MemberType = typeof(SourceAmount))]
        public async Task MediateInFlow_InvalidSourceAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(SourceComment.InFlowInvalidData), MemberType = typeof(SourceComment))]
        public async Task MediateInFlow_InvalidSourceComment_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_InvalidTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        #region BaseRequest
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.InvalidAccountsModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SourceAccountAndPersonnelCodeAreNotValid_ThrowsExceptionWithRsCode2122(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                DispatcherMessage.ValidAccounts = "1,2";
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                if (actual.ErrorList != null)
                {
                    var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                    if (!string.IsNullOrEmpty(errorPath))
                    {
                        Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    }
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("ShowDocumentNumber", DispatcherMessage.GetExtraValues().Keys);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var expectedOutputRequest = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<OutputRequestModelTest>();
            var actualInputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();
            actualInputRequest.FillDocumentType();

            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            Assert.Equal(expectedOutputRequest.Usecases.Username, mediatorOptions[Consts.CoreUsername]);
            Assert.Equal(expectedOutputRequest.Usecases.Password, mediatorOptions[Consts.CorePassword]);
            Assert.Equal(expectedOutputRequest.Usecases.Ip, mediatorOptions[Consts.CoreIp]);
            Assert.Equal(expectedOutputRequest.Usecases.CurrentBranch, mediatorOptions[Consts.CoreCurrentBranch]);
            Assert.Equal(expectedOutputRequest.Usecases.Usecase.TransactionId, actualInputRequest.TransactionId);

            var expectedItem = expectedOutputRequest.Usecases.Usecase.Request.Parameter.Single(p => p.Key == "item").Value;
            var debtorCommand = $@"{actualInputRequest.DocumentItemType},{(actualInputRequest.DocumentItemType.ToUpper() == "BOX" ? "-" : actualInputRequest.SourceAccount)},true,{actualInputRequest.SourceAmount}";
            var creditorCommand = string.Join("#", actualInputRequest.Creditors.Select(c => $"{c.DocumentItemType},{(c.DocumentItemType.ToUpper() == "BOX" ? "-" : c.DestinationAccount)},{c.IsDebtor},{c.DestinationAmount}"));
            var actualItem = $"{debtorCommand}#{creditorCommand}";
            Assert.Equal(expectedItem, actualItem);

            var expectedItemComment = expectedOutputRequest.Usecases.Usecase.Request.Parameter.Single(p => p.Key == "itemComment").Value;
            var creditorsComments = string.Join("#", actualInputRequest.Creditors.Select(c => c.DestinationComment));
            var actualItemComment = $"{actualInputRequest.SourceComment}#{creditorsComments}";
            Assert.Equal(expectedItemComment, actualItemComment);
            Assert.Equal(TransactionKind.IssueDocument.ToString(), DispatcherMessage.Transactions.First().DataKindName);
            Assert.Equal(Consts.CoreContentType, DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelIsSpecial), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataIsSpecial_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("ShowDocumentNumber", DispatcherMessage.GetExtraValues().Keys);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();

            Assert.Equal(mediatorOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CoreIp], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Element("usecases").Elements("usecase").Select(x => x.Attribute("transactionId").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DocumentTitle"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "comment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(mediatorOptions[Consts.CoreCurrentBranch], actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "branchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);

            var documentItems = inputTest.RequestBody.GetJsonStrPropValue("DocumentItem").JsonDeserialize<List<Models.DocumentItem>>();
            var item = new StringBuilder();
            var itemComment = new StringBuilder();

            foreach (var documentItem in documentItems)
            {
                var sectionByDocumentItemType = string.Empty;
                sectionByDocumentItemType = documentItem.DocumentItemType.ToUpper() switch
                {
                    "TOPIC" => $"{documentItem.AccountNumber}@{documentItem.BranchCode}",
                    "VIRTUALBOX" => $"{documentItem.BranchCode}@{documentItem.PersonnelCode}",
                    "BOX" => $"-",
                    _ => documentItem.AccountNumber,
                };
                item.Append($"{documentItem.DocumentItemType},{sectionByDocumentItemType},{documentItem.IsDeptor},{documentItem.Amount}#");
                itemComment.Append($"{documentItem.Comment}#");
            }

            var actualItem = actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "item").Select(x => x.Attribute("value")).FirstOrDefault().Value;
            Assert.Equal(item.ToString().TrimEnd('#'), actualItem);

            var actualItemComment = actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "itemComment").Select(x => x.Attribute("value")).FirstOrDefault().Value;
            Assert.Equal(itemComment.ToString().TrimEnd('#'), actualItemComment);

            Assert.Equal(TransactionKind.IssueDocument.ToString(), DispatcherMessage.Transactions.First().DataKindName);
            Assert.Equal(Consts.CoreContentType, DispatcherMessage.ContentType);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelIsSpecialWithoutGateType), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataIsSpecialWithoutGateType_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("ShowDocumentNumber", DispatcherMessage.GetExtraValues().Keys);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();

            Assert.Equal(mediatorOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CoreIp], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Element("usecases").Elements("usecase").Select(x => x.Attribute("transactionId").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DocumentTitle"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "comment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(mediatorOptions[Consts.CoreCurrentBranch], actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "branchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);

            var documentItems = inputTest.RequestBody.GetJsonStrPropValue("DocumentItem").JsonDeserialize<List<Models.DocumentItem>>();
            string docItem = String.Empty;
            foreach (var documentItem in documentItems)
            {
                docItem = @$"sequenceCounter={documentItem.SequenceCounter}$gateType=Esb#";
            }

            var actualDocumentItemExtraInfo = actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "documentItemExtraInfo").Select(x => x.Attribute("value")).FirstOrDefault().Value;
            Assert.Equal(docItem, actualDocumentItemExtraInfo);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelIsSpecialWithGateType), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataIsSpecialWithGateType_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("ShowDocumentNumber", DispatcherMessage.GetExtraValues().Keys);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();

            Assert.Equal(mediatorOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CoreIp], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(mediatorOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Element("usecases").Elements("usecase").Select(x => x.Attribute("transactionId").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DocumentTitle"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "comment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(mediatorOptions[Consts.CoreCurrentBranch], actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "branchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);

            var documentItems = inputTest.RequestBody.GetJsonStrPropValue("DocumentItem").JsonDeserialize<List<Models.DocumentItem>>();
            string docItem = String.Empty;
            foreach (var documentItem in documentItems)
            {
                docItem = @$"sequenceCounter={documentItem.SequenceCounter}$gateType={documentItem.GateType}$";
            }
            var actualDocumentItemExtraInfo = actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "documentItemExtraInfo").Select(x => x.Attribute("value")).FirstOrDefault().Value;
            Assert.Equal(docItem, actualDocumentItemExtraInfo);
        }
        #endregion
    }
}
