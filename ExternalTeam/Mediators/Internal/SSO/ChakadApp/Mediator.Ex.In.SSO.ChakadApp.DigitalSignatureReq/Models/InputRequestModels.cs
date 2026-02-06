using Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models.SubModels;

namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models;

public class InputRequest
{
    /// <summary>
    /// شناسه یکتا تراکنش
    /// </summary>
    public string RequestId { get; set; }

    /// <summary>
    /// کاربرامضاکننده
    /// </summary>
    public string Owner { get; set; }

    public string Holder { get; set; }

    public string CertificateProfileTypeId { get; set; }

    /// <summary>
    /// شناسه کلاینت
    /// </summary>
    public string ClientId { get; set; }

    public string CertificateAlias { get; set; }

    public string DataToBeSigned { get; set; }

    public string DataToBeDisplayed { get; set; }

    public bool InstantCallback { get; set; }

    public string AccessToken { get; set; }

    public string TrackingCode { get; set; }

    public string IdCode { get; set; }

    public List<InputSigner> Signers { get; set; }
}
