namespace Mediator.Ex.Newspaper.RemoveNationalId.Models
{
    public class OutputRequest
    {
        public static string Create(string username, string password, InputRequest inputRequest)
        {
            var xmlBody = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                             <soap:Header/>
                             <soap:Body>
                                 <tem:XmsRequest>
                                     <tem:requestData>
                                         <![CDATA[<request version=""1.0"">
                                     <userid>{username}</userid>
                                     <password>{password}</password>
                                     <action>RemoveNationalId</action>
                                     <body>
                                     <nid>{inputRequest.NationalId}</nid>   
                                     </body></request>]]>
                                     </tem:requestData>
                                 </tem:XmsRequest>
                             </soap:Body>
                         </soap:Envelope>";
            return xmlBody;
        }
    }
}
