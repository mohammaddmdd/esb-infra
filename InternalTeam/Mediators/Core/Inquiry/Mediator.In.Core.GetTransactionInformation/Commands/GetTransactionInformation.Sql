CREATE OR REPLACE function             GetTransactionInformation (trxId in VARCHAR)
return Transaction.TRANINFO_TABLETYPE
as  
    v_traninfoResult Transaction.TRANINFO_TABLETYPE := Transaction.TRANINFO_TABLETYPE(); 
   tranInfo_record Transaction.tranInfo_type :=new tranInfo_type(null,null,null,null,null) ;
   totalCount number :=0;
   state_var int :=0;
   trxKindStep  VARCHAR2(50);

BEGIN

Select count(*) into totalCount from  Transaction.Transactions  Where TransactionId = trxId;
     IF totalCount > 0 then
        begin

            Select TransactionKindStep,State into	trxKindStep , state_var  From Transaction.Transactions  Where TransactionId = trxId ;
           IF state_var = 1 or state_var = 5 then
             BEGIN
                   If trxKindStep = 'IssueDocument' then

                   Select	DocNumber ,
							CreateDateTime ,
							TransactionCode,
							 state_var    ,
							 trxKindStep     
                            into tranInfo_record.DocumentNumber,tranInfo_record.TransactionDate,tranInfo_record.TransactionCode, tranInfo_record.TransactionStatus,tranInfo_record.TransactionKind
				From	Transaction.IssueTransaction   
				Where	TransactionId = trxId and IsSuccess=1 and TransactionType= 10004 and rownum =1 ;

                    ELSIF trxKindStep = 'Satna' then

                    Select	CreateDateTime,
							TransactionCode,
							  state_var,
							 trxKindStep	
                           into tranInfo_record.TransactionDate,tranInfo_record.TransactionCode, tranInfo_record.TransactionStatus,tranInfo_record.TransactionKind
				From	Transaction.SatnaTransactions   
				Where	TransactionId = trxId and IsSuccess=1 and TransactionType=10007 and rownum =1;

                    ELSIF trxKindStep = 'Paya' then

                    Select	CreateDateTime As TransactionDate,
							TransactionCode,
							  state_var,
							   trxKindStep	
                             into tranInfo_record.TransactionDate,tranInfo_record.TransactionCode, tranInfo_record.TransactionStatus,tranInfo_record.TransactionKind
				From	Transaction.PayaTransactions   
				Where	TransactionId = trxId and IsSuccess=1 and TransactionType=10006 and rownum =1;
             ELSIF trxKindStep = 'CompleteSettlement' then

                    Select	CreateDateTime As TransactionDate,

							  state_var,toolcode
    into tranInfo_record.TransactionDate, tranInfo_record.TransactionStatus,tranInfo_record.TransactionKind
				From	Transaction.completesettlementtransactions   
				Where	TransactionId = trxId and IsSuccess=1 and rownum =1 ;
                    else
                    select trxKindStep ,state_var  into tranInfo_record.TransactionKind,tranInfo_record.TransactionStatus from dual;
                    end if;
            END;
          ELSE 

             if trxKindStep =  'CompleteSettlement' then
              SELECT case  when TOOLCODE= 'SETTLEMENT_TOOL_PAYA' then 'Paya'  when TOOLCODE='SETTLEMENT_TOOL_DEPOSIT'  then 'IssueDocument' when TOOLCODE='SETTLEMENT_TOOL_SATNA'
							 then 'Satna' else 'null' end as kind,state_var into tranInfo_record.TransactionKind,tranInfo_record.TransactionStatus from Transaction.completesettlementtransactions where TransactionId = trxId and rownum =1;
             else
            SELECT trxKindStep ,state_var   into tranInfo_record.TransactionKind,tranInfo_record.TransactionStatus from dual;
              end if;
         END IF;
        end;
     end if;
    select tranInfo_record bulk collect
into v_traninfoResult from dual;
   return v_traninfoResult;  
END;