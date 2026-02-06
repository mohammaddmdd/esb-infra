
namespace IPG.CommonLibrary.Ocp
{
    public enum InstallmentModifyAction
    {
        Add = 1,
        Delete = 2,
        Edit = 3
    }

    public enum InvoiceInfoTableName
    {
        PrimaryTransferData,
        InstallmentTransferData,
        PresettlmentTransferData,
        RefundTransferData,
        ReverseTransferData,
        InvoiceData
    }   
}
