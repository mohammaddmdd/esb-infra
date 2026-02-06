using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models.SubModels
{
    public class BlockedAccountsResult
    {
        public List<HokmByIdChequeResult> HokmByIdCheque { get; set; }

        public static BlockedAccountsResult Set(BlockedAccounts blockedAccounts)
        {
            if (blockedAccounts == null) return null;

            return new BlockedAccountsResult
            {
                HokmByIdCheque = blockedAccounts.HokmByIdCheque.Select(HokmByIdChequeResult.Set).ToList(),
            };
        }
    }
}
