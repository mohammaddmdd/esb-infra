namespace Mediator.Ex.Nix.Gomrok.WS97.Models;

public class InputRequest
{
    /// <summary>
    /// مبلغ باقی مانده
    /// </summary>
    public double? RemainingAmount { get; set; }

    /// <summary>
    /// شماره ضمانت نامه گمرک
    /// </summary>
    public string BankGuaranteeNo { get; set; }
}
