using Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models.SubModels;

namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models;

public class OutputRequest
{
    public string RequestId { get; set; }

    public string Owner { get; set; }

    public string Holder { get; set; }

    public string CertificateProfileTypeId { get; set; }

    public string ClientId { get; set; }

    public string CertificateAlias { get; set; }

    public string DataToBeSigned { get; set; }

    public string DataToBeDisplayed { get; set; }

    public string CallbackUrl { get; set; }

    public bool InstantCallback { get; set; }

    public List<InputSigner> Signers { get; set; }

    public static OutputRequest Create(InputRequest inputRequest, string callbackUrl)
    {
        if (inputRequest is null)
            return null;
        var idCode = string.IsNullOrWhiteSpace(inputRequest.IdCode) ? string.Empty : $"&{inputRequest.IdCode}";
        return new OutputRequest
        {
            CallbackUrl = $"{callbackUrl}{inputRequest.TrackingCode}{idCode}",
            InstantCallback = inputRequest.InstantCallback,
            CertificateAlias = inputRequest.CertificateAlias,
            CertificateProfileTypeId = inputRequest.CertificateProfileTypeId,
            ClientId = inputRequest.ClientId,
            DataToBeDisplayed = inputRequest.DataToBeDisplayed,
            DataToBeSigned = inputRequest.DataToBeSigned,
            Holder = inputRequest.Holder,
            Owner = inputRequest.Owner,
            RequestId = inputRequest.RequestId,
            Signers = inputRequest.Signers
        };
    }
}