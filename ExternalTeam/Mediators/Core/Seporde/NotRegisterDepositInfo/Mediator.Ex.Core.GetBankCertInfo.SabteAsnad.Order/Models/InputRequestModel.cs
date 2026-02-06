using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Models
{
    public class InputRequest
    {
        [JsonProperty("certID")]
        public string CertID { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public async Task Validate(string cbiUsername, string cbiPassword, IRequestManager requestManager)
        {
            if (string.IsNullOrWhiteSpace(CertID))
            {
                var message = (await requestManager.GetResultMessageByRsCode((int)RsCodeType.CertificateCodeIsInappropriate)).FaMessage;
                throw new MediatorException(BankCertInfoConsts.InvalidCertId, (int)RsCodeType.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RespCodeType.InvalidCertID, BankCertInfoConsts.CertId, null, BankCertInfoConsts.CertId, message));
            }

            if (CertID.Length != 12)
            {
                var message = (await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidCertificateCode)).FaMessage;
                throw new MediatorException(BankCertInfoConsts.InvalidCertIdLength, (int)RsCodeType.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RespCodeType.InvalidCertID, BankCertInfoConsts.CertId, CertID, BankCertInfoConsts.CertId));
            }

            if (string.IsNullOrWhiteSpace(UserName) || UserName != cbiUsername)
                throw new MediatorException(BankCertInfoConsts.InvalidUsername, (int)RsCodeType.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RespCodeType.InvalidCredential, BankCertInfoConsts.Username, UserName, BankCertInfoConsts.Username));

            if (string.IsNullOrWhiteSpace(Password) || Password != cbiPassword)
                throw new MediatorException(BankCertInfoConsts.InvalidPassword, (int)RsCodeType.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RespCodeType.InvalidCredential, BankCertInfoConsts.Password, Password, BankCertInfoConsts.Password));
        }
    }
}
