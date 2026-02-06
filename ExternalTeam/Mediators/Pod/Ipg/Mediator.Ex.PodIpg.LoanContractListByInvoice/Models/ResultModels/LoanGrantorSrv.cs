namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanGrantorSrv
    {
        public long? Id { get; set; }
        public LoanGrantorBusinessSoftSrv Business { get; set; }
        public string SupplyAmountTypeCode { get; set; }
        public string SupplyAmountValue { get; set; }
        public bool? Enable { get; set; }
        public Guild Guild { get; set; }
        public InterestGuild InterestGuild { get; set; }
        public PenaltyGuild PenaltyGuild { get; set; }
    }

    public class LoanContractSoftLoanGrantorSrv : LoanGrantorSrv
    {
        public static LoanContractSoftLoanGrantorSrv Set(ResponseResultModels.LoanContractSoftLoanGrantorSrv loanGrantorSrv)
        {
            if (loanGrantorSrv == null)
                return null;

            return new LoanContractSoftLoanGrantorSrv()
            {
                Id = loanGrantorSrv.Id,
                Business = LoanGrantorBusinessSoftSrv.Set(loanGrantorSrv.Business),
                Enable = loanGrantorSrv.Enable,
                SupplyAmountTypeCode = loanGrantorSrv.SupplyAmountTypeCode,
                SupplyAmountValue = loanGrantorSrv.SupplyAmountValue,
                Guild = Guild.Set(loanGrantorSrv.Guild),
                InterestGuild = InterestGuild.Set(loanGrantorSrv.InterestGuild),
                PenaltyGuild = PenaltyGuild.Set(loanGrantorSrv.PenaltyGuild)
            };
        }
    }

    public class LoanContractLoanGrantorSrv : LoanGrantorSrv
    {
        public static LoanContractLoanGrantorSrv Set(ResponseResultModels.LoanContractLoanGrantorSrv loanGrantorSrv)
        {
            if (loanGrantorSrv == null)
                return null;

            return new LoanContractLoanGrantorSrv()
            {
                Id = loanGrantorSrv.Id,
                Business = LoanGrantorBusinessSoftSrv.Set(loanGrantorSrv.Business),
                Enable = loanGrantorSrv.Enable,
                SupplyAmountTypeCode = loanGrantorSrv.SupplyAmountTypeCode,
                SupplyAmountValue = loanGrantorSrv.SupplyAmountValue,
                Guild = Guild.Set(loanGrantorSrv.Guild),
                InterestGuild = InterestGuild.Set(loanGrantorSrv.InterestGuild),
                PenaltyGuild = PenaltyGuild.Set(loanGrantorSrv.PenaltyGuild)
            };
        }
    }

    #region GuildSrv

    public class GuildSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public GuildImageInfoSrv ImageInfo { get; set; }
        public bool? Selected { get; set; }
    }

    public class Guild : GuildSrv
    {
        public static Guild Set(ResponseResultModels.Guild guild)
        {
            if (guild == null)
                return null;

            return new Guild()
            {
                Id = guild.Id,
                Name = guild.Name,
                Code = guild.Code,
                ImageInfo = GuildImageInfoSrv.Set(guild.ImageInfo),
                Selected = guild.Selected
            };
        }
    }

    public class InterestGuild : GuildSrv
    {
        public static InterestGuild Set(ResponseResultModels.InterestGuild guild)
        {
            if (guild == null)
                return null;

            return new InterestGuild()
            {
                Id = guild.Id,
                Name = guild.Name,
                Code = guild.Code,
                ImageInfo = GuildImageInfoSrv.Set(guild.ImageInfo),
                Selected = guild.Selected
            };
        }
    }

    public class PenaltyGuild : GuildSrv
    {
        public static PenaltyGuild Set(ResponseResultModels.PenaltyGuild guild)
        {
            if (guild == null)
                return null;

            return new PenaltyGuild()
            {
                Id = guild.Id,
                Name = guild.Name,
                Code = guild.Code,
                ImageInfo = GuildImageInfoSrv.Set(guild.ImageInfo),
                Selected = guild.Selected
            };
        }
    }

    #endregion
}
