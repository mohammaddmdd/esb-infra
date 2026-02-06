using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.CoreChannel
{
    public delegate bool SslValidationDelegate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error);

    public interface IProtocolMessage
    {
        string RequestUrl { get; set; }

        string MessageTemplateFolder { get; set; }

        int RequestTimeOut { get; set; }

        SslValidationDelegate CustomSslValidation { get; set; }

        string Username { get; set; }

        string Password { get; set; }

        string Branch { get; set; }

        string Ip { get; set; }

        IProtocolReturnMessage Process();
        Task<IProtocolReturnMessage> ProcessAsync();

        string GetDescriptionToLog();
    }
}
