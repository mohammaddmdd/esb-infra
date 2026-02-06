using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetDepositTypeList.Models
{
    public class ResultDataModel
    {
        public List<DepositTypeResultData> Result { get; set; }
        public static ResultDataModel Create(DepositTypeInfo response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.DepositTypeList?.DepositTypeDTO?.Select(x =>
                new DepositTypeResultData
                {
                    Id = x.Id,
                    AutomaticExtension = !string.IsNullOrEmpty(x.AutomaticExtension) ? x.AutomaticExtension.ToSafeBool() : null,
                    BankClaims = x.BankClaims,
                    BlockedAccountType = x.BlockedAccountType,
                    CanBeSupporter = !string.IsNullOrEmpty(x.CanBeSupporter) ? x.CanBeSupporter.ToSafeBool() : null,
                    CanOpenDeposit = !string.IsNullOrEmpty(x.CanOpenDeposit) ? x.CanOpenDeposit.ToSafeBool() : null,
                    CanOverWithdraw = !string.IsNullOrEmpty(x.CanOverWithdraw) ? x.CanOverWithdraw.ToSafeBool() : null,
                    CanSeenFromModernService = !string.IsNullOrEmpty(x.CanSeenFromModernService) ? x.CanSeenFromModernService.ToSafeBool() : null,
                    ClosedDepositIntDiff = x.ClosedDepositIntDiff,
                    DepositRight = !string.IsNullOrEmpty(x.DepositRight) ? x.DepositRight.ToSafeBool() : null,
                    HasIntroducer = !string.IsNullOrEmpty(x.HasIntroducer) ? x.HasIntroducer.ToSafeBool() : null,
                    HasOppositeTopics = !string.IsNullOrEmpty(x.HasOppositeTopics) ? x.HasOppositeTopics.ToSafeBool() : null,
                    HasSupporter = !string.IsNullOrEmpty(x.HasSupporter) ? x.HasSupporter.ToSafeBool() : null,
                    IntDiffCharge = x.IntDiffCharge,
                    IntDiffLocation = x.IntDiffLocation,
                    IntDiffSave = x.IntDiffSave,
                    InterestBlockAccountType = x.InterestBlockAccountType,
                    IsExternal = !string.IsNullOrEmpty(x.IsExternal) ? x.IsExternal.ToSafeBool() : null,
                    IsSpecial = !string.IsNullOrEmpty(x.IsSpecial) ? x.IsSpecial.ToSafeBool() : null,
                    IssueDepositPaper = !string.IsNullOrEmpty(x.IssueDepositPaper) ? x.IssueDepositPaper.ToSafeBool() : null,
                    IssuePassBook = !string.IsNullOrEmpty(x.IssuePassBook) ? x.IssuePassBook.ToSafeBool() : null,
                    MainAccountType = x.MainAccountType,
                    Number = x.Number,
                    SendInfoToSayah = x.SendInfoToSayah,
                    UnderLineCreditor = x.UnderLineCreditor,
                    UnderLineDebtor = x.UnderLineDebtor,
                    WithdrawRight = !string.IsNullOrEmpty(x.WithdrawRight) ? x.WithdrawRight.ToSafeBool() : null,
                    DepositTypeCurrencyInfos = x.DepositTypeCurrencyInfos != null
                    && x.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO != null
                    && x.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Count > 0
                    && x.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.FirstOrDefault().Currency != null
                    ? x.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Select(w => new DepositTypeCurrencyInfosResultData
                    {
                        Currency = w.Currency,
                    }).ToList() : null,
                    TransformationList = x.TransformationList != null && x.TransformationList?.DepositTypeTransformationInfoDTO.Count > 0 ? FillTransformationList(x.TransformationList?.DepositTypeTransformationInfoDTO) : null,
                    WithdrawTools = x.WithdrawTools?.CategoryElementVO != null && x.WithdrawTools.CategoryElementVO.Any() ? x.WithdrawTools?.CategoryElementVO?.Select(y => new WithdrawToolsResultData
                    {
                        Code = y?.Code,
                        Id = y?.Id,
                        Value = y?.Value,
                    }).ToList() : null,
                    HasVirtualCard = !string.IsNullOrEmpty(x.HasVirtualCard) ? x.HasVirtualCard.ToSafeBool() : null,
                    TreeRoot = x.TreeRoot,
                    ExtensibleDepositType = FillExtensibleDepositType(x.ExtensibleDepositType),
                    DepositOwnerType = x.DepositOwnerType,
                    UnClaimedAccountType = x.UnClaimedAccountType,
                    HasPersonnelSignature = !string.IsNullOrEmpty(x.HasPersonnelSignature) ? x.HasPersonnelSignature?.ToSafeBool() : null,
                    CreditLimit = x.CreditLimit,
                    IsGovernmental = !string.IsNullOrEmpty(x.IsGovernmental) ? x.IsGovernmental.ToSafeBool() : null,
                    ShababCode = x.ShababCode,
                    HasBorrowsBox = !string.IsNullOrEmpty(x.HasBorrowsBox) ? x.HasBorrowsBox.ToSafeBool() : null,
                    OldNumber = x.OldNumber,
                    ManualInterestPayment = !string.IsNullOrEmpty(x.ManualInterestPayment) ? x.ManualInterestPayment.ToSafeBool() : null,
                    CheckSurplusAccount = !string.IsNullOrEmpty(x.CheckSurplusAccount) ? x.CheckSurplusAccount.ToSafeBool() : null,
                    CanInstantiate = !string.IsNullOrEmpty(x.CanInstantiate) ? x.CanInstantiate.ToSafeBool() : null,
                    DefineDate = x.DefineDate,
                    HasInterest = !string.IsNullOrEmpty(x.HasInterest) ? x.HasInterest.ToSafeBool() : null,
                    HasReward = !string.IsNullOrEmpty(x.HasReward) ? x.HasReward.ToSafeBool() : null,
                    Name = x.Name,
                    Serial = x.Serial,
                    ValidityPeriod = x.ValidityPeriod,
                    DefaultCurrency = x.DefaultCurrency != null ? new CurrencyResultData
                    {
                        SwiftCode = x.DefaultCurrency?.SwiftCode,
                        Name = x.DefaultCurrency?.Name,
                        Id = x.DefaultCurrency?.Id,
                    } : null,
                    DeceasedAndIncapableAccountType = x.DeceasedAndIncapableAccountType,
                    UnCertainAccountType = x.UnCertainAccountType,
                    EnglishName = x.EnglishName,
                    StampCancelCharge = x.StampCancelCharge,
                    UpdateDate = x.UpdateDate,
                    Parent = FillParent(x.Parent),
                }).ToList(),
            };
        }
        private static List<DepositTypeTransformationInfo> FillTransformationList(List<DepositTypeTransformationInfoDTO> depositTypeTransformationInfo)
        {
            if (depositTypeTransformationInfo is null) return null;
            List<DepositTypeTransformationInfo> TransformationList = depositTypeTransformationInfo.Select(y => new DepositTypeTransformationInfo
            {
                From = y.From,
                To = y.To,
                Id = y.Id,
                TransferrableDepositType = FillTransferrableDepositType(y.TransferrableDepositType),
                DepositType = FillDepositType(y.DepositType),
            }).ToList();
            return TransformationList;
        }

        private static DepositTypeResultData FillDepositType(DepositTypeDTO depositType)
        {
            if (depositType is null) return null;
            return new DepositTypeResultData
            {
                Id = depositType.Id,
                AutomaticExtension = !string.IsNullOrEmpty(depositType.AutomaticExtension) ? depositType.AutomaticExtension?.ToSafeBool() : null,
                BankClaims = depositType.BankClaims,
                BlockedAccountType = depositType.BlockedAccountType,
                CanBeSupporter = !string.IsNullOrEmpty(depositType.CanBeSupporter) ? depositType.CanBeSupporter?.ToSafeBool() : null,
                CanOpenDeposit = !string.IsNullOrEmpty(depositType.CanOpenDeposit) ? depositType.CanOpenDeposit?.ToSafeBool() : null,
                CanOverWithdraw = !string.IsNullOrEmpty(depositType.CanOverWithdraw) ? depositType.CanOverWithdraw?.ToSafeBool() : null,
                CanSeenFromModernService = !string.IsNullOrEmpty(depositType.CanSeenFromModernService) ? depositType.CanSeenFromModernService?.ToSafeBool() : null,
                ClosedDepositIntDiff = depositType.ClosedDepositIntDiff,
                DepositRight = !string.IsNullOrEmpty(depositType.DepositRight) ? depositType.DepositRight?.ToSafeBool() : null,
                HasIntroducer = !string.IsNullOrEmpty(depositType.HasOppositeTopics) ? depositType.HasOppositeTopics?.ToSafeBool() : null,
                HasOppositeTopics = !string.IsNullOrEmpty(depositType.HasOppositeTopics) ? depositType.HasOppositeTopics?.ToSafeBool() : null,
                HasSupporter = !string.IsNullOrEmpty(depositType.HasSupporter) ? depositType.HasSupporter.ToSafeBool() : null,
                IntDiffCharge = depositType.IntDiffCharge,
                IntDiffLocation = depositType.IntDiffLocation,
                IntDiffSave = depositType.IntDiffSave,
                InterestBlockAccountType = depositType.InterestBlockAccountType,
                IsExternal = !string.IsNullOrEmpty(depositType.IsExternal) ? depositType.IsExternal.ToSafeBool() : null,
                IsSpecial = !string.IsNullOrEmpty(depositType.IsSpecial) ? depositType.IsSpecial.ToSafeBool() : null,
                IssueDepositPaper = !string.IsNullOrEmpty(depositType.IssueDepositPaper) ? depositType.IssueDepositPaper?.ToSafeBool() : null,
                IssuePassBook = !string.IsNullOrEmpty(depositType.IssuePassBook) ? depositType.IssuePassBook?.ToSafeBool() : null,
                MainAccountType = depositType.MainAccountType,
                Number = depositType.Number,
                SendInfoToSayah = depositType.SendInfoToSayah,
                UnderLineCreditor = depositType.UnderLineCreditor,
                UnderLineDebtor = depositType.UnderLineDebtor,
                WithdrawRight = !string.IsNullOrEmpty(depositType.WithdrawRight) ? depositType.WithdrawRight?.ToSafeBool() : null,
                DepositTypeCurrencyInfos = depositType.DepositTypeCurrencyInfos != null
                    && depositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO != null
                    && depositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Count > 0
                    && depositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.FirstOrDefault().Currency != null
                    ? depositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Select(w => new DepositTypeCurrencyInfosResultData
                    {
                        Currency = w.Currency,
                    }).ToList() : null,
                HasVirtualCard = !string.IsNullOrEmpty(depositType.HasVirtualCard) ? depositType.HasVirtualCard?.ToSafeBool() : null,
                DepositOwnerType = depositType.DepositOwnerType,
                UnClaimedAccountType = depositType.UnClaimedAccountType,
                OldNumber = depositType.OldNumber,
                ManualInterestPayment = !string.IsNullOrEmpty(depositType.ManualInterestPayment) ? depositType.ManualInterestPayment.ToSafeBool() : null,
                Name = depositType.Name,
                Serial = depositType.Serial,
                UpdateDate = depositType.UpdateDate,
                ValidityPeriod = depositType.ValidityPeriod,
                DefaultCurrency = depositType.DefaultCurrency != null ? new CurrencyResultData
                {
                    SwiftCode = depositType.DefaultCurrency?.SwiftCode,
                    Name = depositType.DefaultCurrency?.Name,
                    Id = depositType.DefaultCurrency?.Id,
                } : null,
                DeceasedAndIncapableAccountType = depositType.DeceasedAndIncapableAccountType,
                UnCertainAccountType = depositType.UnCertainAccountType,
                WithdrawTools = depositType.WithdrawTools?.CategoryElementVO != null && depositType.WithdrawTools?.CategoryElementVO.Count > 0 ? depositType.WithdrawTools?.CategoryElementVO?.Select(w => new WithdrawToolsResultData
                {
                    Code = w.Code,
                    Id = w.Id,
                    Value = w.Value,
                }).ToList() : null,
                HasPersonnelSignature = !string.IsNullOrEmpty(depositType.HasPersonnelSignature) ? depositType.HasPersonnelSignature?.ToSafeBool() : null,
                StampCancelCharge = depositType.StampCancelCharge,
                Parent = FillParent(depositType.Parent),
                ExtensibleDepositType = FillExtensibleDepositType(depositType.ExtensibleDepositType),
                CreditLimit = depositType.CreditLimit,
                IsGovernmental = !string.IsNullOrEmpty(depositType.IsGovernmental) ? depositType.IsGovernmental.ToSafeBool() : null,
                ShababCode = depositType.ShababCode,
                HasBorrowsBox = !string.IsNullOrEmpty(depositType.HasBorrowsBox) ? depositType.HasBorrowsBox.ToSafeBool() : null,
                CheckSurplusAccount = !string.IsNullOrEmpty(depositType.CheckSurplusAccount) ? depositType.CheckSurplusAccount.ToSafeBool() : null,
                CanInstantiate = !string.IsNullOrEmpty(depositType.CanInstantiate) ? depositType.CanInstantiate.ToSafeBool() : null,
                DefineDate = depositType.DefineDate,
                HasInterest = !string.IsNullOrEmpty(depositType.HasInterest) ? depositType.HasInterest.ToSafeBool() : null,
                HasReward = !string.IsNullOrEmpty(depositType.HasReward) ? depositType.HasReward.ToSafeBool() : null,
                EnglishName = depositType.EnglishName,
                TreeRoot = depositType.TreeRoot,
            };
        }

        private static DepositTypeResultData FillTransferrableDepositType(DepositTypeDTO transferrableDepositType)
        {
            if (transferrableDepositType is null) return null;
            return new DepositTypeResultData
            {
                Id = transferrableDepositType.Id,
                AutomaticExtension = !string.IsNullOrEmpty(transferrableDepositType.AutomaticExtension) ? transferrableDepositType.AutomaticExtension?.ToSafeBool() : null,
                BankClaims = transferrableDepositType.BankClaims,
                BlockedAccountType = transferrableDepositType.BlockedAccountType,
                CanBeSupporter = !string.IsNullOrEmpty(transferrableDepositType.CanBeSupporter) ? transferrableDepositType.CanBeSupporter?.ToSafeBool() : null,
                CanOpenDeposit = !string.IsNullOrEmpty(transferrableDepositType.CanOpenDeposit) ? transferrableDepositType.CanOpenDeposit.ToSafeBool() : null,
                CanOverWithdraw = !string.IsNullOrEmpty(transferrableDepositType.CanOverWithdraw) ? transferrableDepositType.CanOverWithdraw?.ToSafeBool() : null,
                CanSeenFromModernService = !string.IsNullOrEmpty(transferrableDepositType.CanSeenFromModernService) ? transferrableDepositType.CanSeenFromModernService?.ToSafeBool() : null,
                ClosedDepositIntDiff = transferrableDepositType.ClosedDepositIntDiff,
                DepositRight = !string.IsNullOrEmpty(transferrableDepositType.DepositRight) ? transferrableDepositType.DepositRight?.ToSafeBool() : null,
                HasIntroducer = !string.IsNullOrEmpty(transferrableDepositType.HasOppositeTopics) ? transferrableDepositType.HasOppositeTopics?.ToSafeBool() : null,
                HasOppositeTopics = !string.IsNullOrEmpty(transferrableDepositType.HasOppositeTopics) ? transferrableDepositType.HasOppositeTopics?.ToSafeBool() : null,
                HasSupporter = !string.IsNullOrEmpty(transferrableDepositType.HasSupporter) ? transferrableDepositType.HasSupporter.ToSafeBool() : null,
                IntDiffCharge = transferrableDepositType.IntDiffCharge,
                IntDiffLocation = transferrableDepositType.IntDiffLocation,
                IntDiffSave = transferrableDepositType.IntDiffSave,
                InterestBlockAccountType = transferrableDepositType.InterestBlockAccountType,
                IsExternal = !string.IsNullOrEmpty(transferrableDepositType.IsExternal) ? transferrableDepositType.IsExternal.ToSafeBool() : null,
                IsSpecial = !string.IsNullOrEmpty(transferrableDepositType.IsSpecial) ? transferrableDepositType.IsSpecial.ToSafeBool() : null,
                IssueDepositPaper = !string.IsNullOrEmpty(transferrableDepositType.IssueDepositPaper) ? transferrableDepositType.IssueDepositPaper?.ToSafeBool() : null,
                IssuePassBook = !string.IsNullOrEmpty(transferrableDepositType.IssuePassBook) ? transferrableDepositType.IssuePassBook?.ToSafeBool() : null,
                MainAccountType = transferrableDepositType.MainAccountType,
                Number = transferrableDepositType.Number,
                SendInfoToSayah = transferrableDepositType.SendInfoToSayah,
                UnderLineCreditor = transferrableDepositType.UnderLineCreditor,
                UnderLineDebtor = transferrableDepositType.UnderLineDebtor,
                WithdrawRight = !string.IsNullOrEmpty(transferrableDepositType.WithdrawRight) ? transferrableDepositType.WithdrawRight?.ToSafeBool() : null,
                DepositTypeCurrencyInfos = transferrableDepositType.DepositTypeCurrencyInfos != null
                    && transferrableDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO != null
                    && transferrableDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Count > 0
                    && transferrableDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.FirstOrDefault().Currency != null
                    ? transferrableDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Select(w => new DepositTypeCurrencyInfosResultData
                    {
                        Currency = w.Currency,
                    }).ToList() : null,
                HasVirtualCard = !string.IsNullOrEmpty(transferrableDepositType.HasVirtualCard) ? transferrableDepositType.HasVirtualCard?.ToSafeBool() : null,
                DepositOwnerType = transferrableDepositType.DepositOwnerType,
                UnClaimedAccountType = transferrableDepositType.UnClaimedAccountType,
                OldNumber = transferrableDepositType.OldNumber,
                ManualInterestPayment = !string.IsNullOrEmpty(transferrableDepositType.ManualInterestPayment) ? transferrableDepositType.ManualInterestPayment.ToSafeBool() : null,
                Name = transferrableDepositType.Name,
                DefaultCurrency = transferrableDepositType.DefaultCurrency != null ? new CurrencyResultData
                {
                    SwiftCode = transferrableDepositType.DefaultCurrency?.SwiftCode,
                    Name = transferrableDepositType.DefaultCurrency?.Name,
                    Id = transferrableDepositType.DefaultCurrency?.Id,
                } : null,
                Serial = transferrableDepositType.Serial,
                UpdateDate = transferrableDepositType.UpdateDate,
                ValidityPeriod = transferrableDepositType.ValidityPeriod,
                TreeRoot = transferrableDepositType.TreeRoot,
                DeceasedAndIncapableAccountType = transferrableDepositType.DeceasedAndIncapableAccountType,
                UnCertainAccountType = transferrableDepositType.UnCertainAccountType,
                WithdrawTools = transferrableDepositType.WithdrawTools?.CategoryElementVO != null && transferrableDepositType.WithdrawTools?.CategoryElementVO.Count > 0 ? transferrableDepositType.WithdrawTools?.CategoryElementVO?.Select(w => new WithdrawToolsResultData
                {
                    Code = w.Code,
                    Id = w.Id,
                    Value = w.Value,
                }).ToList() : null,
                HasPersonnelSignature = !string.IsNullOrEmpty(transferrableDepositType.HasPersonnelSignature) ? transferrableDepositType.HasPersonnelSignature?.ToSafeBool() : null,
                StampCancelCharge = transferrableDepositType.StampCancelCharge,
                Parent = FillParent(transferrableDepositType.Parent),
                ExtensibleDepositType = FillExtensibleDepositType(transferrableDepositType.ExtensibleDepositType),
                CreditLimit = transferrableDepositType.CreditLimit,
                IsGovernmental = !string.IsNullOrEmpty(transferrableDepositType.IsGovernmental) ? transferrableDepositType.IsGovernmental.ToSafeBool() : null,
                ShababCode = transferrableDepositType.ShababCode,
                HasBorrowsBox = !string.IsNullOrEmpty(transferrableDepositType.HasBorrowsBox) ? transferrableDepositType.HasBorrowsBox.ToSafeBool() : null,
                CheckSurplusAccount = !string.IsNullOrEmpty(transferrableDepositType.CheckSurplusAccount) ? transferrableDepositType.CheckSurplusAccount.ToSafeBool() : null,
                CanInstantiate = !string.IsNullOrEmpty(transferrableDepositType.CanInstantiate) ? transferrableDepositType.CanInstantiate.ToSafeBool() : null,
                DefineDate = transferrableDepositType.DefineDate,
                HasInterest = !string.IsNullOrEmpty(transferrableDepositType.HasInterest) ? transferrableDepositType.HasInterest.ToSafeBool() : null,
                HasReward = !string.IsNullOrEmpty(transferrableDepositType.HasReward) ? transferrableDepositType.HasReward.ToSafeBool() : null,
                EnglishName = transferrableDepositType.EnglishName,
            };
        }

        private static DepositTypeResultData FillExtensibleDepositType(DepositTypeDTO extensibleDepositType)
        {
            if (extensibleDepositType is null) return null;
            return new DepositTypeResultData
            {
                Id = extensibleDepositType.Id,
                AutomaticExtension = !string.IsNullOrEmpty(extensibleDepositType.AutomaticExtension) ? extensibleDepositType.AutomaticExtension.ToSafeBool() : null,
                BankClaims = extensibleDepositType.BankClaims,
                BlockedAccountType = extensibleDepositType.BlockedAccountType,
                CanBeSupporter = !string.IsNullOrEmpty(extensibleDepositType.CanBeSupporter) ? extensibleDepositType.CanBeSupporter?.ToSafeBool() : null,
                CanOpenDeposit = !string.IsNullOrEmpty(extensibleDepositType.CanOverWithdraw) ? extensibleDepositType.CanOverWithdraw.ToSafeBool() : null,
                CanOverWithdraw = !string.IsNullOrEmpty(extensibleDepositType.CanOverWithdraw) ? extensibleDepositType.CanOverWithdraw?.ToSafeBool() : null,
                CanSeenFromModernService = !string.IsNullOrEmpty(extensibleDepositType.CanSeenFromModernService) ? extensibleDepositType.CanSeenFromModernService?.ToSafeBool() : null,
                ClosedDepositIntDiff = extensibleDepositType.ClosedDepositIntDiff,
                DepositRight = !string.IsNullOrEmpty(extensibleDepositType.DepositRight) ? extensibleDepositType.DepositRight?.ToSafeBool() : null,
                HasIntroducer = !string.IsNullOrEmpty(extensibleDepositType.HasIntroducer) ? extensibleDepositType.HasIntroducer?.ToSafeBool() : null,
                HasOppositeTopics = !string.IsNullOrEmpty(extensibleDepositType.HasOppositeTopics) ? extensibleDepositType.HasOppositeTopics?.ToSafeBool() : null,
                HasSupporter = !string.IsNullOrEmpty(extensibleDepositType.HasSupporter) ? extensibleDepositType.HasSupporter.ToSafeBool() : null,
                IntDiffCharge = extensibleDepositType.IntDiffCharge,
                IntDiffLocation = extensibleDepositType.IntDiffLocation,
                IntDiffSave = extensibleDepositType.IntDiffSave,
                InterestBlockAccountType = extensibleDepositType.InterestBlockAccountType,
                IsExternal = !string.IsNullOrEmpty(extensibleDepositType.IsExternal) ? extensibleDepositType.IsExternal.ToSafeBool() : null,
                IsSpecial = !string.IsNullOrEmpty(extensibleDepositType.IsSpecial) ? extensibleDepositType.IsSpecial.ToSafeBool() : null,
                IssueDepositPaper = !string.IsNullOrEmpty(extensibleDepositType.IssueDepositPaper) ? extensibleDepositType.IssueDepositPaper?.ToSafeBool() : null,
                IssuePassBook = !string.IsNullOrEmpty(extensibleDepositType.IssuePassBook) ? extensibleDepositType.IssuePassBook?.ToSafeBool() : null,
                MainAccountType = extensibleDepositType.MainAccountType,
                Number = extensibleDepositType.Number,
                SendInfoToSayah = extensibleDepositType.SendInfoToSayah,
                UnderLineCreditor = extensibleDepositType.UnderLineCreditor,
                UnderLineDebtor = extensibleDepositType.UnderLineDebtor,
                WithdrawRight = !string.IsNullOrEmpty(extensibleDepositType.WithdrawRight) ? extensibleDepositType.WithdrawRight?.ToSafeBool() : null,
                DepositTypeCurrencyInfos = extensibleDepositType.DepositTypeCurrencyInfos != null
                    && extensibleDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO != null
                    && extensibleDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Count > 0
                    && extensibleDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.FirstOrDefault().Currency != null
                    ? extensibleDepositType.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Select(w => new DepositTypeCurrencyInfosResultData
                    {
                        Currency = w.Currency,
                    }).ToList() : null,
                HasVirtualCard = !string.IsNullOrEmpty(extensibleDepositType.HasVirtualCard) ? extensibleDepositType.HasVirtualCard?.ToSafeBool() : null,
                DepositOwnerType = extensibleDepositType.DepositOwnerType,
                UnClaimedAccountType = extensibleDepositType.UnClaimedAccountType,
                OldNumber = extensibleDepositType.OldNumber,
                ManualInterestPayment = !string.IsNullOrEmpty(extensibleDepositType.ManualInterestPayment) ? extensibleDepositType.ManualInterestPayment.ToSafeBool() : null,
                Name = extensibleDepositType.Name,
                Serial = extensibleDepositType.Serial,
                UpdateDate = extensibleDepositType.UpdateDate,
                ValidityPeriod = extensibleDepositType.ValidityPeriod,
                DefaultCurrency = extensibleDepositType.DefaultCurrency != null ? new CurrencyResultData
                {
                    SwiftCode = extensibleDepositType.DefaultCurrency?.SwiftCode,
                    Name = extensibleDepositType.DefaultCurrency?.Name,
                    Id = extensibleDepositType.DefaultCurrency?.Id,
                } : null,
                DeceasedAndIncapableAccountType = extensibleDepositType.DeceasedAndIncapableAccountType,
                UnCertainAccountType = extensibleDepositType.UnCertainAccountType,
                WithdrawTools = extensibleDepositType.WithdrawTools?.CategoryElementVO != null ? extensibleDepositType.WithdrawTools?.CategoryElementVO?.Select(w => new WithdrawToolsResultData
                {
                    Code = w.Code,
                    Id = w.Id,
                    Value = w.Value,
                }).ToList() : null,
                HasPersonnelSignature = !string.IsNullOrEmpty(extensibleDepositType.HasPersonnelSignature) ? extensibleDepositType.HasPersonnelSignature?.ToSafeBool() : null,
                StampCancelCharge = extensibleDepositType.StampCancelCharge,
                CreditLimit = extensibleDepositType.CreditLimit,
                IsGovernmental = string.IsNullOrEmpty(extensibleDepositType.IsGovernmental) ? extensibleDepositType.IsGovernmental.ToSafeBool() : null,
                ShababCode = extensibleDepositType.ShababCode,
                HasBorrowsBox = !string.IsNullOrEmpty(extensibleDepositType.HasBorrowsBox) ? extensibleDepositType.HasBorrowsBox.ToSafeBool() : null,
                CheckSurplusAccount = !string.IsNullOrEmpty(extensibleDepositType.CheckSurplusAccount) ? extensibleDepositType.CheckSurplusAccount.ToSafeBool() : null,
                CanInstantiate = !string.IsNullOrEmpty(extensibleDepositType.CanInstantiate) ? extensibleDepositType.CanInstantiate.ToSafeBool() : null,
                DefineDate = extensibleDepositType.DefineDate,
                HasInterest = !string.IsNullOrEmpty(extensibleDepositType.HasInterest) ? extensibleDepositType.HasInterest.ToSafeBool() : null,
                HasReward = !string.IsNullOrEmpty(extensibleDepositType.HasReward) ? extensibleDepositType.HasReward.ToSafeBool() : null,
                EnglishName = extensibleDepositType.EnglishName,
                Parent = FillParent(extensibleDepositType.Parent),
                ExtensibleDepositType = FillExtensibleDepositType(extensibleDepositType.ExtensibleDepositType),
                TreeRoot = extensibleDepositType.TreeRoot,
            };
        }

        private static DepositTypeResultData FillParent(DepositTypeDTO parent)
        {
            if (parent is null) return null;
            return new DepositTypeResultData
            {
                Id = parent.Id,
                AutomaticExtension = !string.IsNullOrEmpty(parent?.AutomaticExtension) ? parent.AutomaticExtension.ToSafeBool() : null,
                BankClaims = parent.BankClaims,
                BlockedAccountType = parent.BlockedAccountType,
                CanBeSupporter = !string.IsNullOrEmpty(parent?.CanBeSupporter) ? parent.CanBeSupporter?.ToSafeBool() : null,
                CanOpenDeposit = !string.IsNullOrEmpty(parent?.CanOpenDeposit) ? parent.CanOpenDeposit.ToSafeBool() : null,
                CanOverWithdraw = !string.IsNullOrEmpty(parent?.CanOverWithdraw) ? parent.CanOverWithdraw?.ToSafeBool() : null,
                CanSeenFromModernService = !string.IsNullOrEmpty(parent?.CanSeenFromModernService) ? parent.CanSeenFromModernService?.ToSafeBool() : null,
                ClosedDepositIntDiff = parent.ClosedDepositIntDiff,
                DepositRight = !string.IsNullOrEmpty(parent?.DepositRight) ? parent.DepositRight?.ToSafeBool() : null,
                HasIntroducer = !string.IsNullOrEmpty(parent?.HasOppositeTopics) ? parent.HasOppositeTopics?.ToSafeBool() : null,
                HasOppositeTopics = !string.IsNullOrEmpty(parent?.HasOppositeTopics) ? parent.HasOppositeTopics?.ToSafeBool() : null,
                HasSupporter = !string.IsNullOrEmpty(parent?.HasSupporter) ? parent.HasSupporter.ToSafeBool() : null,
                IntDiffCharge = parent.IntDiffCharge,
                IntDiffLocation = parent.IntDiffLocation,
                IntDiffSave = parent.IntDiffSave,
                InterestBlockAccountType = parent.InterestBlockAccountType,
                IsExternal = !string.IsNullOrEmpty(parent?.IsExternal) ? parent.IsExternal.ToSafeBool() : null,
                IsSpecial = !string.IsNullOrEmpty(parent?.IsSpecial) ? parent.IsSpecial.ToSafeBool() : null,
                IssueDepositPaper = !string.IsNullOrEmpty(parent?.IssueDepositPaper) ? parent.IssueDepositPaper?.ToSafeBool() : null,
                IssuePassBook = !string.IsNullOrEmpty(parent?.IssuePassBook) ? parent.IssuePassBook?.ToSafeBool() : null,
                MainAccountType = parent.MainAccountType,
                Number = parent.Number,
                SendInfoToSayah = parent.SendInfoToSayah,
                UnderLineCreditor = parent.UnderLineCreditor,
                UnderLineDebtor = parent.UnderLineDebtor,
                WithdrawRight = !string.IsNullOrEmpty(parent?.WithdrawRight) ? parent.WithdrawRight?.ToSafeBool() : null,
                DepositTypeCurrencyInfos = parent.DepositTypeCurrencyInfos != null
                    && parent.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO != null
                    && parent.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Count > 0
                    && parent.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.FirstOrDefault().Currency != null
                    ? parent.DepositTypeCurrencyInfos?.DepositTypeCurrencyInfoDTO.Select(w => new DepositTypeCurrencyInfosResultData
                    {
                        Currency = w.Currency,
                    }).ToList() : null,
                HasVirtualCard = !string.IsNullOrEmpty(parent?.HasVirtualCard) ? parent.HasVirtualCard?.ToSafeBool() : null,
                DepositOwnerType = parent.DepositOwnerType,
                UnClaimedAccountType = parent.UnClaimedAccountType,
                OldNumber = parent.OldNumber,
                ManualInterestPayment = !string.IsNullOrEmpty(parent?.ManualInterestPayment) ? parent.ManualInterestPayment.ToSafeBool() : null,
                Name = parent.Name,
                Serial = parent.Serial,
                UpdateDate = parent.UpdateDate,
                ValidityPeriod = parent.ValidityPeriod,
                DefaultCurrency = parent.DefaultCurrency != null ? new CurrencyResultData
                {
                    SwiftCode = parent.DefaultCurrency?.SwiftCode,
                    Name = parent.DefaultCurrency?.Name,
                    Id = parent.DefaultCurrency?.Id,
                } : null,
                DeceasedAndIncapableAccountType = parent.DeceasedAndIncapableAccountType,
                UnCertainAccountType = parent.UnCertainAccountType,
                WithdrawTools = parent.WithdrawTools?.CategoryElementVO != null ? parent.WithdrawTools?.CategoryElementVO?.Select(w => new WithdrawToolsResultData
                {
                    Code = w.Code,
                    Id = w.Id,
                    Value = w.Value,
                }).ToList() : null,
                HasPersonnelSignature = !string.IsNullOrEmpty(parent?.HasPersonnelSignature) ? parent.HasPersonnelSignature?.ToSafeBool() : null,
                StampCancelCharge = parent.StampCancelCharge,
                ExtensibleDepositType = FillExtensibleDepositType(parent.ExtensibleDepositType),
                CreditLimit = parent.CreditLimit,
                IsGovernmental = !string.IsNullOrEmpty(parent.IsGovernmental) ? parent.IsGovernmental.ToSafeBool() : null,
                ShababCode = parent.ShababCode,
                HasBorrowsBox = !string.IsNullOrEmpty(parent?.HasBorrowsBox) ? parent.HasBorrowsBox.ToSafeBool() : null,
                CheckSurplusAccount = !string.IsNullOrEmpty(parent?.CheckSurplusAccount) ? parent.CheckSurplusAccount.ToSafeBool() : null,
                CanInstantiate = !string.IsNullOrEmpty(parent?.CanInstantiate) ? parent.CanInstantiate.ToSafeBool() : null,
                DefineDate = parent.DefineDate,
                HasInterest = !string.IsNullOrEmpty(parent?.HasInterest) ? parent.HasInterest.ToSafeBool() : null,
                HasReward = !string.IsNullOrEmpty(parent?.HasReward) ? parent.HasReward.ToSafeBool() : null,
                EnglishName = parent.EnglishName,
                Parent = FillParent(parent.Parent),
                TreeRoot = parent.TreeRoot,
            };
        }
    }

    public class DepositTypeResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? AutomaticExtension { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BankClaims { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockedAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanBeSupporter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanOpenDeposit { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanOverWithdraw { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanSeenFromModernService { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ClosedDepositIntDiff { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? DepositRight { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasIntroducer { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasOppositeTopics { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasSupporter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IntDiffCharge { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IntDiffLocation { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IntDiffSave { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InterestBlockAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsExternal { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSpecial { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IssueDepositPaper { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IssuePassBook { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MainAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Number { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SendInfoToSayah SendInfoToSayah { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnderLineCreditor { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnderLineDebtor { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? WithdrawRight { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<DepositTypeTransformationInfo> TransformationList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasVirtualCard { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public TreeRoot TreeRoot { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepositOwnerType DepositOwnerType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnClaimedAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasPersonnelSignature { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? ManualInterestPayment { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Serial { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ValidityPeriod { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CurrencyResultData DefaultCurrency { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DeceasedAndIncapableAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnCertainAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        //public DepositTypeCurrencyInfosResultData DepositTypeCurrencyInfos { get; set; }
        public List<DepositTypeCurrencyInfosResultData> DepositTypeCurrencyInfos { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<WithdrawToolsResultData> WithdrawTools { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepositTypeResultData Parent { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepositTypeResultData ExtensibleDepositType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreditLimit { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsGovernmental { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ShababCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasBorrowsBox { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OldNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? CheckSurplusAccount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? CanInstantiate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DefineDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasInterest { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasReward { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EnglishName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StampCancelCharge { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateDate { get; set; }
    }

    public class DepositTypeCurrencyInfosResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Currency Currency { get; set; }
    }

    //public class DepositTypeCurrencyInfosResultData
    //{
    //    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    //    public DepositTypeCurrencyInfo DepositTypeCurrencyInfo { get; set; }
    //}

    //public class DepositTypeCurrencyInfo
    //    {
    //        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    //        public List<CurrencyResultData> Currency { get; set; }
    //    }
    public class CurrencyResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SwiftCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }

    public class StagnantInfoResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ActivationCost { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChargePeriod { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? DeductionIncluded { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DurationInDays { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FreeStorageDuration { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MinAllowedAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StorageCost { get; set; }
    }

    public class InterestTypeResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<OnAccountInterestsResultData> OnAccountInterests { get; set; }
    }
    public class OnAccountInterestsResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EndOfYearIntCred { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InterestName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string InterestSave { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OnAccountSrcAccountType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RecursiveInterest { get; set; }
    }

    public class DepositTypeTransformationInfo
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepositTypeResultData TransferrableDepositType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepositTypeResultData DepositType { get; set; }
    }

    public class WithdrawToolsResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }
}