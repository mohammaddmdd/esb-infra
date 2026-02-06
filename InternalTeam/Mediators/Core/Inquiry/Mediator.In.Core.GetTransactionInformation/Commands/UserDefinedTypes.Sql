create or replace type  Transaction.tranInfo_type as OBJECT(
DocumentNumber VARCHAR2(500)
, TransactionDate TimeStamp
, TransactionCode VARCHAR2(500)
,TransactionStatus int
,TransactionKind VARCHAR2(300)
);


create or replace type   Transaction.TRANINFO_TABLETYPE is table of Transaction.traninfo_type ;