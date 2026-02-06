CREATE OR REPLACE FUNCTION       Transaction."GETPODTRANSACTIONINFORMATION" (trxIds in Transaction.TransactionIdList_varray)
return Transaction.POD_TRANINFO_TABLETYPE
as  
    v_traninfoResult Transaction.POD_TRANINFO_TABLETYPE := Transaction.POD_TRANINFO_TABLETYPE(); 
   tranInfo_record POD_TRANINFO_TYPE := new POD_TRANINFO_TYPE(null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null) ;


BEGIN

  select  

  POD_TRANINFO_TYPE (UserId  ,
	 SourceToolId  ,
		Amount  ,
		ToolCode ,
		DestinationToolId  ,
		PaymentId  ,
		SettlementId  ,
		ReferenceNumber  ,
		SettlementStatus  ,
		to_char(CAST(donedate AS DATE) ,'MM/DD/YYYY hh:mm:ss')   ,
		TransactionId  ,
		TRUNC(IsSuccess ) ,
		Message  ,
		TRUNC( RsCode )  ,
		SettlementType ,
		DetailType)
   BULK   COLLECT INTO v_traninfoResult
   FROM    
(select * from(
	select c.*,row_number() over (partition by TransactionId order by insertdate desc) as position 
     from     Transaction.completesettlementtransactions c where issuccess=1 and transactiontype=10065 and TransactionId in 
     (SELECT COLUMN_VALUE FROM TABLE(trxIds))) pod where position=1);


   return v_traninfoResult;  
END;