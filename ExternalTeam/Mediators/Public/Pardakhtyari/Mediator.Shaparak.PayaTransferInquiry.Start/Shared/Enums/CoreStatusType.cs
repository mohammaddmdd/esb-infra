
namespace Mediator.Shaparak.PayaTransferInquiry.Start.Shared.Enums
{
    internal enum CoreStatusType
    {
        registered = 0,
        confirmed,
        deleted,
        rejected,
        sent,
        sent_recieved,
        centralbank_rejected,
        rct_sent_recieved,
        rct_sent,
        ict_rcvd,
        ict_acpt,
        ict_rjcd
    }
}
