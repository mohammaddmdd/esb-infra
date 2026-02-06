
namespace Mediator.Shaparak.PayaTransferInquiry.Start.Shared.Enums
{
    internal enum StatusType
    {
        Waiting = 0,
        SendingTransferCommand = 1,
        GetTheTransferConfirmations = 2,
        DeniedAtSource = 3,
        DeniedAtTarget = 4
    }
}
