using Mediator.Ex.Irma.BaseCustomerDetail.Shared;

namespace Mediator.Ex.Irma.BaseCustomerDetail.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest inputRequest, string jsonCBCTable, string username, string passwod)
        {
            if (inputRequest is null)
                return null;

            var irmaXml = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/""> 
                                <soap:Header>
                                  <UserDetails xmlns=""http://tempuri.org/"">
                                    <userName>{username}</userName>
                                    <password>{passwod}</password>
                                  </UserDetails>
                                </soap:Header>
                                <soap:Body>     
                                    <tem:SyncDBChanges>     
                                        <tem:bankId>{inputRequest.BankId}</tem:bankId>                                                      
                                        <tem:tableName>{MediatorConst.TableName}</tem:tableName>   
                                        <tem:jsonCBCTable>{jsonCBCTable}</tem:jsonCBCTable>    
                                    </tem:SyncDBChanges> 
                                </soap:Body>
                            </soap:Envelope>";

            return irmaXml;
        }
    }
}
