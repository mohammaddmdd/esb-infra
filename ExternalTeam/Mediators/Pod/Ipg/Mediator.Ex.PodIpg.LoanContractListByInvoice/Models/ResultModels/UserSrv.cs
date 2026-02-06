namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class UserSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string SsoId { get; set; }
        public long? SsoIssuerCode { get; set; }
        public string ProfileImage { get; set; }
    }

    public class CreatorUserSrv : UserSrv
    {
        public static CreatorUserSrv Set(ResponseResultModels.CreatorUserSrv creatorUserSrv)
        {
            if (creatorUserSrv == null)
                return null;

            return new CreatorUserSrv()
            {
                Id = creatorUserSrv.Id,
                Name = creatorUserSrv.Name,
                ProfileImage = creatorUserSrv.ProfileImage,
                SsoId = creatorUserSrv.SsoId,
                SsoIssuerCode = creatorUserSrv.SsoIssuerCode
            };
        }
    }

    public class LoanPlanCreatorUserSrv : UserSrv
    {
        public static LoanPlanCreatorUserSrv Set(ResponseResultModels.LoanPlanCreatorUserSrv creatorUserSrv)
        {
            if (creatorUserSrv == null)
                return null;

            return new LoanPlanCreatorUserSrv()
            {
                Id = creatorUserSrv.Id,
                Name = creatorUserSrv.Name,
                ProfileImage = creatorUserSrv.ProfileImage,
                SsoId = creatorUserSrv.SsoId,
                SsoIssuerCode = creatorUserSrv.SsoIssuerCode
            };
        }
    }

    public class OwnerUserSrv : UserSrv
    {
        public static OwnerUserSrv Set(ResponseResultModels.OwnerUserSrv creatorUserSrv)
        {
            if (creatorUserSrv == null)
                return null;

            return new OwnerUserSrv()
            {
                Id = creatorUserSrv.Id,
                Name = creatorUserSrv.Name,
                ProfileImage = creatorUserSrv.ProfileImage,
                SsoId = creatorUserSrv.SsoId,
                SsoIssuerCode = creatorUserSrv.SsoIssuerCode
            };
        }
    }

    public class CashCardCommissionPayerUserSrv : UserSrv
    {
        public static CashCardCommissionPayerUserSrv Set(ResponseResultModels.CashCardCommissionPayerUserSrv creatorUserSrv)
        {
            if (creatorUserSrv == null)
                return null;

            return new CashCardCommissionPayerUserSrv()
            {
                Id = creatorUserSrv.Id,
                Name = creatorUserSrv.Name,
                ProfileImage = creatorUserSrv.ProfileImage,
                SsoId = creatorUserSrv.SsoId,
                SsoIssuerCode = creatorUserSrv.SsoIssuerCode
            };
        }
    }

    public class ContractRelatedUserUserSrv : UserSrv
    {
        public static ContractRelatedUserUserSrv Set(ResponseResultModels.ContractRelatedUserUserSrv creatorUserSrv)
        {
            if (creatorUserSrv == null)
                return null;

            return new ContractRelatedUserUserSrv()
            {
                Id = creatorUserSrv.Id,
                Name = creatorUserSrv.Name,
                ProfileImage = creatorUserSrv.ProfileImage,
                SsoId = creatorUserSrv.SsoId,
                SsoIssuerCode = creatorUserSrv.SsoIssuerCode
            };
        }
    }
}
