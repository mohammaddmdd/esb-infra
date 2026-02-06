
using System.Collections.Generic;

namespace Mediator.Ex.Macna.GetCode.Models
{
    public class OutputRequest
    {
        internal static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>("trace", inputRequest.Trace.ToString()),
                    new KeyValuePair<string, string>("first_name", inputRequest.FirstName),
                    new KeyValuePair<string, string>("last_name", inputRequest.LastName),
                    new KeyValuePair<string, string>("father_name", inputRequest.FatherName),
                    new KeyValuePair<string, string>("national_code", inputRequest.NationalCode),
                    new KeyValuePair<string, string>("sex", inputRequest.Sex),
                    new KeyValuePair<string, string>("birth_certificate", inputRequest.BirthCertificate),
                    new KeyValuePair<string, string>("birth_city", inputRequest.BirthCity),
                    new KeyValuePair<string, string>("birth_issue_city", inputRequest.BirthIssueCity),
                    new KeyValuePair<string, string>("birth_date", inputRequest.BirthDate),
                    new KeyValuePair<string, string>("card_type", inputRequest.CardType.ToString()),
                    new KeyValuePair<string, string>("requested_credit", inputRequest.RequestedCredit.ToString()),
                    new KeyValuePair<string, string>("branch_code", inputRequest.BranchCode),
                    new KeyValuePair<string, string>("postal_code", inputRequest.PostalCode),
                    new KeyValuePair<string, string>("birth_certificate_serial", inputRequest.BirthCertificateSerial),
                    new KeyValuePair<string, string>("birth_certificate_serie", inputRequest.BirthCertificateSerie),
                    new KeyValuePair<string, string>("passport", inputRequest.Passport),
                    new KeyValuePair<string, string>("driving_licence", inputRequest.DrivingLicence)
                });
            return outputParams;
        }
    }
}
