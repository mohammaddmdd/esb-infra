using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Extentions;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class DelegationRuleShortSrvResult
    {
        public long? Id { get; set; }

        public string Hash { get; set; }

        public bool? Active { get; set; }

        public decimal? Amount { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string Period { get; set; }

        public long? PeriodCount { get; set; }

        public string StartDate { get; set; }

        public string ExpireDate { get; set; }

        public UserSrvResult OwnerUser { get; set; }

        public GuildSrvResult OwnerGuild { get; set; }

        public string OwnerWallet { get; set; }

        public UserSrvResult User { get; set; }

        public List<GuildSrvResult> PermittedGuildList { get; set; }

        public List<BusinessSoftSrvResult> PermittedBusinessList { get; set; }

        public List<ProductShortSrvResult> PermittedProductList { get; set; }

        public bool? AllGuildsPermitted { get; set; }

        public bool? AllBusinessesPermitted { get; set; }

        public bool? AllProductsPermitted { get; set; }

        public CurrencySrvResult Currency { get; set; }

        public decimal? UsedAmount { get; set; }

        public decimal? RemainingAmount { get; set; }

        public DelegationRuleStatementSrvResult StatementSrv { get; set; }

        public bool? Transferred { get; set; }

        public UserSrvResult TargetUser { get; set; }

        public CreditBlockSrvResult CreditBlock { get; set; }

        public string UniqueId { get; set; }

        public string Name { get; set; }

        public bool? Default { get; set; }

        public static DelegationRuleShortSrvResult Set(DelegationRuleShortSrv response)
        {
            if (response == null)
                return null;

            return new DelegationRuleShortSrvResult
            {
                Id = response.Id,
                Hash = response.Hash,
                Active = response.Active,
                Amount = response.Amount,
                Description = response.Description,
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Period = response.Period,
                PeriodCount = response.PeriodCount,
                StartDate = response.StartDate.ToSafeStringDateTimeWithoutDefault(),
                ExpireDate = response.ExpireDate.ToSafeStringDateTimeWithoutDefault(),
                OwnerUser = UserSrvResult.Set(response.OwnerUser),
                OwnerGuild = GuildSrvResult.Set(response.OwnerGuild),
                OwnerWallet = response.OwnerWallet,
                User = UserSrvResult.Set(response.User),
                PermittedGuildList = response.PermittedGuildList?.Select(GuildSrvResult.Set).ToList(),
                PermittedBusinessList = response.PermittedBusinessList?.Select(BusinessSoftSrvResult.Set).ToList(),
                PermittedProductList = response.PermittedProductList?.Select(ProductShortSrvResult.Set).ToList(),
                AllGuildsPermitted = response.AllGuildsPermitted,
                AllBusinessesPermitted = response.AllBusinessesPermitted,
                AllProductsPermitted = response.AllProductsPermitted,
                Currency = CurrencySrvResult.Set(response.Currency),
                UsedAmount = response.UsedAmount,
                RemainingAmount=response.RemainingAmount,
                StatementSrv = DelegationRuleStatementSrvResult.Set(response.StatementSrv),
                Transferred = response.Transferred,
                TargetUser = UserSrvResult.Set(response.TargetUser),
                CreditBlock = CreditBlockSrvResult.Set(response.CreditBlock),
                UniqueId = response.UniqueId,
                Name = response.Name,
                Default = response.Default
            };
        }
    }
}
