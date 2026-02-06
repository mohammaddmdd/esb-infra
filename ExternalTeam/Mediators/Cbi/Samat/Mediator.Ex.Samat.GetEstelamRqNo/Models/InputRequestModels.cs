namespace Mediator.Ex.Samat.GetEstelamRqNo.Models;

public class InputRequest
{
    /// <summary>
    /// شناسه استعلام
    /// </summary>
    public string EstlmId { get; set; }

    /// <summary>
    /// شماره درخواست
    /// </summary>
    public string RequestNum { get; set; }

    /// <summary>
    /// کد بانک
    /// </summary>
    public string BankCode { get; set; }

    /// <summary>
    /// کد شعبه
    /// </summary>
    public string ShobeCode { get; set; }
}
