using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using System;
using System.Linq;

namespace ServiceBus.ApiGateway.Business.Helper
{
    internal static class ContradictionServiceQueryHelper
    {
        internal static IQueryable<Transaction> SetValidateCondition(this IQueryable<Transaction> transaction, ContradictionType contradictionType)
        {
            switch (contradictionType)
            {
                case ContradictionType.UnKownState:
                    return transaction.Where(m =>
                        m.State.HasValue &&
                        (
                            m.State.Value == TransactionState.InProgress ||
                            m.State.Value == TransactionState.Initial ||
                            m.State.Value == TransactionState.Unkown
                        )
                    );
                case ContradictionType.Success:
                    return transaction.Where(m =>
                        m.State.HasValue &&

                            m.State.Value == TransactionState.Success
                    );
                default:
                    return transaction.Where(m => 1 != 1);
            }
        }

        internal static IQueryable<Transaction> SetDateFilter(this IQueryable<Transaction> transaction, DateTime fromDate, DateTime toDate , int InsertCareDate)
        {
            return transaction.Where(m =>
                m.UpdatedDateTime >= fromDate &&
                m.UpdatedDateTime <= toDate && 
                m.InsertDate >= fromDate.AddDays(-InsertCareDate) &&
                m.InsertDate <= toDate

            );
        }

        internal static IQueryable<Transaction> SetPayaModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.PayaConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.PayaConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetSatnaModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.SatnaConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.SatnaConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetIssueDocumentModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.IssueDocumentConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.IssueDocumentConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetSiaghModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.SiaghConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.SiaghConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetPodPayaTransferModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.PodPayaTransferConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.PodPayaTransferConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetPayaApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&

                    m.EsbRequestZone.ToLower() == nameof(option.PayaConfig.Dmz).ToLower() &&
                    option.PayaConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||

                    m.EsbRequestZone.ToLower() == nameof(option.PayaConfig.Mz).ToLower() &&
                    option.PayaConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)

            );
        }

        internal static IQueryable<Transaction> SetSatnaApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&

                    m.EsbRequestZone.ToLower() == nameof(option.SatnaConfig.Dmz).ToLower() &&
                    option.SatnaConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||

                    m.EsbRequestZone.ToLower() == nameof(option.SatnaConfig.Mz).ToLower() &&
                    option.SatnaConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)

            );
        }

        internal static IQueryable<Transaction> SetIssueDocumentApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&

                    m.EsbRequestZone.ToLower() == nameof(option.IssueDocumentConfig.Dmz).ToLower() &&
                    option.IssueDocumentConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||

                    m.EsbRequestZone.ToLower() == nameof(option.IssueDocumentConfig.Mz).ToLower() &&
                    option.IssueDocumentConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)

            );
        }

        internal static IQueryable<Transaction> SetSiaghApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&

                    m.EsbRequestZone.ToLower() == nameof(option.SiaghConfig.Dmz).ToLower() &&
                    option.SiaghConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||

                    m.EsbRequestZone.ToLower() == nameof(option.SiaghConfig.Mz).ToLower() &&
                    option.SiaghConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)

            );
        }

        internal static IQueryable<Transaction> SetCardTransferModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.CardTransferConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.CardTransferConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetCardTransferApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&

                    m.EsbRequestZone.ToLower() == nameof(option.CardTransferConfig.Dmz).ToLower() &&
                    option.CardTransferConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||

                    m.EsbRequestZone.ToLower() == nameof(option.CardTransferConfig.Mz).ToLower() &&
                    option.CardTransferConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                     );
        }

        internal static IQueryable<Transaction> SetPodPayaTransferModuleApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&
                  (
                    (m.EsbRequestZone.ToLower() == nameof(option.PodPayaTransferConfig.Dmz).ToLower() &&
                    option.PodPayaTransferConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value))
                 ||
                    (m.EsbRequestZone.ToLower() == nameof(option.PodPayaTransferConfig.Mz).ToLower() &&
                    option.PodPayaTransferConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value))
                 )
            );
        }

        #region ReceiveInstallmentPod
        internal static IQueryable<Transaction> SetReceiveInstallmentPodModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.ReceiveInstallmentPodConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.ReceiveInstallmentPodConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }
        internal static IQueryable<Transaction> SetReceiveInstallmentPodModuleApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&
                  (
                    (m.EsbRequestZone.ToLower() == nameof(option.ReceiveInstallmentPodConfig.Dmz).ToLower() &&
                    option.ReceiveInstallmentPodConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value))
                 ||

                    (m.EsbRequestZone.ToLower() == nameof(option.ReceiveInstallmentPodConfig.Mz).ToLower() &&
                    option.ReceiveInstallmentPodConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value))
                 )
            );
        }

        internal static IQueryable<Transaction> SetLoanSettlementModuleApiConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                    option.LoanSettlementConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||
                    option.LoanSettlementConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)
            );
        }

        internal static IQueryable<Transaction> SetLoanSettlementModuleApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&
                  (
                    (m.EsbRequestZone.ToLower() == nameof(option.LoanSettlementConfig.Dmz).ToLower() &&
                    option.LoanSettlementConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value))
                 ||

                    (m.EsbRequestZone.ToLower() == nameof(option.LoanSettlementConfig.Mz).ToLower() &&
                    option.LoanSettlementConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value))
                 )
            );
        }

        internal static IQueryable<Transaction> SetIssueDocForPasargadToPodApiZoneConfig(this IQueryable<Transaction> transaction, ContradictionOption option)
        {
            return transaction.Where(m =>
                m.ModuleApiId.HasValue &&

                    m.EsbRequestZone.ToLower() == nameof(option.IssueDocForPasargadToPodConfig.Dmz).ToLower() &&
                    option.IssueDocForPasargadToPodConfig.Dmz.ModuleApiIds.Contains(m.ModuleApiId.Value)
                 ||

                    m.EsbRequestZone.ToLower() == nameof(option.IssueDocForPasargadToPodConfig.Mz).ToLower() &&
                    option.IssueDocForPasargadToPodConfig.Mz.ModuleApiIds.Contains(m.ModuleApiId.Value)

            );
        }



        #endregion
    }
}