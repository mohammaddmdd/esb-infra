namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Shared
{
    public enum AccountState
    {
        Active = 1,
        Stagnant,
        Block,
        Seizure,
        ActiveBlock,
        ActiveSeizure,
        StagnantBlock,
        StagnantSeizure,
        ClosedBy21Rule,
        ClosedByOtherReasons
    }
}
