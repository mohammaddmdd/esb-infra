namespace Mediator.Ex.Chakad.ChequeIssueInquiry.Models
{
    public class OutputRequest
    {
        public static string Create(string sayadIds)
        {
            var query =
                $@"
                    SELECT  
	                    C.TRANSACTIONID,
	                    C.SAYADID,                                                          
	                    C.ERRORCODE,	
	                    T.INSERTDATE AS REGISTERTRANSACTIONDATE,
	                    C.INSERTDATE AS TRANSACTIONDATE ,                                                         
	                    T.STATE AS TRANSACTIONSTATE,
	                    T.RESPONSEBODY AS ESBRESPONSEBODY				
                    FROM  [TRANSACTION].CHAKADCHEQUEISSUETRANSACTIONS C 
                        INNER JOIN [TRANSACTION].TRANSACTIONS T ON T.TRANSACTIONID = C.TRANSACTIONID 
                    WHERE 
	                    C.SAYADID IN ({sayadIds}) 
                        AND C.ID IN 
	                    (
		                    SELECT  MAX(CHEQUEISSUETRANS.ID) AS MAXID 
		                    FROM [TRANSACTION].CHAKADCHEQUEISSUETRANSACTIONS CHEQUEISSUETRANS
		                    WHERE CHEQUEISSUETRANS.SAYADID IN ({sayadIds})  
		                    GROUP BY CHEQUEISSUETRANS.TRANSACTIONID
                        )
                ";

            return query;
        }
    }
}
