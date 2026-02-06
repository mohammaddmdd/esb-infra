create or replace function             GroupPaymentInquiry (p_transactionId in VARCHAR)
return groupPaymentInfo_Table
as  
    v_traninfoResult groupPaymentInfo_Table := groupPaymentInfo_Table(); 
   tranInfo_record groupPaymentInfo_record :=new groupPaymentInfo_record(null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null) ;
   v_totalInternalCommission number :=0;
   v_totalPayaCommission number :=0;
   v_totalSatnaCommission number :=0;
   v_error_desc varchar2(4000);
   v_totalSatnaAmount number :=0;
   v_totalPayaAmount number :=0;
   v_totalInternalAmount number :=0;
   v_countPaya number :=0;
   v_countSatna number :=0;
   v_countInternal number :=0;
   v_totalSatnaUnSuccessAmount number :=0;
   v_totalPayaUnSuccessAmount number :=0;
   v_totalInternalUnSuccessAmount number :=0;
   v_totalWaitingAmount number :=0;
   v_totalWaitingCount number :=0;
   v_totalValidCount number :=0;
   v_totalValidAmount number :=0;
   v_grppayment_view_Table grppayment_view_Table := grppayment_view_Table();
BEGIN


 FOR rec in(select ROWNUMBER  ,AMOUNT ,ERROR_DESCRIPTION  ,STATUS_Code ,FILE_IDENTIFIER ,PAYMENT_TYPE ,LAST_STATUS  ,TOTAL_INTERNAL_COMMISSION  ,SATNA_COMMISSION  ,PAYA_COMMISSION                    
                           FROM	GROUP_PAYMENT_SERVICE
                           WHERE	FILE_IDENTIFIER= p_transactionId) 
                LOOP v_grppayment_view_Table.EXTEND;
                v_grppayment_view_Table(v_grppayment_view_Table.COUNT):= grppayment_view_record(rec.ROWNUMBER,rec.AMOUNT,rec.ERROR_DESCRIPTION,rec.STATUS_Code,rec.FILE_IDENTIFIER,rec.PAYMENT_TYPE,rec.LAST_STATUS,rec.TOTAL_INTERNAL_COMMISSION,rec.SATNA_COMMISSION,rec.PAYA_COMMISSION);
                END LOOP;

 --select sum(amount),sum(PAYA_COMMISSION) as TotalPayaCommission into v_totalPayaAmount,v_totalPayaCommission FROM  table(v_grppayment_view_Table)
 --where  PAYMENT_TYPE='PAYA' and last_status='done' and status_code='ACH_CT_ACCEPTED_BY_RR';


 select count(*),sum(amount),sum(PAYA_COMMISSION) into v_countPaya,v_totalPayaAmount,v_totalPayaCommission FROM  table(v_grppayment_view_Table)
 where  PAYMENT_TYPE='PAYA' ;

 --select sum(amount),sum(SATNA_COMMISSION) as TotalSatnaCommission into v_totalSatnaAmount,v_totalSatnaCommission  FROM   table(v_grppayment_view_Table) 
 --where   PAYMENT_TYPE='SATNA' and last_status='done' and status_code ='C2C_PONIED_IN_CENTRAL_BANK';

  select count(*),sum(amount),sum(SATNA_COMMISSION) into v_countSatna,v_totalSatnaAmount,v_totalSatnaCommission FROM  table(v_grppayment_view_Table)
 where  PAYMENT_TYPE='SATNA' ;

 -- select sum(amount) into v_totalInternalAmount FROM  table(v_grppayment_view_Table) 
 --where   PAYMENT_TYPE='INTERNAL' and last_status='done';

   select count(*),sum(amount) into v_countInternal,v_totalInternalAmount FROM  table(v_grppayment_view_Table)
 where  PAYMENT_TYPE='INTERNAL' ;

  --select sum(amount) into v_totalSatnaUnSuccessAmount FROM  table(v_grppayment_view_Table) 
 --where   PAYMENT_TYPE='SATNA' and last_status in ('FAIL','CANCELED') or status_code in ('REJECTED_IN_BRANCH','REJECTED_IN_SATNA_BRANCH','REJECTED_CASH_RETURNED',
 --'SENT_TO_CENTER_AFTER_REJECTING_SEND','C2C_RECIEVED_REJECTED','C2C_REJECTED_IN_DEST_BANK','REJECTED_IN_BRANCH_REJECTED_CASH_RETURNED','REJECTED_IN_SATNA_BRANCH_REJECTED_CASH_RETURNED',
 --'C2C_REJECTED_IN_DEST_BANK_REJECTED_CASH_RETURNED','C2C_REJECTED_IN_CENTRAL_BANK') ;  

   --select sum(amount) into v_totalPayaUnSuccessAmount FROM  table(v_grppayment_view_Table) 
 --where   PAYMENT_TYPE='PAYA' and last_status in ('FAIL','CANCELED') or status_code in ('ACH_CT_REJECTED_BY_REJ_NOT_ISSUED','ACH_CT_REGISTER_AND_ERROR_STATE','ACH_CT_RACH_CT_REJECTED_BY_DEST_BANK_STATE_NOT_ISSUED',
 --'ACH_CT_REJECTED_BY_REJACH_CT_REJECTED_BY_DEST_BANK_STATE','ACH_CT_REJECTED_BY_REJ','ACH_CT_REJECTED_BY_RR','ACH_CT_CANCEL_IN_ACH_BRANCH_STATE','ACH_CT_CANCEL_STATE') ;  

   -- select sum(amount) into v_totalInternalUnSuccessAmount FROM  table(v_grppayment_view_Table) 
 --where   PAYMENT_TYPE='INTERNAL' and last_status in ('FAIL','CANCELED') ; 

     select sum(amount),count(*) into v_totalWaitingAmount,v_totalWaitingCount FROM  table(v_grppayment_view_Table) 
 where    last_status in ('TODO','INPROGRESS') or last_status in ('C2C_RECEIVED_INPROGRESS','C2C_WAITING_FOR_CONFIRM','INTERNAL_SATNA_REGISTERED_IN_BRANCH_AND_PAYED','C2C_SENT_TO_CENTRAL_BANK',
 'READY_TO_SEND_TO_CENTRAL_BANK','REGISTERED_IN_BRANCH','ACH_CT_WRITTEN_IN_FILE_STATE','ACH_CT_CONFIRM_IN_ACH_BRANCH_STATE') ;

 SELECT   TOTAL_BATCH_COMMISSION  into  v_totalInternalCommission 
   FROM   table(v_grppayment_view_Table)  where rownum=1 ;


  select   listagg('Line number ' || rownumber || ': ' || error_description,' - ') within group (order by rownumber,error_description) into v_error_desc   FROM   table(v_grppayment_view_Table) where error_description is not null  ;

select count(*),sum(amount) into v_totalValidCount,v_totalValidAmount from table(v_grppayment_view_Table) where last_status='DONE';
   select 
   v_totalPayaCommission  ,
   v_totalSatnaCommission ,
   v_totalInternalCommission,
   v_error_desc  ,
   v_totalSatnaAmount  ,
   v_totalPayaAmount  ,
   v_totalInternalAmount  ,
   v_countPaya  ,
   v_countSatna ,
   v_countInternal,
   v_totalPayaUnSuccessAmount ,
    v_totalSatnaUnSuccessAmount ,
   v_totalInternalUnSuccessAmount,
   v_totalWaitingAmount,
   v_totalWaitingCount,
   v_totalValidCount,
   v_totalValidAmount
   into  
   tranInfo_record.totalPayaCommission,
   tranInfo_record.totalSatnaCommission,
   tranInfo_record.totalInternalCommission,
   tranInfo_record.error_desc,
   tranInfo_record.totalSatnaAmount,
   tranInfo_record.totalPayaAmount,
   tranInfo_record.totalInternalAmount,
   tranInfo_record.countPaya,
   tranInfo_record.countSatna,
   tranInfo_record.countInternal,
   tranInfo_record.TotalUnSuccessPayaAmount ,
   tranInfo_record.TotalUnSuccessSatnaAmount ,
   tranInfo_record.TotalUnSuccessInternalAmount,
   tranInfo_record.TotalWaitingAmount,
   tranInfo_record.TotalWaitingCount,
   tranInfo_record.TotalValidCount,
   tranInfo_record.TotalValidAmount
   from dual;
   select tranInfo_record bulk collect
into v_traninfoResult from dual;
   return v_traninfoResult;  
END;