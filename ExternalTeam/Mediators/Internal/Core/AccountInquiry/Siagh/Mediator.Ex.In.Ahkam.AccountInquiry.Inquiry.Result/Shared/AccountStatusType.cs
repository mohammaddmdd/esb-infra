namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Shared
{
    public enum AccountStatusType
    {
        Active = 1, //0 active
        Stagnant, //8 راکد idle
        Block, // 1 block
        Seizure,
        ActiveBlock,
        ActiveSeizure,
        StagnantBlock, 
        StagnantSeizure,
        ClosedBy21Rule, 
        ClosedByOtherReasons
             //9 deleted


    }
}
