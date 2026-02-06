using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest TopicValidModel { get; }
        public static InputRequestModelTest DepositValidModel { get; }
        public static InputRequestModelTest AccountValidModel { get; }
        public static InputRequestModelTest VirtualBoxValidModel { get; }
        public static InputRequestModelTest BoxValidModel { get; }

        public static InputRequestModelTest TopicValidModelIsSpecial { get; }
        public static InputRequestModelTest TopicValidModelIsSpecialWithoutGateType { get; }
        public static InputRequestModelTest TopicValidModelIsSpecialWithGateType { get; }
        public static InputRequestModelTest DepositValidModelIsSpecial { get; }
        public static InputRequestModelTest AccountValidModelIsSpecial { get; }
        public static InputRequestModelTest VirtualBoxValidModelIsSpecial { get; }
        public static InputRequestModelTest BoxValidModelIsSpecial { get; }

        static BaseRequestModelBuilder()
        {
            TopicValidModel = BuildValidModel("TOPIC");
            DepositValidModel = BuildValidModel("DEPOSIT");
            AccountValidModel = BuildValidModel("ACCOUNT");
            VirtualBoxValidModel = BuildValidModel("VIRTUALBOX");
            BoxValidModel = BuildValidModel("BOX");

            TopicValidModelIsSpecial = BuildValidModelIsSpecial("TOPIC");
            TopicValidModelIsSpecialWithoutGateType = BuildValidModelIsSpecialWithoutGateType("TOPIC");
            TopicValidModelIsSpecialWithGateType = BuildValidModelIsSpecialWithGateType("TOPIC");
            DepositValidModelIsSpecial = BuildValidModelIsSpecial("DEPOSIT");
            AccountValidModelIsSpecial = BuildValidModelIsSpecial("ACCOUNT");
            VirtualBoxValidModelIsSpecial = BuildValidModelIsSpecial("VIRTUALBOX");
            BoxValidModelIsSpecial = BuildValidModelIsSpecial("BOX");
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, TopicValidModel.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, DepositValidModel.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, AccountValidModel.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, VirtualBoxValidModel.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, BoxValidModel.ToJson()),
                   };
            }
        }

        public static TheoryData<InputTest> SuccessModelIsSpecial
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, TopicValidModelIsSpecial.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, DepositValidModelIsSpecial.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, AccountValidModelIsSpecial.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, VirtualBoxValidModelIsSpecial.ToJson()),
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, BoxValidModelIsSpecial.ToJson()),
                                 };
            }
        }
        public static TheoryData<InputTest> SuccessModelIsSpecialWithoutGateType
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, TopicValidModelIsSpecialWithoutGateType.ToJson())

                };
            }
        }
        public static TheoryData<InputTest> SuccessModelIsSpecialWithGateType
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, TopicValidModelIsSpecialWithGateType.ToJson())

                };
            }
        }

        public static TheoryData<InputTest> InvalidAccountsModel
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, TopicValidModel.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, DepositValidModel.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, AccountValidModel.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, VirtualBoxValidModel.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, BoxValidModel.ToJson()),

                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, TopicValidModelIsSpecial.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, DepositValidModelIsSpecial.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, AccountValidModelIsSpecial.ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SourceAccountIsNotInValidAccountList.ToSafeInt() }, VirtualBoxValidModelIsSpecial.ToJson()),

                };
            }
        }


        private static InputRequestModelTest BuildValidModel(string documentItemType)
        {
            return new InputRequestModelTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                DocumentItemType = documentItemType,
                BranchCode = RandomGenerator.StringMaker.Get(),
                SourceAccount = RandomGenerator.StringMaker.Get(),
                SourceAmount = 10000,
                SourceComment = RandomGenerator.StringMaker.Get(),
                PersonnelCode = RandomGenerator.StringMaker.Get(),
                Creditors = new List<Creditor>
                {
                    new Creditor
                    {
                        DocumentItemType = documentItemType,
                        DestinationAccount = RandomGenerator.StringMaker.Get(),
                        DestinationAmount = 5000,
                        DestinationComment = RandomGenerator.StringMaker.Get(),
                        PersonnelCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        BranchCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                    },
                    new Creditor
                    {
                        DocumentItemType = documentItemType,
                        DestinationAccount = RandomGenerator.StringMaker.Get(),
                        DestinationAmount = 5000,
                        DestinationComment = RandomGenerator.StringMaker.Get(),
                        PersonnelCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        BranchCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                    },
                }
            };
        }

        private static InputRequestModelTest BuildValidModelIsSpecial(string documentItemType)
        {
            var isDeptor = RandomGenerator.BoolMaker.Get();
            var amount = RandomGenerator.LongMaker.Get();

            return new InputRequestModelTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                DocumentTitle = RandomGenerator.StringMaker.Get(),
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        DocumentItemType = documentItemType,
                        Comment = RandomGenerator.StringMaker.Get(),
                        IsoCode = RandomGenerator.StringMaker.Get(),
                        ItemSOC = RandomGenerator.StringMaker.Get(),
                        PersonnelCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        BranchCode = documentItemType == "TOPIC" || documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        AccountNumber = documentItemType == "BOX" ? string.Empty : documentItemType !="VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        IsDeptor = isDeptor,
                        Amount = amount,
                    },
                    new DocumentItem
                    {
                        DocumentItemType = documentItemType,
                        Comment = RandomGenerator.StringMaker.Get(),
                        IsoCode = RandomGenerator.StringMaker.Get(),
                        ItemSOC = RandomGenerator.StringMaker.Get(),
                        PersonnelCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        BranchCode = documentItemType == "TOPIC" || documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        AccountNumber = documentItemType == "BOX" ? string.Empty : documentItemType != "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        IsDeptor = !isDeptor,
                        Amount = amount
                    }
                }
            };
        }
        private static InputRequestModelTest BuildValidModelIsSpecialWithoutGateType(string documentItemType)
        {
            var isDeptor = RandomGenerator.BoolMaker.Get();

            return new InputRequestModelTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                DocumentTitle = RandomGenerator.StringMaker.Get(),
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        DocumentItemType = documentItemType,
                        Comment = RandomGenerator.StringMaker.Get(),
                        IsoCode = RandomGenerator.StringMaker.Get(),
                        ItemSOC = RandomGenerator.StringMaker.Get(),
                        PersonnelCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        BranchCode = documentItemType == "TOPIC" || documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        AccountNumber = documentItemType == "BOX" ? string.Empty : documentItemType !="VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        IsDeptor = isDeptor,
                        Amount = 0,
                         SequenceCounter= RandomGenerator.StringMaker.Get()
                     }
                }
            };
        }
        private static InputRequestModelTest BuildValidModelIsSpecialWithGateType(string documentItemType)
        {
            var isDeptor = RandomGenerator.BoolMaker.Get();

            return new InputRequestModelTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts("5163"),
                DocumentTitle = RandomGenerator.StringMaker.Get(),
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        DocumentItemType = documentItemType,
                        Comment = RandomGenerator.StringMaker.Get(),
                        IsoCode = RandomGenerator.StringMaker.Get(),
                        ItemSOC = RandomGenerator.StringMaker.Get(),
                        PersonnelCode = documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        BranchCode = documentItemType == "TOPIC" || documentItemType == "VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        AccountNumber = documentItemType == "BOX" ? string.Empty : documentItemType !="VIRTUALBOX" ? RandomGenerator.StringMaker.Get() : null,
                        IsDeptor = isDeptor,
                        Amount = 0,
                         SequenceCounter= RandomGenerator.StringMaker.Get(),
                         GateType=RandomGenerator.StringMaker.Get()
                     }
                }
            };
        }
    }
}
