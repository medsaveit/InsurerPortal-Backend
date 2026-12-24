-- Reference copy only (read via Dapper from C#; not executed by the app). Captured from production
-- for the Claims Audit page (InsurerPages/ViewClaimDoc.aspx). Do not edit without DBA approval.
-- Exec Usp_getInsurerClaimDetail '20250701B001RH01747','0','Dr.Nuzhat','INSHO'
CREATE Proc [dbo].[Usp_getInsurerClaimDetail]
(
 @FileNo  as varchar(30),
 @Flag as  char(2),
 @LoginID as varchar(100),
 @LoginType as varchar(100)
 )
as
 begin
   declare @bodo as varchar(20)
 declare @sql as varchar(max)

 IF EXISTS (select * from mimsclint1005 where (fileno=@FileNo or  POLNO = @FileNo or ICCLAIMNO= @FileNo) and CASHLESSREIMB=1)
 Begin

 SET @sql='SELECT MIMSCLINT1005.ICCLAIMNO,MIMSFINAPP1000.DEDUCTION,MIMSCLINT1005.memcode,MIMSCLM1000.CODENO as claimcodeno,MIMSCLINT1005.FILENO,MIMSCLINT1005.FILENO as FilesNo,MIMSCLINT1005.POLNO,MIMSCLINT1005.CARDNO,MIMSCLINT1005.MEMNAME,CONVERT(VARCHAR(10),MIMSCLINT1005.ADMINDATE,105)
 AS ADMINDATE,MIMSCLINT1005.NPNAME,MIMSCLINT1005.ESTCOST,NETAMT,CASE

 WHEN ISNULL(MIMSCLM1000.PRECA,'')=''0'' THEN ''Pending'' ELSE CASE WHEN MIMSCLM1000.PRECA=1 THEN ''Approved'' ELSE CASE WHEN MIMSCLM1000.PRECA=2 THEN ''Rejected''  ELSE CASE WHEN MIMSCLM1000.PRECA=3 THEN ''Query''  END END  END END AS Claimstatus,CLAIMFLOATCODE,''https://www.medsave.in/policy/'' +

 LTRIM(RTRIM(MIMSCLINT1005.misbrid)) +''/'' + REPLACE(ltrim(rtrim(MIMSCLINT1005.POLNO)),''/'',''-'') + ''.pdf''   as policycopy,

 case when ISNULL(MIMSINV1000.FILENO,'''')<>'''' and ISNULL(mimsclint1005.FileSent,0) = 0 then MIMSINV1000.REMARKS ELSE '''' END AS InvRemarks,
 case when ISNULL(MIMSINV1000.FILENO,'''')<>'''' and MIMSINV1000.PRECA = 1 then ''Approved''
 when ISNULL(MIMSINV1000.FILENO,'''')<>'''' and MIMSINV1000.PRECA = 2 then ''Rejected'' else '''' end as InvOpinion  ,MIMSCLINT1005.NPCODE ,MIMSINV1000.longitude,MIMSINV1000.latitude

 FROM MIMSCLINT1005 '
 if @LoginType='INSHO'
 begin
 SET @sql =@sql+ ' Inner join MIMSpol1000 on MIMSCLINT1005.Polno= MIMSpol1000.Polno  '
 End
 SET @sql =@sql+ ' left outer join MIMSCLM1000 ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO LEFT OUTER JOIN VIEWCHQ
 RIGHT OUTER JOIN MIMSFINAPP1000   ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO ON MIMSCLM1000.FILENO  = MIMSFINAPP1000.FILENO
 LEFT OUTER JOIN MIMSINV1000 on MIMSCLINT1005.FILENO = MIMSINV1000.FILENO WHERE'


 if @Flag ='0' --for File No.
  Begin
  set @sql  = @sql + ' MIMSCLINT1005.FILENO='''+@FileNo+''' and MIMSCLINT1005.RECTYPE=1 AND MIMSCLINT1005.CASHLESSREIMB in (1)  '
 End
 else if @Flag ='1'--for Policy No.
 Begin
  set @sql  = @sql + ' MIMSCLINT1005.POLNO='''+@FileNo+'''and MIMSCLINT1005.RECTYPE=1 AND MIMSCLINT1005.CASHLESSREIMB in (1)  '
 End

 else if @Flag ='2'--for IC Claim No.
 Begin
  set @sql  = @sql + ' MIMSCLINT1005.ICCLAIMNO='''+@FileNo+'''and MIMSCLINT1005.RECTYPE=1 AND MIMSCLINT1005.CASHLESSREIMB in (1)  '
 End


 if @LoginType='INSRO'
 begin
     if @LoginID='DLIHUB'
  begin

     set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,2) in (''27'',''21'',''51'',''22'',''24'',''25'',''26'',''23'')'
     end
  else if @LoginID='VADHUB'
  begin

     set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,2) in (''17'',''14'',''19'',''15'')'
     end
  else
  begin
     set @bodo=(select substring(BODOCODE,1,2) from MEDLOGIN where loginid=@LoginID)
     set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,2)='''+@bodo+''''
     end

 end
 else if @LoginType='INSHO'
 begin
 set @bodo=(select inscomp from MEDLOGIN where loginid=@LoginID)
 set  @sql=@sql + ' and  MIMSpol1000.INSCODe='''+@bodo+''''
 end
 else
 begin
 set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,6)='''+@LoginID+''''

 end

  set  @sql=@sql + ' and furcl=0 order by MIMSCLINT1005.fcdt desc    '
  END

  IF EXISTS (select * from mimsclint1005 where (fileno=@FileNo or  POLNO = @FileNo or ICCLAIMNO= @FileNo)  and CASHLESSREIMB=0)
 Begin
 -- Same shape as above, with CASHLESSREIMB in (0). Note: if a search value matches both a cashless
 -- and a reimbursement record, this second block overwrites @sql, so only the reimbursement query runs.
 SET @sql='SELECT MIMSCLINT1005.ICCLAIMNO ,MIMSFINAPP1000.DEDUCTION,MIMSCLINT1005.memcode,MIMSCLM1000.CODENO as claimcodeno,MIMSCLINT1005.FILENO,MIMSCLINT1005.FILENO as FilesNo,MIMSCLINT1005.POLNO,MIMSCLINT1005.CARDNO,MIMSCLINT1005.MEMNAME,CONVERT(VARCHAR(10),MIMSCLINT1005.ADMINDATE,105)
 AS ADMINDATE,MIMSCLINT1005.NPNAME,MIMSCLINT1005.ESTCOST,NETAMT,CASE

 WHEN ISNULL(MIMSCLM1000.PRECA,'''')=''0'' THEN ''Pending'' ELSE CASE WHEN MIMSCLM1000.PRECA=1 THEN ''Approved'' ELSE CASE WHEN MIMSCLM1000.PRECA=2 THEN ''Rejected''  ELSE CASE WHEN MIMSCLM1000.PRECA=3 THEN ''Query''  END END  END END AS Claimstatus,CLAIMFLOATCODE,''https://www.medsave.in/policy/'' +

 LTRIM(RTRIM(MIMSCLINT1005.misbrid)) +''/'' + REPLACE(ltrim(rtrim(MIMSCLINT1005.POLNO)),''/'',''-'') + ''.pdf''   as policycopy,

 case when ISNULL(MIMSINV1000.FILENO,'''')<>'''' and ISNULL(mimsclint1005.FileSent,0) = 0 then MIMSINV1000.REMARKS ELSE '''' END AS InvRemarks,
 case when ISNULL(MIMSINV1000.FILENO,'''')<>'''' and MIMSINV1000.PRECA = 1 then ''Approved''
 when ISNULL(MIMSINV1000.FILENO,'''')<>'''' and MIMSINV1000.PRECA = 2 then ''Rejected'' else '''' end as InvOpinion  ,MIMSCLINT1005.NPCODE ,MIMSINV1000.longitude,MIMSINV1000.latitude

 FROM MIMSCLINT1005 '
 if @LoginType='INSHO'
 begin
 SET @sql =@sql+ ' Inner join MIMSpol1000 on MIMSCLINT1005.Polno= MIMSpol1000.Polno  '
 End
 SET @sql =@sql+ ' left outer join MIMSCLM1000 ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO LEFT OUTER JOIN VIEWCHQ
 RIGHT OUTER JOIN MIMSFINAPP1000   ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO ON MIMSCLM1000.FILENO  = MIMSFINAPP1000.FILENO
 LEFT OUTER JOIN MIMSINV1000 on MIMSCLINT1005.FILENO = MIMSINV1000.FILENO WHERE'

 if @Flag ='0' --for File No.
  Begin
  set @sql  = @sql + ' MIMSCLINT1005.FILENO='''+@FileNo+''' and MIMSCLINT1005.RECTYPE=1 AND MIMSCLINT1005.CASHLESSREIMB in (0)  '
 End
 else if @Flag ='1'--for Policy No.
 Begin
  set @sql  = @sql + ' MIMSCLINT1005.POLNO='''+@FileNo+'''and MIMSCLINT1005.RECTYPE=1 AND MIMSCLINT1005.CASHLESSREIMB in (0)  '
 End

 else if @Flag ='2'--for IC Claim No.
 Begin
  set @sql  = @sql + ' MIMSCLINT1005.ICCLAIMNO='''+@FileNo+'''and MIMSCLINT1005.RECTYPE=1 AND MIMSCLINT1005.CASHLESSREIMB in (0)  '
 End

 if @LoginType='INSRO'
 begin
     if @LoginID='DLIHUB'
  begin

     set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,2) in (''27'',''21'',''51'',''22'',''24'',''25'',''26'',''23'')'
     end
  else if @LoginID='VADHUB'
  begin

     set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,2) in (''17'',''14'',''19'',''15'')'
     end
  else
  begin
     set @bodo=(select substring(BODOCODE,1,2) from MEDLOGIN where loginid=@LoginID)
     set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,2)='''+@bodo+''''
     end

 end
 else if @LoginType='INSHO'
 begin
 set @bodo=(select inscomp from MEDLOGIN where loginid=@LoginID)
 set  @sql=@sql + ' and  MIMSpol1000.INSCODe='''+@bodo+''''
 end
 else
 begin
 set  @sql=@sql + ' and  substring(MIMSCLINT1005.POLNO,1,6)='''+@LoginID+''''

 end

  set  @sql=@sql + ' and furcl=0 order by MIMSCLINT1005.fcdt desc    '
  END

 exec(@sql)
 print @sql
 end
