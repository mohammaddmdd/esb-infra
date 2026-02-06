namespace Mediator.Ex.In.Core.GetAccountInfoLight.Shared
{
    public enum AccountStatusType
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
