create or replace type   Transaction.POD_TRANINFO_TYPE as OBJECT(
 
UserId VARCHAR2(500)
, SourceToolId VARCHAR2(500)
, Amount VARCHAR2(500)
,ToolCode VARCHAR2(500)
,DestinationToolId VARCHAR2(300)
,PaymentId VARCHAR2(500)
,SettlementId VARCHAR2(500)
,RefferenceNumber VARCHAR2(500)
,SettlementStatus VARCHAR2(200)
,DoneDate VARCHAR2(100)
,TransactionId VARCHAR2(500)
,IsSuccess int
 ,Message NCLOB
,RsCode int
,SettlementType  VARCHAR2(500)
,DetailType VARCHAR2(500)
);

create or replace TYPE  Transaction.POD_TRANINFO_TABLETYPE is table of "POD_TRANINFO_TYPE";

create or replace type  Transaction.TransactionIdList_varray is varray(1000) of varchar2(4000 char);