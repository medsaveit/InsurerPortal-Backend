-- Insurer claim audit - flags: 1-5 same as status, 6=enrollment, 7=policy detail, 8=cashless, 9=claim dump, 10-11=detail
CREATE Proc [dbo].[usp_InsurerClaimAudit]
(
  @Flag varchar(10)='',
  @SearchBy varchar(20)='',
  @SearchType varchar(20)='',
  @Fromdt varchar(20)='',
  @Todt  varchar(20)='',
  @BODO varchar(20)='',
  @loginid varchar(50)='',
  @RO varchar(20)='',
  @LoginType  varchar(20)='' ,
  @CompanyCode varchar(30)='',
  @BRID  varchar(10)='' ,
  @PLANID  varchar(10)='',
  @PolNo varchar(40)='',
  @ICCLaimNo varchar(50)='',
  @NPName varchar(150)='',
  @PPNtype char(1)=null,
  @Fileno varchar(20)=''
)
as
begin
    declare @Sql varchar(max) ,@Sql1 varchar(max), @Fromdt1 varchar(20) , @Todt1 varchar(20)
    declare @ParentCompCode varchar(50) ,@Sector int =0 ,@grplogin varchar(50),@inscomp varchar(500) ,@bodocode varchar(50) ,@BRANCH varchar(50)
    set @Fromdt1=@Fromdt
    set @Todt1=@Todt
    set @Fromdt =''+@Fromdt+''+' 0:00'
    set @Todt =''+@Todt+''+' 23:59'

    if @Flag='11' --Select file detail
    begin
      SELECT ROW_NUMBER() over(order by  MIMSCLINT1005.FCDT) as SRNo,mimsclint1005.fileno as [File No] , MIMSCLINT1005.ClaimNO AS [CLAIM NO],MIMSCLINT1005.ICCLAIMNO as [IC ClaimNo], MIMSCLINT1005.POLNO AS [POLICY NO], MIMSCLINT1005.CARDNO AS [CARD NO],
   MIMSCLINT1005.MEMNAME AS [PATIENT NAME], MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
   convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],
   convert(varchar(20),MIMSCLINT1005.DISDATE ,103) AS  [DISCHARGE DATE],
   case when MIMSCLM1000.PRECA = 1 then 'Approved' else case when MIMSCLM1000.PRECA = 2 then 'Rejected'  else  case when MIMSCLM1000.PRECA = 3 then 'Query' else 'Pending'  end  end end AS [STATUS]

  FROM MIMSCLINT1005  LEFT OUTER JOIN MIMSCLM1000  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
  INNER JOIN  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID  and MIMSUN1000.AUTHORISE=1 and MIMSUN1000.OFFTYPE not like '%reg%'
   LEFT  OUTER JOIN MIMSFINAPP1000  ON  MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
   LEFT  OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
   inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
   left outer join MIMSCorpMaster corp on corp.polno=MIMSPOL1000.polno
   inner join IMENCAREP1000 E  on  NPCODE=CAREPROVIDERCODE
  and MIMSCLINT1005.CASHLESSREIMB=1 and RECTYPE=1
   where MIMSCLINT1005.FILENO=@Fileno
    end


    if @Flag='1' --Select and Bind Coompany
    begin


 select @ParentCompCode= inscomp,@Sector=Sector, @grplogin=grplogin,@bodocode=bodocode  from medlogin where loginid =@loginid

 select distinct(unname) as companyname,ParentCompCode from MIMSUN1000 where ParentCompCode=@ParentCompCode
 and   ParentCompCode is not null  order by unname

 select Sector,inscomp,grplogin,bodocode,substring(bodocode, 1,2) AS RO, substring(bodocode, 1,4) AS DO, substring(bodocode, 1,6) AS BO,BRANCH
 ,PRODPLAN as PlanId
 from medlogin where loginid =@loginid
 end

 else if @Flag='2' --Select and Bind RO
 begin

      if @BODO='500000'
      begin
      select (offcode + ' : ' + sname) as RONAME,  sname,parentcompcode,offcode from MIMSUN1000
      where offtype like '%Regional%Office%' and substring(OFFCODE, 1,2) = @RO and parentcompcode = @CompanyCode and authorise=1  AND BRID=@BRID
      end
      else if @BODO='220000' and @LoginType='INSPR'
      begin
      select (offcode + ' : ' + sname) as RONAME,  sname,parentcompcode,offcode from MIMSUN1000
      where offtype like '%Regional%Office%' and substring(OFFCODE, 1,2) = @RO and parentcompcode = @CompanyCode and authorise=1
      end
      else if @LoginType='INSHO'
      begin
       select (offcode + ' : ' + sname) as RONAME,  sname,parentcompcode,offcode from MIMSUN1000 where offtype like '%Regional%Office%'
       and parentcompcode COLLATE Latin1_General_CI_AS  in (select inscomp from MEDLOGIN where LOGINID=@loginid) and authorise=1 --AND BRID=@BRID
      end
      else if  len(@BODO)!=6
      begin
      select (offcode + ' : ' + sname) as RONAME,  sname,parentcompcode,offcode from MIMSUN1000 where offtype like '%Regional%Office%'
      and parentcompcode = @CompanyCode and authorise=1 AND BRID=@BRID
      end

      else
      begin
      select (offcode + ' : ' + sname) as RONAME,  sname,parentcompcode,offcode from MIMSUN1000 where offtype like '%Regional%Office%'
      and substring(OFFCODE, 1,2) = @RO and parentcompcode = @CompanyCode and authorise=1 AND BRID=@BRID
      end


  end
    else if @Flag='3' --Select and Bind BODO
  begin

      set @Sql=' select (brid + '' : '' + offcode + '' : '' + sname) as BODOCNAME from MIMSUN1000 where (offtype=''Branch Office'' or offtype=''Divisional Office'')
      and parentcompcode = '''+@CompanyCode+''' and authorise=1 and (ISNULL(unstatus,'''')='''' or UNSTATUS<>''C'') '
      if @LoginType='INSRO'
      begin
      set @Sql= @Sql+' and substring(offcode,1,2) = '''+substring(@BODO,1,2)+'''  and BRID='''+@BRID+''''
      end
      else if  @LoginType='INSDO'
      begin
      set @Sql= @Sql+' and substring(offcode,1,4) = '''+substring(@BODO,1,4)+'''  and BRID='''+@BRID+''''
      end
      else if  @LoginType='INSHO'
      begin
      set @Sql= @Sql+' and substring(offcode,1,2) = '''+substring(@RO,1,2)+''''
      end
      else if  @LoginType='INSBO'
      begin
      set @Sql= @Sql+' and substring(offcode,1,6) = '''+substring(@BODO,1,6)+'''  and BRID='''+@BRID+''''
      end
      print (@Sql)
      exec (@Sql)
    end
     else if @Flag='4' --Select and Bind Claims Detail
  begin
  if @SearchType in ('In')
  begin
   set @Sql=' SELECT ROW_NUMBER() over(order by  MIMSCLINT1005.FCDT) as SRNo,mimsclint1005.fileno as [File No] , MIMSCLINT1005.ClaimNO AS [CLAIM NO],MIMSCLINT1005.ICCLAIMNO as [IC ClaimNo], MIMSCLINT1005.POLNO AS [POLICY NO], MIMSCLINT1005.CARDNO AS [CARD NO],
   MIMSCLINT1005.MEMNAME AS [PATIENT NAME], MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
   convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],
   convert(varchar(20),MIMSCLINT1005.DISDATE ,103) AS  [DISCHARGE DATE],
   case when MIMSCLM1000.PRECA = 1 then ''Approved'' else case when MIMSCLM1000.PRECA = 2 then ''Rejected''  else  case when MIMSCLM1000.PRECA = 3 then ''Query'' else ''Pending''  end  end end AS [STATUS],

   MIMSCLINT1005.ESTCOST  AS [AMOUNT CLAIMED],isnull(MIMSFINAPP1000.NETAMT,0) AS [AMOUNT APPROVED],case when MIMSFINAPP1000.FLOATDT=''01/01/1900'' then '''' else convert(varchar(20),MIMSFINAPP1000.FLOATDT ,103) end  AS [APPROVED DATE],
   convert(varchar(20),VIEWCHQ.CHQDATE ,103) AS  [UTR DATE], isnull(VIEWCHQ.CHQNO,'' '')  AS [UTR NO],
   case when isnull(mimsclm1000.Disease,'' '')= ''''  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as DISEASE, isnull(MIMSCLINT1005.npname,'' '')  as  HOSPITAL
   ,case when isnull(corp.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type],MIMSCLINT1005.NPNAME,'''' as [Liability Amt],MIMSCLINT1005.MEMCODE,MIMSCLINT1005.ClaimCODENO,MIMSCLINT1005.CODENO,convert(char,MIMSCLINT1005.FromDt,103) as PolFROM,convert(char,MIMSCLINT1005.MATDT,103) as MATDT,case when E.PPN=1 then ''PPN Network'' else ''Non-PPN Network'' end as PPN,
    MIMSFINAPP1000.DEDUCTION
   FROM MIMSCLINT1005  LEFT OUTER JOIN MIMSCLM1000  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
   INNER JOIN  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID  and MIMSUN1000.AUTHORISE=1 and MIMSUN1000.OFFTYPE not like ''%reg%''
   LEFT  OUTER JOIN MIMSFINAPP1000  ON  MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
   LEFT  OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
   inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
   left outer join MIMSCorpMaster corp on corp.polno=MIMSPOL1000.polno
   inner join IMENCAREP1000 E  on  NPCODE=CAREPROVIDERCODE
   '
     set @Sql= @Sql+ ' WHERE  MIMSFINAPP1000.FLOATDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '
   if @PLANID =''
   begin
    if @BODO='All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO='All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO='All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end

    else if @BODO<>'All' and @LoginType='INSRO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO<>'All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSHO' and @RO<>''
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end

    else if @RO<>''
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 2)= '''+ @RO+''')  '
    end

   end
   else
   begin
   set @Sql= @Sql+' AND MIMSCLINT1005.PLANID='''+@PLANID+''' '
   end
   set @Sql= @Sql+ ' AND MIMSUN1000.PARENTCOMPCODE='''+@CompanyCode+''' '

   if @LoginType='INSHO' and @BODO='All'
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1'
   end
   else if @BRID<>''
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1 AND MIMSUN1000.BRID = '''+@BRID+''' '
   end

   if @PolNo<>''
   begin
      set @Sql= @Sql+ '  AND MIMSCLINT1005.POLNO='''+@PolNo+''''
   end

    if @ICCLaimNo<>''
   begin
      set @Sql= @Sql+ '  AND MIMSCLINT1005.ICCLAIMNo='''+@ICCLaimNo+''''
   end

   if @NPName<>''
   begin
       set @Sql= @Sql+ '  AND E.CareName like ''%'+@NPName+'%'''
   end

   if @PPNtype<>'' and @PPNtype<>'2'
   begin
       set @Sql= @Sql+ '  AND E.PPN='''+@PPNtype+''''
   end

   if @Fileno<>''
   begin
    set @Sql= @Sql+ '  AND MIMSCLINT1005.Fileno='''+@Fileno+''''
   end

   set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1  ORDER BY MIMSCLINT1005.FCDT  '
   print (@Sql)
   exec (@Sql)
  end
  else if @SearchType in ('St')
  begin
   set @Sql=' SELECT ROW_NUMBER() over(order by  MIMSCLINT1005.FCDT) as SRNo, mimsclint1005.fileno as [File No] , MIMSCLINT1005.ClaimNO AS [CLAIM NO] ,MIMSCLINT1005.ICCLAIMNO as [IC ClaimNo], MIMSCLINT1005.POLNO AS [POLICY NO], MIMSCLINT1005.CARDNO AS [CARD NO],
   MIMSCLINT1005.MEMNAME AS [PATIENT NAME], MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
   convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],  convert(varchar(20),MIMSCLINT1005.DISDATE ,103) AS  [DISCHARGE DATE],
   case when MIMSCLM1000.PRECA = 1 then ''Approved'' else case when MIMSCLM1000.PRECA = 2 then ''Rejected''  else  case when MIMSCLM1000.PRECA = 3 then ''Query'' else ''Pending''  end  end end AS [STATUS],
   MIMSCLINT1005.ESTCOST  AS [AMOUNT CLAIMED],isnull(MIMSFINAPP1000.NETAMT,0) AS [AMOUNT APPROVED],  convert(varchar(20),MIMSFINAPP1000.FLOATDT ,103)  AS [APPROVED DATE],
   convert(varchar(20),VIEWCHQ.CHQDATE ,103) AS  [UTR DATE], isnull(VIEWCHQ.CHQNO,'' '')  AS [UTR NO], --isnull(MIMSFINAPP1000.CLAIMFLOATCODE,'' '')  AS [FLOAT NO],
   case when isnull(mimsclm1000.Disease,'' '')= ''''  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as DISEASE, isnull(MIMSCLINT1005.npname,'' '')  as  HOSPITAL
  ,case when isnull(corp.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type],MIMSCLINT1005.NPNAME,'''' as [Liability Amt],convert(char,MIMSCLINT1005.FromDt,103) as PolFROM,convert(char,MIMSCLINT1005.MATDT,103) as MATDT,case when E.PPN=1 then ''PPN Network'' else ''Non-PPN Network'' end as PPN,
  MIMSCLINT1005.ClaimCODENO,MIMSCLINT1005.CODENO,MIMSCLINT1005.MEMCODE ,MIMSFINAPP1000.DEDUCTION
   FROM MIMSCLM1000 RIGHT OUTER JOIN MIMSCLINT1005  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
   INNER JOIN  MIMSUN1000  ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID    and MIMSUN1000.AUTHORISE=1 and MIMSUN1000.OFFTYPE not like ''%reg%''
   RIGHT  OUTER JOIN MIMSFINAPP1000  ON MIMSCLM1000.FILENO  = MIMSFINAPP1000.FILENO
   LEFT OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
   inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
    left outer join MIMSCorpMaster corp on corp.polno=MIMSPOL1000.polno
    inner join IMENCAREP1000 E  on  NPCODE=CAREPROVIDERCODE'



    set @Sql= @Sql+ ' WHERE  MIMSFINAPP1000.FLOATDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '
    if @PLANID =''
   begin
    if @BODO='All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO='All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO='All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
      else if @BODO<>'All' and @LoginType='INSRO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO<>'All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end

    else if @BODO<>'All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO<>'All' and @LoginType='INSHO' and @RO<>''
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end

    else if @RO<>''
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 2)= '''+ @RO+''')  '
    end
   end
   else
   begin
   set @Sql= @Sql+' AND MIMSCLINT1005.PLANID='''+@PLANID+''' '
   end

   set @Sql= @Sql+ ' AND MIMSFINAPP1000.CLAIMFLOAT = 1 '
   set @Sql= @Sql+ ' AND MIMSUN1000.PARENTCOMPCODE='''+@CompanyCode+''' '

    if @PolNo<>''
   begin
      set @Sql= @Sql+ '  AND MIMSCLINT1005.POLNO='''+@PolNo+''''
   end

    if @ICCLaimNo<>''
   begin
      set @Sql= @Sql+ '  AND MIMSCLINT1005.ICCLAIMNo='''+@ICCLaimNo+''''
   end

   if @NPName<>''
   begin
       set @Sql= @Sql+ '  AND E.CareName like ''%'+@NPName+'%'''
   end

   if @PPNtype<>'' and @PPNtype<>'2'
   begin
       set @Sql= @Sql+ '  AND E.PPN='''+@PPNtype+''''
   end



   if @LoginType='INSHO' and @BODO='All'
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1'
   end
   else if @BRID<>''
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1 AND MIMSUN1000.BRID = '''+@BRID+''' '
   end
   set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1  ORDER BY MIMSCLINT1005.FCDT  '
   print (@Sql)
   exec (@Sql)
  end

  else if  @SearchType in ('Pe')
  begin

   set @Sql=' SELECT ROW_NUMBER() over(order by  MIMSCLINT1005.FCDT) as SRNo, mimsclint1005.fileno as [File No] ,MIMSCLINT1005.ClaimNO AS [CLAIM NO] ,MIMSCLINT1005.ICCLAIMNO as [IC ClaimNo], MIMSCLINT1005.POLNO AS [POLICY NO], MIMSCLINT1005.CARDNO AS [CARD NO],
    MIMSCLINT1005.MEMNAME AS [PATIENT NAME],  MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
    convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],  convert(varchar(20),MIMSCLINT1005.DISDATE,103) AS  [DISCHARGE DATE],
    case when MIMSCLM1000.PRECA = 1 then  case when MIMSFINAPP1000.AUDIT = 1 THEN ''Pending in Finance'' else  case when MIMSFINAPP1000.AUDIT = 0 AND MIMSFINAPP1000.FINEXTQRY = 0 THEN ''Pending for Audit'' else
    case when MIMSFINAPP1000.AUDIT = 0 AND MIMSFINAPP1000.FINEXTQRY = 1 THEN ''Audit Query''  end end end  else case when MIMSCLM1000.PRECA = 2 and  ICPRECA=0 then ''Recommended for  Rejection'' else
    case when MIMSCLM1000.PRECA = 3 then ''Query'' else case when MIMSCLM1000.PRNLETTER = 1 or MIMSCLINT1005.FILECONFIRM = 0  then ''File sent to Underwrinting Office for final disposal'' else  ''Pending''  end  end  end end AS [STATUS],
    MIMSCLINT1005.ESTCOST AS [AMOUNT CLAIMED],  (case when MIMSFINAPP1000.NETAMT IS NOT NULL  THEN MIMSFINAPP1000.NETAMT ELSE
    CASE WHEN MIMSCLINT1005.ESTCOST  <= MIMSCLINT1005.SIBAL THEN MIMSCLINT1005.ESTCOST ELSE MIMSCLINT1005.SIBAL END END) as [Liability Amt] ,'''' as [AMOUNT APPROVED],'''' as [APPROVED Date],'''' as [UTR Date],'''' as [UTR No],
    case when isnull(mimsclm1000.Disease,'' '')= '''' then  MIMSCLINT1005.Diseases else mimsclm1000.Disease end as DISEASE,
    isnull(MIMSCLINT1005.npname,'' '') as  HOSPITAL ,case when isnull(CORP.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type],MIMSCLINT1005.NPNAME,convert(char,MIMSCLINT1005.FromDt,103) as PolFROM,convert(char,MIMSCLINT1005.MATDT,103) as MATDT,case when E.PPN=1 then ''PPN Network'' else ''Non-PPN Network'' end as PPN,
    MIMSCLINT1005.ClaimCODENO,MIMSCLINT1005.CODENO,MIMSFINAPP1000.DEDUCTION,MIMSCLINT1005.MEMCODE
    FROM MIMSCLM1000  RIGHT OUTER JOIN MIMSCLINT1005  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
    INNER JOIN  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID   and MIMSUN1000.AUTHORISE=1 and MIMSUN1000.OFFTYPE not like ''%reg%''
    LEFT  OUTER JOIN MIMSFINAPP1000  ON  MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
    LEFT  OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
    inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
    inner join  mimscore.DailyOutstandingData a on  A.[POL. NO]=MIMSPOL1000.POLNO  and a.[FILE NO]=MIMSCLINT1005.FILENO
    left outer join MIMSCORPMASTER CORP on CORP.POLNO=MIMSPOL1000.POLNO
    inner join IMENCAREP1000 E  on  NPCODE=CAREPROVIDERCODE
                WHERE [SYSTEM INTIMATION DATE] <= '''+@Todt+'''    '

   if @PLANID =''
   begin
    if @BODO='All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO='All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO='All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')   AND OFFTYPE NOT LIKE ''REG%''     '
    end
      else if @BODO<>'All' and @LoginType='INSRO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO<>'All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end

    else if @BODO<>'All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSHO' and @RO<>''
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end

    else if @RO<>''
    begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 2)= '''+ @RO+''')  '
    end

   end
   else
   begin
   set @Sql= @Sql+' AND MIMSCLINT1005.PLANID='''+@PLANID+''' '
   end

   set @Sql= @Sql+ ' AND MIMSUN1000.PARENTCOMPCODE='''+@CompanyCode+''' '

    if @PolNo<>''
   begin
      set @Sql= @Sql+ '  AND MIMSCLINT1005.POLNO='''+@PolNo+''''
   end

    if @ICCLaimNo<>''
   begin
      set @Sql= @Sql+ '  AND MIMSCLINT1005.ICCLAIMNo='''+@ICCLaimNo+''''
   end

   if @NPName<>''
   begin
       set @Sql= @Sql+ '  AND E.CareName like ''%'+@NPName+'%'''
   end

   if @PPNtype<>'' and @PPNtype<>'2'
   begin
       set @Sql= @Sql+ '  AND E.PPN='''+@PPNtype+''''
   end


    if @BODO='All' and @LoginType='INSHO'
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1  AND OFFTYPE NOT LIKE ''REG%''  '

   end
   else if @BRID<>''
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1 AND MIMSUN1000.BRID = '''+@BRID+'''  AND OFFTYPE NOT LIKE ''REG%''  '
   end
   set @Sql= @Sql+ ' AND  ((ISNULL(MIMSCLM1000.PRECA,'''')='''') OR  (MIMSCLM1000.PRECA = 3) OR  ((MIMSCLM1000.PRECA = 1 AND ISNULL(MIMSFINAPP1000.CLAIMFLOAT,'''')='''')  OR (MIMSCLM1000.PRECA = 1 AND MIMSFINAPP1000.CLAIMFLOAT = 1 AND (ISNULL(MIMSFINAPP1000.FLOATDT,'''')=''''   OR MIMSFINAPP1000.FLOATDT>= dateadd(day,1,'''+@Todt1+'''))) OR  (MIMSCLM1000.PRECA = 2 AND MIMSCLM1000.FCDT>=dateadd(day,1,'''+@Todt1+''')))) '
   set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1  ORDER BY MIMSCLINT1005.FCDT  '
   print (@Sql)
   exec (@Sql)
  end
  end

     else if @Flag='5' --Select and Bind Claims Summary
  begin

  set @Sql=' SELECT ROW_NUMBER() over(order by MIMSUN1000.SNAME) as SRNo, MIMSUN1000.SNAME AS [BODO Name], COUNT(*) AS [No. of Claims], SUM(MIMSCLINT1005.ESTCOST) AS [Claim Amount] '

  if @SearchType ='St'
  begin
  set @Sql= @Sql+ ' , SUM(isnull(MIMSFINAPP1000.NETAMT,0)) AS [Approve Amount] '
  end
  else if @SearchType ='Pe'
  begin
  set @Sql= @Sql+ ' , SUM (case when MIMSFINAPP1000.NETAMT IS NOT NULL THEN MIMSFINAPP1000.NETAMT ELSE CASE WHEN MIMSCLINT1005.ESTCOST <= MIMSCLINT1005.SIBAL THEN MIMSCLINT1005.ESTCOST ELSE MIMSCLINT1005.SIBAL END END) as [Liability Amount]  '
  end
  set @Sql= @Sql+ 'FROM MIMSCLM1000  RIGHT OUTER JOIN MIMSCLINT1005  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
  INNER JOIN  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID
  LEFT  OUTER JOIN MIMSFINAPP1000  ON  MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
  LEFT  OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
  inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE   '

  IF @SearchType='St'
  begin
  set @Sql= @Sql+ ' WHERE MIMSFINAPP1000.FLOATDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '

  end
  else IF @SearchType='In'
  begin
  set @Sql= @Sql+ ' WHERE MIMSCLINT1005.FCDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '

  end
  else
  begin
   if @SearchType='Pe'
   set @Sql= @Sql+ ' inner join  mimscore.DailyOutstandingData a on  A.[POL. NO]=MIMSPOL1000.POLNO  and a.[FILE NO]=MIMSCLINT1005.FILENO
        WHERE [SYSTEM INTIMATION DATE]<='''+@Todt+''''

   end

  if @PLANID =''
  begin
   if @BODO='All'  and @LoginType='INSDO'
   begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')  '
   end
   else if @BODO='All'  and @LoginType='INSPR'
   begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')  '
   end
   else if @BODO='All'  and @LoginType='INSBO'
   begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 6)= '''+@loginid+''')  '
   end


    else if @BODO<>'All' and @LoginType='INSBO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
       else if @BODO<>'All' and @LoginType='INSDO'
    begin
   set @Sql= @Sql+'  AND  substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSPR'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
    else if @BODO<>'All' and @LoginType='INSRO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
     else if @BODO<>'All' and @LoginType='INSHO'
    begin
   set @Sql= @Sql+'   and substring(MIMSCLINT1005.POLNO,1,6) = substring('''+@BODO+''',1,6) AND OFFTYPE NOT LIKE ''REG%''     '
    end
   else
   begin
   set @Sql= @Sql+'  AND (SUBSTRING(MIMSCLINT1005.polno, 1, 2)= '''+ @RO+''')  '
   end
   end
  else
  begin
   set @Sql= @Sql+' AND MIMSCLINT1005.PLANID='''+@PLANID+''' '
  end
  IF @SearchType='St'
  begin
  set @Sql= @Sql+ ' AND MIMSFINAPP1000.CLAIMFLOAT = 1 '
  end
  else if @SearchType='Pe'
  begin
  set @Sql= @Sql+ '
  AND ((ISNULL(MIMSCLM1000.PRECA,'''')='''')  OR  (MIMSCLM1000.PRECA = 3) OR  ((MIMSCLM1000.PRECA = 1 AND ISNULL(MIMSFINAPP1000.CLAIMFLOAT,'''')='''')
  OR (MIMSCLM1000.PRECA = 1 AND MIMSFINAPP1000.CLAIMFLOAT = 1 AND (ISNULL(MIMSFINAPP1000.FLOATDT,'''')=''''
  OR MIMSFINAPP1000.FLOATDT>=  dateadd(day,1,'''+@Todt1+'''))) OR  (MIMSCLM1000.PRECA = 2  AND MIMSCLM1000.FCDT>= dateadd(day,1,'''+@Todt1+''')))) '

  end
  set @Sql= @Sql+ ' AND MIMSUN1000.PARENTCOMPCODE='''+@CompanyCode+''' '
  if @LoginType='INSHO' and @BODO='All'
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1'
   end
   else
   begin
   set @Sql= @Sql+ ' AND MIMSCLINT1005.RECTYPE=1 AND  MIMSCLINT1005.CASHLESSREIMB = 1 AND MIMSUN1000.BRID = '''+@BRID+''' '
   end
  set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1  GROUP BY MIMSUN1000.SNAME   '
  print (@Sql)
  exec (@Sql)
 end

 else if @Flag='6' --Select and Bind Ennrolllment Data
 begin
    declare @bo varchar(30)
 set @Sql=' SELECT  ROW_NUMBER()  OVER (ORDER BY  bodocode) As SrNo , COUNT(*) as [No of Policy],SUM(INSPER) as [Insured Person],SUM(PREMAMT) as [Total Premium Amount],bodocode as [BoDo Code],sname
 FROM MIMSPOL1000,mimsun1000
 WHERE  MIMSPOL1000.BRID=MIMSUN1000.BRID
 AND MIMSPOL1000.POLFROM  BETWEEN '''+@Fromdt+'''  AND '''+@Todt+'''
 and parentcompcode='''+@CompanyCode+''' and substring(POLNO,1,6)=offcode
 and mimsun1000.AUTHORISE=1 and OFFTYPE not like ''%reg%'''


  set @bo=(select substring(BODOCODE,1,2) from MEDLOGIN where loginid=@LoginID)

 if (@LoginType<>'INSRO' or @LoginType<>'INSHO') and @bodocode<>'All'
   set @Sql = @Sql + ' and  substring(polno,1,2)='''+@bo+''''


 else if @PLANID =''
 begin
 if @RO<>'All'
 begin
 set @Sql=@Sql+ ' and POLNO like ''''+substring('''+@RO+''',1,2)+''%'' '
 end
 else
 begin
 set @Sql=@Sql+ ' and POLNO like ''''+substring('''+@RO+''',1,2)+''%'' '
 end
 if @BODO<>'All'
 begin
 if @grplogin='INSBO'
 begin
 set @Sql=@Sql+  ' and substring(POLNO,1,4) = substring('''+@BODO+''',1,4) '
 end
 else
 begin
 set @Sql=@Sql+  ' and substring(POLNO,1,6) = substring('''+@BODO+''',1,6) '
 end
 end
 end
 else
 begin
 if @LoginType='INSPR'
 begin
 set @Sql= @Sql+' AND MIMSUN1000.BRID = '''+@BRID+''' '
 end

 set @Sql= @Sql+' AND MIMSPOL1000.UWSNO='''+@PLANID+''' '
 end

    set @Sql=@Sql+   ' and bodocode=offcode group by bodocode,sname order by bodocode'
    print(@Sql)
    exec(@Sql)
    end

    else if @Flag='7' --Select  Bodo Policy Detail
 begin
 set @Sql=' select ROW_NUMBER()  OVER (ORDER BY  a.polno) As SrNo  , a.polno as [Policy No.],a.PNAME as [Proposer Name],
 a.INSPER as  [No of Insured],a.PREMAMT, CONVERT(varchar, a.POLFROM,103) as [Policy Start Date] ,CONVERT(varchar, a.FCDT,103) as [Policy Entry Date] ,
 case when isnull(C.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type]
 from MIMSPOL1000 a inner join  mimsun1000 b on bodocode=offcode
 left outer join MIMSCORPMASTER c on  a.POLNO=C.polno
 where A.FCDT between '''+@Fromdt+'''  AND '''+@Todt+'''   and bodocode=offcode AND bodocode='''+@BODO+'''
 and  parentcompcode='''+@CompanyCode+'''  order by A.polno'
 print(@Sql)
    exec(@Sql)
 end

 else if @Flag='8'  --select cashless Details
 begin

 SELECT @ParentCompCode= inscomp,@Sector=Sector, @grplogin=grplogin,@bodocode=bodocode  from medlogin where loginid =@loginid

 set @Sql=' select  c.ICClaimNo,Convert(varchar(24),C.fcdt,103) fcdt,C.FURCL ,a.MEMCODE,a.codeno,d.EMPCODE, a.memname, a.authno, a.clno, b.codeno as recordid, b.appdate, b.aamount, b.apptype,
 c.fileno, c.propname,c.admindate,d.matdate,c.cardno,c.polno,c.phone,b.apprem,npname,careaddress,
    carestreet,carecity,c.diseases,d.memcode ,d.propcode, CASE when a.PRECA=1 then ''Approved'' when a.PRECA=2 then ''Rejected'' when a.PRECA=3 then ''Query'' else ''Under Process'' end as Status ,c.fcdt
    from imenscl1000 a  inner join  imensclcs1003 b  on a.codeno = b.codeno
    inner join  mimsclint1005 c  on  c.claimcodeno = a.codeno
    inner join imensmem1000 d  on  c.memcode=d.memcode
    inner join IMENCAREP1000 E  on  NPCODE=CAREPROVIDERCODE
    inner join MIMSUN1000 F  on SUBSTRING(C.POLNO,1,6) = F.offcode   AND MISBRID=F.BRID
    inner join MIMSPOL1000 on MIMSPOL1000.POLNO=C.POLNO and MIMSPOL1000.INSCODE=F.PARENTCOMPCODE
 where  C.fcdt between  '''+@Fromdt+'''  AND '''+@Todt+'''
 AND   a.preca in (1,2) AND   F.AUTHORISE=1 and   b.status=0 AND F.PARENTCOMPCODE='''+@CompanyCode+''' '
 if @PLANID =''
 begin
 if @RO<>'All'
 begin
 set @Sql=@Sql+ ' and C.POLNO like ''''+substring('''+@RO+''',1,2)+''%'' '
 end
 if @BODO<>'All'
 begin
  if @grplogin='INSBO'
  begin
  set @Sql=@Sql+  ' and substring(C.POLNO,1,4) = substring('''+@BODO+''',1,4) '
  end
  else
  begin
  set @Sql=@Sql+  ' and substring(C.POLNO,1,6) = substring('''+@BODO+''',1,6) '
  end
 end
 end
 else
 begin
 if @LoginType='INSPR'
 begin
 set @Sql= @Sql+' AND F.BRID = '''+@BRID+''' '
 end
 set @Sql= @Sql+' AND C.PLANID='''+@PLANID+''' '
 end
  if @PolNo<>''
   begin
   set @Sql= @Sql+ '  AND c.POLNO='''+@PolNo+''''
   end

    if @ICCLaimNo<>''
   begin
   set @Sql= @Sql+ '  AND c.ICCLAIMNo='''+@ICCLaimNo+''''
   end

   if @NPName<>''
   begin
    set @Sql= @Sql+ '  AND E.CareName like ''%'+@NPName+'%'''
   end

   if @PPNtype<>'' and @PPNtype<>'2'
   begin
    set @Sql= @Sql+ '  AND E.PPN='''+@PPNtype+''''
   end


 set @Sql=@Sql+ ' order by b.appdate, b.codeno '

 print(@Sql)
    exec(@Sql)
 end

 else if @Flag='9'  --select Claim dump By Policy No
 begin
    SELECT
     convert(varchar(10),MIMSCLINT1005.FROMDT,103) AS [Policy Start],
  convert(varchar(10),MIMSCLINT1005.MATDT,103) AS [Policy End],
  MIMSCLINT1005.FILENO AS [FILE NO],
  MIMSCLINT1005.CLAIMNO as [TPA CLAIM NO],
  MIMSCLINT1005.CARDNO,
  MIMSCLINT1005.POLNO AS [Policy No],
  MIMSCLINT1005.MEMNAME AS [Patient Name],
  MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
  MIMSCLINT1005.RELATION,
  MIMSCLINT1005.AGE,
  IMENSMEM1000.MEMSEX AS GENDER,
  MIMSCLINT1005.FCDT AS CLAIM_ENTRY_DATE,
  BILLSUBMITDATE2 AS DOCUMENTS_REC_DATE,
  MIMSCLINT1005.ADMINDATE AS  [Admission date],
  MIMSCLINT1005.DISDATE  AS  [Discharge date],
  --case when MIMSCLM1000.PRECA = 1 AND CLAIMFLOAT=1 then 'Approved' else case when MIMSCLM1000.PRECA = 2 then 'Repudiated'
  --else case when MIMSCLM1000.PRECA = 3 then 'Query' else 'Under Process'  end  end end AS [STATUS],
  case when MIMSCLM1000.PRECA = 1 AND CLAIMFLOAT=1 then 'Approved' when MIMSCLM1000.PRECA = 2 then 'Repudiated'
  when MIMSCLM1000.PRECA = 3 and dbo.Fn_GetQueryStatus(MIMSCLINT1005.FILENO) = 'N' then 'Query'
  when MIMSCLM1000.PRECA = 3 and dbo.Fn_GetQueryStatus(MIMSCLINT1005.FILENO) = 'Y' then 'Under Process' else 'Under Process' end AS [STATUS],
  MIMSCLINT1005.ESTCOST AS [CLAIM AMT],
  case when CLAIMFLOAT=1 then    isnull(MIMSFINAPP1000.NETAMT,0) else
  dbo.[fn_libamt](MIMSCLINT1005.FILENO) end as   [incurred Amount],
  MIMSFINAPP1000.DEDUCTION as Deduction ,
  --CASE WHEN MIMSFINAPP1000.CLAIMFLOAT=1 THEN MIMSFINAPP1000.CLAIMFLOATCODE ELSE '' END   AS [FLOAT NO.],
  CASE WHEN MIMSFINAPP1000.CLAIMFLOAT=1 THEN MIMSFINAPP1000.FLOATDT ELSE '' END  AS [Approve DATE],
  isnull(VIEWCHQ.CHQNO,' ')  AS [UTR No],
  VIEWCHQ.CHQDATE AS  [UTR Date],
  VIEW_ICD3LEVEL.c_code AS [Icd 10 Codes Level 1],
  VIEW_ICD3LEVEL.p_code AS [Icd 10 Codes Level 2],
  VIEW_ICD3LEVEL.g_code