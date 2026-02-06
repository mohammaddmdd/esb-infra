using System.Runtime.CompilerServices;
using Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Helpers;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Models;

public class OutputRequest
{
    public static string Create(InputRequest inputRequest,
         string username, string password, string ip, string currentBranch, ILogger logger)
    {
        string nationalityIdentifierHolder = "";
        string shahabCodeHolder = "";
        string customerTypeHolder = "";

        for (int i = 0; i < inputRequest.HolderCustomer.Count; i++)
        {

            nationalityIdentifierHolder += (i != 0 ? "#" + inputRequest.HolderCustomer[i].NationalityIdentifierHolder : inputRequest.HolderCustomer[i].NationalityIdentifierHolder);
            shahabCodeHolder += (i != 0 ? "#" + inputRequest.HolderCustomer[i].ShahabCodeHolder : inputRequest.HolderCustomer[i].ShahabCodeHolder);
            customerTypeHolder += (i != 0 ? "#" + inputRequest.HolderCustomer[i].CustomerTypeHolder : inputRequest.HolderCustomer[i].CustomerTypeHolder);
        }

        string nationalityIdentifierCarrier = "";
        string shahabCodeCarrier = "";
        string customerTypeCarrier = "";

        for (int i = 0; i < inputRequest.CarrierChequeInfo.Count; i++)
        {
            nationalityIdentifierCarrier += (i != 0 ? "#" + inputRequest.CarrierChequeInfo[i].NationalityIdentifierCarrier : inputRequest.CarrierChequeInfo[i].NationalityIdentifierCarrier);
            shahabCodeCarrier += (i != 0 ? "#" + inputRequest.CarrierChequeInfo[i].ShahabCodeCarrier : inputRequest.CarrierChequeInfo[i].ShahabCodeCarrier);
            customerTypeCarrier += (i != 0 ? "#" + inputRequest.CarrierChequeInfo[i].CustomerTypeCarrier : inputRequest.CarrierChequeInfo[i].CustomerTypeCarrier);
        }

        string xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                               <usecase name=""cashing-pod-electronic-cheque"" subsystem=""cheque"" pattern=""cashing-pod-electronic-cheque"" >
                                    <parameter type=""constant"" key=""sayadId"" value=""{inputRequest.SayadId}""/>
                                    <parameter type=""constant"" key=""fromIban"" value=""{inputRequest.FromIban}""/>
                                    <parameter type=""constant"" key=""holderIban"" value=""{inputRequest.HolderIban}""/>
                                    <parameter type=""constant"" key=""cashingDueDate"" value=""{inputRequest.CashingDueDate.ToString().ReplaceRegex("/", "", logger)}""/>
                                    <parameter type=""constant"" key=""holderDeposit"" value=""{inputRequest.HolderDeposit}""/>
                                    <parameter type=""constant"" key=""cashingAmount"" value=""{inputRequest.CashingAmount}""/>

                                    <parameter type=""constant"" key=""nationalityIdentifierHolder"" value=""{nationalityIdentifierHolder}""/>"" 
                                    <parameter type=""constant"" key=""shahabCodeHolder"" value=""{shahabCodeHolder}""/>"" 
                                    <parameter type=""constant"" key=""customerTypeHolder"" value=""{customerTypeHolder}""/>

                                  <parameter type=""constant"" key=""nationalityIdentifierCarrier"" value=""{nationalityIdentifierCarrier}""/>"" 
                                    <parameter type=""constant"" key=""shahabCodeCarrier"" value=""{shahabCodeCarrier}""/>"" 
                                    <parameter type=""constant"" key=""customerTypeCarrier"" value=""{customerTypeCarrier}""/>

                                    <parameter type=""constant"" key=""canBouncedCheque"" value=""{inputRequest.CanBouncedCheque}""/>
                                    
                                    ";


        xml += @"</usecase>
                </usecases>
            </list>";


        return xml;
    }
}