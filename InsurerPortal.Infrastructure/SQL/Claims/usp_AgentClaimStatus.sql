-- Agent claim status - for agent portal users
CREATE Proc [dbo].[usp_AgentClaimStatus]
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
  @PLANID  varchar(10)='' ,
  @PolNo varchar(100)='',
  @AgCode varchar(100)='',
  @status char(1)='',
  @No_Of_Month  varchar(10)='0'
)
as
begin
    declare @Sql varchar(max) ,@Sql1 varchar(max), @Fromdt1 varchar(20) , @Todt1 varchar(20)
    declare @ParentCompCode varchar(50) ,@Sector int =0 ,@grplogin varchar(50),@inscomp varchar(500) ,@bodocode varchar(50) ,@BRANCH varchar(50)
    set @Fromdt1=@Fromdt
    set @Todt1=@Todt
    set @Fromdt =''+@Fromdt+''+' 0:00'
    set @Todt =''+@Todt+''+' 23:59'

    declare @datediff varchar(100)
    declare @day varchar(10)
    declare @month varchar(10)
    declare @year varchar(10)
    set @datediff=convert(nvarchar(100),convert(date,DATEADD(mm, DATEDIFF(mm, 0, GETDATE()), 0)),110)
    set @day=substring(@datediff,4,2)
    set @month=substring(@datediff,1,2)
    set @datediff=(convert(varchar(10),@month)+'/'+convert(varchar(10),@day)+'/'+convert(nvarchar(10),year(convert(date,DATEADD(year,DATEDIFF(YEAR, 0,@datediff)-1, 0)))))
    declare @datediff1 varchar(100)
    declare @day1 varchar(10)
    declare @month1 varchar(10)
    set @datediff1=convert(nvarchar(100),convert(date,DATEADD (dd, -1, DATEADD(DD, DATEDIFF(DD, 0, GETDATE()) + 30, 0))),110)
    set @day1=substring(@datediff1,4,2)
    set @month1=substring(@datediff1,1,2)
    set @datediff1=(convert(varchar(10),@month1)+'/'+convert(varchar(10),@day1)+'/'+convert(nvarchar(10),year(convert(date,DATEADD(year,DATEDIFF(YEAR, 0,@datediff1)-1, 0)))))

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
   convert(varchar(20),MIMSCLINT1005.FCDT ,103) AS  [Claim Entry Date],convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],
   convert(varchar(20),MIMSCLINT1005.DISDATE ,103) AS  [DISCHARGE DATE],
   DBO.FN_FILESTATUS_NEW(MIMSCLINT1005.FileNo) AS [STATUS] ,
   MIMSCLINT1005.ESTCOST  AS [AMOUNT CLAIMED],isnull(MIMSFINAPP1000.NETAMT,0) AS [AMOUNT APPROVED],  convert(varchar(20),MIMSFINAPP1000.FLOATDT ,103)  AS [APPROVED DATE],
   convert(varchar(20),VIEWCHQ.CHQDATE ,103) AS  [UTR DATE], isnull(VIEWCHQ.CHQNO,'' '')  AS [UTR NO.],
   case when isnull(mimsclm1000.Disease,'' '')= ''''  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as DISEASE, isnull(MIMSCLINT1005.npname,'' '')  as  HOSPITAL
   ,
   CASE when MIMSCLINT1005.polno in (select POLNO from mimscorpmaster) then ''Corporate'' else ''Retail'' end as [Corporate/Retail],
    MIMSCLINT1005.memcode, MIMSCLINT1005.claimcodeno
   FROM MIMSCLINT1005  LEFT OUTER JOIN MIMSCLM1000  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
   INNER JOIN  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID
   LEFT  OUTER JOIN MIMSFINAPP1000  ON  MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
   LEFT  OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
   inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
   inner join MIMSP1000 mimsp on mimsp.pcode=MIMSPOL1000.pcode AND MIMSPOL1000.agentcode='''+@AgCode+'''
   '


    set @Sql=@Sql+ ' WHERE MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and MIMSCLINT1005.FCDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''''
    set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1 AND MIMSCLINT1005.CASHLESSREIMB=1 and rectype=1  ORDER BY MIMSCLINT1005.FCDT  '
   print (@Sql)
   exec (@Sql)
  end
  else if @SearchType in ('St')
  begin
   set @Sql=' SELECT ROW_NUMBER() over(order by  MIMSCLINT1005.FCDT) as SRNo, mimsclint1005.fileno as [File No] , MIMSCLINT1005.ClaimNO AS [CLAIM NO] ,MIMSCLINT1005.ICCLAIMNO as [IC ClaimNo], MIMSCLINT1005.POLNO AS [POLICY NO], MIMSCLINT1005.CARDNO AS [CARD NO],
   MIMSCLINT1005.MEMNAME AS [PATIENT NAME], MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
   convert(varchar(20),MIMSCLINT1005.FCDT ,103) AS  [Claim Entry Date],
   convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],  convert(varchar(20),MIMSCLINT1005.DISDATE ,103) AS  [DISCHARGE DATE],
   DBO.FN_FILESTATUS_NEW(MIMSCLINT1005.FileNo) AS [STATUS] ,
   MIMSCLINT1005.ESTCOST  AS [CLAIM AMOUNT],isnull(MIMSFINAPP1000.NETAMT,0) AS [APPROVED AMT],  convert(varchar(20),MIMSFINAPP1000.FLOATDT ,103)  AS [APPROVED DATE],
   convert(varchar(20),VIEWCHQ.CHQDATE ,103) AS  [UTR DATE], isnull(VIEWCHQ.CHQNO,'' '')  AS [UTR NO.],
   case when isnull(mimsclm1000.Disease,'' '')= ''''  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as DISEASE, isnull(MIMSCLINT1005.npname,'' '')  as  HOSPITAL
  ,case when isnull(MIMSPOL1000.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type],
   MIMSCLINT1005.memcode, MIMSCLINT1005.claimcodeno
   FROM MIMSCLM1000 RIGHT OUTER JOIN MIMSCLINT1005  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
   INNER JOIN  MIMSUN1000  ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID
   RIGHT  OUTER JOIN MIMSFINAPP1000  ON MIMSCLM1000.FILENO  = MIMSFINAPP1000.FILENO
   LEFT OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
   inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
    inner join MIMSP1000 mimsp on mimsp.pcode=MIMSPOL1000.pcode AND MIMSPOL1000.agentcode='''+@AgCode+'''


    set @Sql= @Sql+ ' WHERE MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and MIMSFINAPP1000.FLOATDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '

   set @Sql= @Sql+ ' AND MIMSFINAPP1000.CLAIMFLOAT = 1 '
   set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1 AND MIMSCLINT1005.CASHLESSREIMB=1 and rectype=1 ORDER BY MIMSCLINT1005.FCDT  '
   print (@Sql)
   exec (@Sql)
  end

  else if  @SearchType in ('Pe')
  begin

   set @Sql=' SELECT ROW_NUMBER() over(order by  MIMSCLINT1005.FCDT) as SRNo, mimsclint1005.fileno as [File No] ,MIMSCLINT1005.ClaimNO AS [CLAIM NO] ,MIMSCLINT1005.ICCLAIMNO as [IC ClaimNo], MIMSCLINT1005.POLNO AS [POLICY NO], MIMSCLINT1005.CARDNO AS [CARD NO],
    MIMSCLINT1005.MEMNAME AS [PATIENT NAME],  MIMSCLINT1005.PROPNAME AS  [PROPOSER NAME],
    convert(varchar(20),MIMSCLINT1005.FCDT ,103) AS  [Claim Entry Date],
    convert(varchar(20),MIMSCLINT1005.ADMINDATE ,103) AS  [ADMISSION DATE],  convert(varchar(20),MIMSCLINT1005.DISDATE,103) AS  [DISCHARGE DATE],
     DBO.FN_FILESTATUS_NEW(MIMSCLINT1005.FileNo) AS [STATUS] ,

    MIMSCLINT1005.ESTCOST AS [CLAIM AMOUNTT],  (case when MIMSFINAPP1000.NETAMT IS NOT NULL  THEN MIMSFINAPP1000.NETAMT ELSE
    CASE WHEN MIMSCLINT1005.ESTCOST <= MIMSCLINT1005.SIBAL THEN MIMSCLINT1005.ESTCOST ELSE MIMSCLINT1005.SIBAL END END) as [Liability Amt] ,
    case when isnull(mimsclm1000.Disease,'' '')= '''' then  MIMSCLINT1005.Diseases else mimsclm1000.Disease end as DISEASE,
    isnull(MIMSCLINT1005.npname,'' '') as  HOSPITAL ,case when isnull(MIMSPOL1000.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type],
    MIMSCLINT1005.memcode, MIMSCLINT1005.claimcodeno
    FROM MIMSCLM1000  RIGHT OUTER JOIN MIMSCLINT1005  ON MIMSCLM1000.FILENO = MIMSCLINT1005.FILENO
    INNER JOIN  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO,1,6) = MIMSUN1000.offcode  AND MIMSCLINT1005.MISBRID =  MIMSUN1000.BRID
    LEFT  OUTER JOIN MIMSFINAPP1000  ON  MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
    LEFT  OUTER JOIN VIEWCHQ  ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO
    inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
    inner join  mimscore.DailyOutstandingData a on  A.[POL. NO]=MIMSPOL1000.POLNO  and a.[FILE NO]=MIMSCLINT1005.FILENO
      inner join MIMSP1000 mimsp on mimsp.pcode=MIMSPOL1000.pcode AND MIMSPOL1000.agentcode='''+@AgCode+'''
                WHERE MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and [SYSTEM INTIMATION DATE] <= '''+@Todt+'''    '


   set @Sql= @Sql+ ' AND  ((ISNULL(MIMSCLM1000.PRECA,'''')='''') OR  (MIMSCLM1000.PRECA = 3) OR  ((MIMSCLM1000.PRECA = 1 AND ISNULL(MIMSFINAPP1000.CLAIMFLOAT,'''')='''')  OR (MIMSCLM1000.PRECA = 1 AND MIMSFINAPP1000.CLAIMFLOAT = 1 AND (ISNULL(MIMSFINAPP1000.FLOATDT,'''')=''''   OR MIMSFINAPP1000.FLOATDT>= dateadd(day,1,'''+@Todt1+'''))) OR  (MIMSCLM1000.PRECA = 2 AND MIMSCLM1000.FCDT>=dateadd(day,1,'''+@Todt1+''')))) '
   set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1  AND MIMSCLINT1005.CASHLESSREIMB=1 and RECTYPE=1 ORDER BY MIMSCLINT1005.FCDT  '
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
  inner join MIMSPOL1000 on MIMSPOL1000.POLNO=MIMSCLINT1005.POLNO and MIMSPOL1000.INSCODE=MIMSUN1000.PARENTCOMPCODE
        inner join MIMSP1000 mimsp on mimsp.PCODE=MIMSPOL1000.PCODE'

  IF @SearchType='St'
  begin
  set @Sql= @Sql+ ' where MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and mimsp.AGCODE='''+@AgCode+''' AND MIMSCLINT1005.CASHLESSREIMB=1 and RECTYPE=1 and MIMSFINAPP1000.FLOATDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '

  end
  else IF @SearchType='In'
  begin
  set @Sql= @Sql+ ' where MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and mimsp.AGCODE='''+@AgCode+''' AND MIMSCLINT1005.CASHLESSREIMB=1 and RECTYPE=1 and MIMSCLINT1005.FCDT BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' '

  end
  else
  begin
   if @SearchType='Pe'
   set @Sql= @Sql+ ' inner join  mimscore.DailyOutstandingData a on  A.[POL. NO]=MIMSPOL1000.POLNO  and a.[FILE NO]=MIMSCLINT1005.FILENO
        where MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and  mimsp.AGCODE='''+@AgCode+''' and [SYSTEM INTIMATION DATE]<='''+@Todt+''''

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

  set @Sql= @Sql+ ' AND MIMSUN1000.authorise=1 AND MIMSCLINT1005.CASHLESSREIMB=1 and RECTYPE=1 GROUP BY MIMSUN1000.SNAME   '
  print (@Sql)
  exec (@Sql)
 end

 else if @Flag='6' --Select and Bind Ennrolllment Data
 begin
 set @Sql=' SELECT  ROW_NUMBER()  OVER (ORDER BY  MIMSPOL1000.bodocode) As SrNo , COUNT(*) as [No of Policy],SUM(MIMSPOL1000.INSPER) as [Insured Person],SUM(MIMSPOL1000.PREMAMT) as [Total Premium Amount],MIMSPOL1000.bodocode as [BoDo Code],sname
 FROM MIMSPOL1000 cross join mimsun1000
 inner join MIMSP1000 mimsp on mimsp.PCODE=MIMSPOL1000.PCODE
 WHERE  MIMSPOL1000.FCDT>=''04/01/2017 0:00'' and MIMSPOL1000.BRID=MIMSUN1000.BRID
 AND MIMSPOL1000.FCDT  BETWEEN '''+@Fromdt+'''  AND '''+@Todt+''' AND AGCODE='''+@AgCode+''' AND MIMSPOL1000.BRID='''+ @BRID +''' '
 set @Sql=@Sql+   ' and MIMSPOL1000.bodocode=offcode group by MIMSPOL1000.bodocode,sname order by MIMSPOL1000.bodocode'
 print(@Sql)
    exec(@Sql)
    end

    else if @Flag='11' --Select Enrollment Data - last 365 days
 begin

 set @Sql=' SELECT  ROW_NUMBER()  OVER (ORDER BY  MIMSPOL1000.bodocode) As SrNo , COUNT(*) as [No of Policy],SUM(MIMSPOL1000.INSPER) as [Insured Person],SUM(MIMSPOL1000.PREMAMT) as [Total Premium Amount],MIMSPOL1000.bodocode as [BoDo Code],sname
 FROM MIMSPOL1000 cross join mimsun1000
 inner join MIMSP1000 mimsp on mimsp.PCODE=MIMSPOL1000.PCODE
 WHERE   MIMSPOL1000.BRID=MIMSUN1000.BRID
 AND MIMSPOL1000.FCDT  BETWEEN dateadd(dd,0,datediff(DD,0,dateadd(DD,-365,getdate())))  AND dateadd(dd,0,datediff(DD,0,dateadd(DD,30,dateadd(DD,-365,getdate())))) AND
  Mimspol1000.POLFROM  BETWEEN convert(datetime,'''+@datediff+''')  AND  convert(datetime,'''+@datediff1+''') and AGCODE='''+@AgCode+''' AND MIMSPOL1000.BRID='''+ @BRID +''''
 set @Sql=@Sql+   ' and MIMSPOL1000.bodocode=offcode group by MIMSPOL1000.bodocode,sname order by MIMSPOL1000.bodocode'
 print(@Sql)
    exec(@Sql)
    end

    else if @Flag='12' --Select  Bodo Policy Detail - last 365 days
 begin

 set @Sql=' select ROW_NUMBER()  OVER (ORDER BY  a.polno) As SrNo  , a.polno as [Policy No.],a.PNAME as [Proposer Name],
 a.INSPER as  [No of Insured],a.PREMAMT, CONVERT(varchar, a.POLFROM,103) as [Policy Start Date] ,CONVERT(varchar, a.FCDT,103) as [Policy Entry Date] ,
 case when isnull(C.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type], convert(char,DATEADD(year, 1, a.POLFROM-1), 103) as polend
 from MIMSPOL1000 a inner join  mimsun1000 b on bodocode=offcode
 join MIMSP1000 mimsp on mimsp.PCODE=a.PCODE
 left outer join MIMSCORPMASTER c on  a.POLNO=C.polno
 where  a.FCDT  BETWEEN dateadd(dd,0,datediff(DD,0,dateadd(DD,-365,getdate())))  AND dateadd(dd,0,datediff(DD,0,dateadd(DD,30,dateadd(DD,-365,getdate())))) AND
  a.POLFROM  BETWEEN convert(datetime,'''+@datediff+''')  AND  convert(datetime,'''+@datediff1+''') and mimsp.bodocode=offcode and AGCODE='''+@AgCode+''''

 print(@Sql)
    exec(@Sql)
 end

    else if @Flag='7' --Select  Bodo Policy Detail
 begin
 set @Sql=' select ROW_NUMBER()  OVER (ORDER BY  a.polno) As SrNo  , a.polno as [Policy No.],a.PNAME as [Proposer Name],
 a.INSPER as  [No of Insured],a.PREMAMT, CONVERT(varchar, a.POLFROM,103) as [Policy Start Date] ,CONVERT(varchar, a.FCDT,103) as [Policy Entry Date] ,
 case when isnull(C.polno,'''')<>'''' then  ''Corporate'' else ''Retail'' end as [Policy Type], convert(char, DATEADD(year, 1, a.POLFROM-1), 103) as polend
 from MIMSPOL1000 a inner join  mimsun1000 b on substring(a.polno,1,6)=offcode
 left outer join MIMSCORPMASTER c on  a.POLNO=C.polno  and a.brid=b.BRID
 where a.FCDT>=''01/01/2024 0:00'' and AGentCODE='''+@AgCode+''' and OFFTYPE not like ''reg%'' and b.PARENTCOMPCODE=a.INSCODE and A.FCDT between '''+@Fromdt+'''  AND '''+@Todt+'''   '
 print(@Sql)
    exec(@Sql)
 end

 else if @Flag='8'  --select cashless Details
 begin

 SELECT @ParentCompCode= inscomp,@Sector=Sector, @grplogin=grplogin,@bodocode=bodocode  from medlogin where loginid =@loginid

 set @Sql=' select  C.FURCL ,a.MEMCODE,a.codeno,d.EMPCODE, a.memname, a.authno, a.clno, b.codeno as recordid, b.appdate, b.aamount, b.apptype,
 c.fileno, c.propname, convert(varchar(10),c.admindate,103) as admindate,d.matdate,c.cardno,c.polno,c.phone,b.apprem,e.carename as npname,careaddress,
    carestreet,carecity,c.diseases,d.memcode ,d.propcode,
    case when clm.PRECA = 1 then ''Approved''
   when clm.PRECA = 2 then ''Rejected''
   when clm.PRECA = 3 and dbo.Fn_GetQueryStatus(c.FileNo) = ''N'' then ''Query''
   when clm.PRECA = 3 and dbo.Fn_GetQueryStatus(c.FileNo) = ''Y'' then ''Under Process''
   else ''Under Process'' end AS [STATUS],
    c.fcdt
    from imenscl1000 a  inner join  imensclcs1003 b  on a.codeno = b.codeno
    inner join  mimsclint1005 c  on  c.claimcodeno = a.codeno
    inner join imensmem1000 d  on  c.memcode=d.memcode
    inner join IMENCAREP1000 E  on  NPCODE=CAREPROVIDERCODE
    inner join MIMSUN1000 F  on SUBSTRING(C.POLNO,1,6) = F.offcode   AND MISBRID=F.BRID
    inner join MIMSPOL1000 on MIMSPOL1000.POLNO=C.POLNO and MIMSPOL1000.INSCODE=F.PARENTCOMPCODE
    inner join MIMSP1000 mimsp on mimsp.PCODE=MIMSPOL1000.PCODE
    inner join IMENSCL1000 clm on CLAIMCODENO=clm.CODENO
 where c.FCDT>=''04/01/2017 0:00'' and AGCODE='''+@AgCode+''' and  C.fcdt between  '''+@Fromdt+'''  AND '''+@Todt+''' AND MIMSPOL1000.BRID='''+ @BRID +'''
 AND   a.preca in (1,2) AND   F.AUTHORISE=1 and   b.status=0 '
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
  case when MIMSCLM1000.PRECA = 1 AND CLAIMFLOAT=1 then 'Approved' when MIMSCLM1000.PRECA = 2 then 'Repudiated'
  when MIMSCLM1000.PRECA = 3 and dbo.Fn_GetQueryStatus(MIMSCLINT1005.FILENO) = 'N' then 'Query'
  when MIMSCLM1000.PRECA = 3 and dbo.Fn_GetQueryStatus(MIMSCLINT1005.FILENO) = 'Y' then 'Under Process' else 'Under Process' end AS [STATUS],
  MIMSCLINT1005.ESTCOST AS [CLAIM AMT],
  case when CLAIMFLOAT=1 then    isnull(MIMSFINAPP1000.NETAMT,0) else
  dbo.[fn_libamt](MIMSCLINT1005.FILENO) end as   [incurred Amount],
  MIMSFINAPP1000.DEDUCTION as Deduction ,
  CASE WHEN MIMSFINAPP1000.CLAIMFLOAT=1 THEN MIMSFINAPP1000.FLOATDT ELSE '' END  AS [Approve DATE],
  isnull(VIEWCHQ.CHQNO,' ')  AS [UTR No],
  VIEWCHQ.CHQDATE AS  [UTR Date],
  VIEW_ICD3LEVEL.c_code AS [Icd 10 Codes Level 1],
  VIEW_ICD3LEVEL.p_code AS [Icd 10 Codes Level 2],
  VIEW_ICD3LEVEL.g_code AS [Icd 10 Codes Level 3],
  VIEW_ICD3LEVEL.c_desc AS [Icd 10 Code Description Level 1],
  VIEW_ICD3LEVEL.p_desc AS [Icd 10 Code Description Level 2],
  VIEW_ICD3LEVEL.g_desc AS [Icd 10 Code Description Level 3],
  CASE WHEN SUBSTRING(MIMSCLINT1005.FILENO,13,1)='C' THEN 'CASHLESS' ELSE CASE WHEN  SUBSTRING(MIMSCLINT1005.FILENO,13,1)='R' THEN 'REIMBURSEMENT' ELSE '' END END AS CLAIM_TYPE,
  case when isnull(mimsclm1000.Disease,' ')= ''
  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as Disease,
  isnull(IMENCAREP1000.CARENAME,' ')  as  Hospital_NAME,
  CARESTATE AS HOSP_STATE,
  CARECITY AS HOSP_CITY,
  CASE WHEN IMENCAREP1000.STATUS='Y' AND IMENCAREP1000.AUTHORISE=1 AND IMENCAREP1000.Live='Y' THEN 'NETWORK' ELSE 'NON-NETWORK' END AS HOSP_STATUS,
  CASE WHEN MIMSCLM1000.PRECA=2 THEN  MIMSCLM1000.FCDT ELSE '' END AS REJECTION_DATE,
  CASE WHEN MIMSCLINT1005.HOSPTYPE='H' THEN 'MAIN CLAIM' ELSE CASE WHEN MIMSCLINT1005.HOSPTYPE='P' THEN 'PRE-POST CLAIM'
  ELSE CASE WHEN MIMSCLINT1005.HOSPTYPE='O' THEN 'OPD CLAIM' ELSE  CASE WHEN MIMSCLINT1005.HOSPTYPE='T' THEN 'HEALTH CHECKUP'  ELSE '' END END END END AS HOSP_TYPE,
  CASE WHEN MIMSCLM1000.PRECA=3 THEN dbo.[fn_QRYshow](MIMSCLINT1005.FILENO) ELSE '' END AS QUERY_REMARKS,
  CASE WHEN MIMSCLM1000.PRECA=2 THEN dbo.[fn_rejshow](MIMSCLINT1005.FILENO) ELSE '' END AS REJECTION_REASON,
  CASE WHEN MIMSCLM1000.PRECA=1 THEN dbo.[fn_DEDshow](MIMSCLINT1005.FILENO) ELSE '' END AS DED_REMARKS,si AS SUM_INSURED
  FROM            VIEW_ICD3LEVEL RIGHT OUTER JOIN
  MIMSCLINT1005 INNER JOIN
  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO, 1, 6) = MIMSUN1000.offcode AND MIMSCLINT1005.MISBRID = MIMSUN1000.BRID ON
  VIEW_ICD3LEVEL.FILENO = MIMSCLINT1005.FILENO LEFT OUTER JOIN
  MIMSCLICD1000 ON MIMSCLINT1005.FILENO = MIMSCLICD1000.FILENO LEFT OUTER JOIN
  IMENCAREP1000 ON MIMSCLINT1005.NPCODE = IMENCAREP1000.CAREPROVIDERCODE LEFT OUTER JOIN
  IMENSMEM1000 ON MIMSCLINT1005.MEMCODE = IMENSMEM1000.MemCode LEFT OUTER JOIN
  MIMSCLM1000 ON MIMSCLINT1005.FILENO = MIMSCLM1000.FILENO LEFT OUTER JOIN
  VIEWCHQ RIGHT OUTER JOIN
  MIMSFINAPP1000 ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO ON MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
  WHERE   MIMSCLINT1005.FCDT>='04/01/2017 0:00' and  (MIMSCLINT1005.FCDT <=@Todt) AND (MIMSUN1000.OFFTYPE NOT LIKE 'REG%') AND (MIMSCLINT1005.RECTYPE = 1)
  AND (MIMSCLINT1005.CASHLESSREIMB = 1) AND (MIMSUN1000.AUTHORISE = 1)
  AND MIMSCLINT1005.POLNO=@PolNo and MIMSUN1000.PARENTCOMPCODE=@CompanyCode

  UNION

  SELECT  DISTINCT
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
  'PRE AUTH ISSUED' AS [STATUS],
  CASE WHEN ISNULL(MIMSCLINT1005.ESTCOST,'')='' THEN [mimscore].[GetCashlessREQAmount](MIMSCLINT1005.FILENO) ELSE MIMSCLINT1005.ESTCOST END AS [CLAIM AMT],
  [mimscore].[GetCashlessAmount](MIMSCLINT1005.FILENO)   as   [incurred Amount],

  MIMSFINAPP1000.DEDUCTION as Deduction ,

  CASE WHEN MIMSFINAPP1000.CLAIMFLOAT=1 THEN MIMSFINAPP1000.FLOATDT ELSE '' END  AS [Approve DATE],
  isnull(VIEWCHQ.CHQNO,' ')  AS [UTR No],
  VIEWCHQ.CHQDATE AS  [UTR Date],
  VIEW_ICD3LEVEL.c_code AS [Icd 10 Codes Level 1],
  VIEW_ICD3LEVEL.p_code AS [Icd 10 Codes Level 2],
  VIEW_ICD3LEVEL.g_code AS [Icd 10 Codes Level 3],
  VIEW_ICD3LEVEL.c_desc AS [Icd 10 Code Description Level 1],
  VIEW_ICD3LEVEL.p_desc AS [Icd 10 Code Description Level 2],
  VIEW_ICD3LEVEL.g_desc AS [Icd 10 Code Description Level 3],

  CASE WHEN SUBSTRING(MIMSCLINT1005.FILENO,13,1)='C' THEN 'CASHLESS' ELSE CASE WHEN  SUBSTRING(MIMSCLINT1005.FILENO,13,1)='R' THEN 'REIMBURSEMENT' ELSE '' END END AS CLAIM_TYPE,
  case when isnull(mimsclm1000.Disease,' ')= ''
  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as Disease,
  isnull(IMENCAREP1000.CARENAME,' ')  as  Hospital_NAME,
  CARESTATE AS HOSP_STATE,
  CARECITY AS HOSP_CITY,

  CASE WHEN IMENCAREP1000.STATUS='Y' AND IMENCAREP1000.AUTHORISE=1 AND IMENCAREP1000.Live='Y' THEN 'NETWORK' ELSE 'NON-NETWORK' END AS HOSP_STATUS,

  CASE WHEN MIMSCLM1000.PRECA=2 THEN  MIMSCLM1000.FCDT ELSE '' END AS REJECTION_DATE,
  'MAIN CLAIM'    AS HOSP_TYPE,
  CASE WHEN MIMSCLM1000.PRECA=3 THEN dbo.[fn_QRYshow](MIMSCLINT1005.FILENO) ELSE '' END AS QUERY_REMARKS,
  CASE WHEN MIMSCLM1000.PRECA=2 THEN dbo.[fn_rejshow](MIMSCLINT1005.FILENO) ELSE '' END AS REJECTION_REASON,
  CASE WHEN MIMSCLM1000.PRECA=1 THEN dbo.[fn_DEDshow](MIMSCLINT1005.FILENO) ELSE '' END AS DED_REMARKS,si AS SUM_INSURED

  FROM            VIEW_ICD3LEVEL RIGHT OUTER JOIN
  MIMSCLINT1005 INNER JOIN
  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO, 1, 6) = MIMSUN1000.offcode AND MIMSCLINT1005.MISBRID = MIMSUN1000.BRID ON
  VIEW_ICD3LEVEL.FILENO = MIMSCLINT1005.FILENO LEFT OUTER JOIN
  MIMSCLICD1000 ON MIMSCLINT1005.FILENO = MIMSCLICD1000.FILENO LEFT OUTER JOIN
  IMENCAREP1000 ON MIMSCLINT1005.NPCODE = IMENCAREP1000.CAREPROVIDERCODE LEFT OUTER JOIN
  IMENSMEM1000 ON MIMSCLINT1005.MEMCODE = IMENSMEM1000.MemCode LEFT OUTER JOIN
  MIMSCLM1000 ON MIMSCLINT1005.FILENO = MIMSCLM1000.FILENO LEFT OUTER JOIN
  VIEWCHQ RIGHT OUTER JOIN
  MIMSFINAPP1000 ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO ON MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
  WHERE     (MIMSCLINT1005.FCDT <=@Todt) AND (MIMSUN1000.OFFTYPE NOT LIKE 'REG%')
  AND (MIMSCLINT1005.CASHLESSREIMB = 0)  AND (MIMSUN1000.AUTHORISE = 1)
  AND MIMSCLINT1005.POLNO=@PolNo and MIMSUN1000.PARENTCOMPCODE=@CompanyCode
  AND FURCL=0
  AND MIMSCLINT1005.FILENO NOT IN (SELECT FILENO FROM MIMSCLINT1005 WHERE CASHLESSREIMB=1)
  AND MIMSCLINT1005.FILENO  IN (SELECT FILENOS FROM IMENSCLCS1003  GROUP BY FILENOS  HAVING SUM(AAMOUNT)>0)
 end

 else if @Flag='10'
 begin

        set @Sql='SELECT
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
  case when MIMSCLM1000.PRECA = 1 AND CLAIMFLOAT=1 then ''Approved''
   when MIMSCLM1000.PRECA = 2 then ''Rejected''
   when MIMSCLM1000.PRECA = 3 and dbo.Fn_GetQueryStatus(MIMSCLINT1005.FileNo) = ''N'' then ''Query''
   when MIMSCLM1000.PRECA = 3 and dbo.Fn_GetQueryStatus(MIMSCLINT1005.FileNo) = ''Y'' then ''Under Process''
   else ''Under Process'' end AS [STATUS],

  MIMSCLINT1005.ESTCOST AS [CLAIM AMT],
  case when CLAIMFLOAT=1 then    isnull(MIMSFINAPP1000.NETAMT,0) else
  dbo.[fn_libamt](MIMSCLINT1005.FILENO) end as   [incurred Amount],
  MIMSFINAPP1000.DEDUCTION as Deduction ,
  CASE WHEN MIMSFINAPP1000.CLAIMFLOAT=1 THEN MIMSFINAPP1000.FLOATDT ELSE '''' END  AS [Approve DATE],
  isnull(VIEWCHQ.CHQNO,'' '')  AS [UTR No],
  VIEWCHQ.CHQDATE AS  [UTR Date],
  VIEW_ICD3LEVEL.c_code AS [Icd 10 Codes Level 1],
  VIEW_ICD3LEVEL.p_code AS [Icd 10 Codes Level 2],
  VIEW_ICD3LEVEL.g_code AS [Icd 10 Codes Level 3],
  VIEW_ICD3LEVEL.c_desc AS [Icd 10 Code Description Level 1],
  VIEW_ICD3LEVEL.p_desc AS [Icd 10 Code Description Level 2],
  VIEW_ICD3LEVEL.g_desc AS [Icd 10 Code Description Level 3],
  CASE WHEN SUBSTRING(MIMSCLINT1005.FILENO,13,1)=''C'' THEN ''CASHLESS'' ELSE CASE WHEN  SUBSTRING(MIMSCLINT1005.FILENO,13,1)=''R'' THEN ''REIMBURSEMENT'' ELSE '''' END END AS CLAIM_TYPE,
  case when isnull(mimsclm1000.Disease,'' '')= ''''
  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as Disease,
  isnull(IMENCAREP1000.CARENAME,'' '')  as  Hospital_NAME,
  CARESTATE AS HOSP_STATE,
  CARECITY AS HOSP_CITY,
  CASE WHEN IMENCAREP1000.STATUS=''Y'' AND IMENCAREP1000.AUTHORISE=1 AND IMENCAREP1000.Live=''Y'' THEN ''NETWORK'' ELSE ''NON-NETWORK'' END AS HOSP_STATUS,
  CASE WHEN MIMSCLM1000.PRECA=2 THEN  MIMSCLM1000.FCDT ELSE '''' END AS REJECTION_DATE,
  CASE WHEN MIMSCLINT1005.HOSPTYPE=''H'' THEN ''MAIN CLAIM'' ELSE CASE WHEN MIMSCLINT1005.HOSPTYPE=''P'' THEN ''PRE-POST CLAIM''
  ELSE CASE WHEN MIMSCLINT1005.HOSPTYPE=''O'' THEN ''OPD CLAIM'' ELSE  CASE WHEN MIMSCLINT1005.HOSPTYPE=''T'' THEN ''HEALTH CHECKUP''  ELSE '''' END END END END AS HOSP_TYPE,
  CASE WHEN MIMSCLM1000.PRECA=3 THEN dbo.[fn_QRYshow](MIMSCLINT1005.FILENO) ELSE '''' END AS QUERY_REMARKS,
  CASE WHEN MIMSCLM1000.PRECA=2 THEN dbo.[fn_rejshow](MIMSCLINT1005.FILENO) ELSE '''' END AS REJECTION_REASON,
  CASE WHEN MIMSCLM1000.PRECA=1 THEN dbo.[fn_DEDshow](MIMSCLINT1005.FILENO) ELSE '''' END AS DED_REMARKS,si AS SUM_INSURED
  FROM            VIEW_ICD3LEVEL RIGHT OUTER JOIN
  MIMSCLINT1005 INNER JOIN
  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO, 1, 6) = MIMSUN1000.offcode AND MIMSCLINT1005.MISBRID = MIMSUN1000.BRID ON
  VIEW_ICD3LEVEL.FILENO = MIMSCLINT1005.FILENO LEFT OUTER JOIN
  MIMSCLICD1000 ON MIMSCLINT1005.FILENO = MIMSCLICD1000.FILENO LEFT OUTER JOIN
  IMENCAREP1000 ON MIMSCLINT1005.NPCODE = IMENCAREP1000.CAREPROVIDERCODE LEFT OUTER JOIN
  IMENSMEM1000 ON MIMSCLINT1005.MEMCODE = IMENSMEM1000.MemCode LEFT OUTER JOIN
  MIMSCLM1000 ON MIMSCLINT1005.FILENO = MIMSCLM1000.FILENO LEFT OUTER JOIN
  VIEWCHQ RIGHT OUTER JOIN
  MIMSFINAPP1000 ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO ON MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
  inner join MIMSP1000 mimsp on mimsp.PCODE=MIMSCLINT1005.PropCODE
  where MIMSCLINT1005.FCDT>=''04/01/2017 0:00'' and AGCODE='''+@AgCode+'''
  AND (MIMSUN1000.OFFTYPE NOT LIKE ''REG%'') AND (MIMSCLINT1005.RECTYPE = 1)
  AND (MIMSCLINT1005.CASHLESSREIMB = 1) AND (MIMSUN1000.AUTHORISE = 1)'

  if @RO!=''
  begin
  set @Sql= @Sql+'  AND MIMSCLINT1005.polno= '''+ @RO+'''  '
  end

  set @Sql1= ' union  SELECT  DISTINCT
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
  ''PRE AUTH ISSUED'' AS [STATUS],
  CASE WHEN ISNULL(MIMSCLINT1005.ESTCOST,'''')='''' THEN [mimscore].[GetCashlessREQAmount](MIMSCLINT1005.FILENO) ELSE MIMSCLINT1005.ESTCOST END AS [CLAIM AMT],
  [mimscore].[GetCashlessAmount](MIMSCLINT1005.FILENO)   as   [incurred Amount],

  MIMSFINAPP1000.DEDUCTION as Deduction ,

  CASE WHEN MIMSFINAPP1000.CLAIMFLOAT=1 THEN MIMSFINAPP1000.FLOATDT ELSE '''' END  AS [Approve DATE],
  isnull(VIEWCHQ.CHQNO,'' '')  AS [UTR No],
  VIEWCHQ.CHQDATE AS  [UTR Date],
  VIEW_ICD3LEVEL.c_code AS [Icd 10 Codes Level 1],
  VIEW_ICD3LEVEL.p_code AS [Icd 10 Codes Level 2],
  VIEW_ICD3LEVEL.g_code AS [Icd 10 Codes Level 3],
  VIEW_ICD3LEVEL.c_desc AS [Icd 10 Code Description Level 1],
  VIEW_ICD3LEVEL.p_desc AS [Icd 10 Code Description Level 2],
  VIEW_ICD3LEVEL.g_desc AS [Icd 10 Code Description Level 3],

  CASE WHEN SUBSTRING(MIMSCLINT1005.FILENO,13,1)=''C'' THEN ''CASHLESS'' ELSE CASE WHEN  SUBSTRING(MIMSCLINT1005.FILENO,13,1)=''R'' THEN ''REIMBURSEMENT'' ELSE '''' END END AS CLAIM_TYPE,
  case when isnull(mimsclm1000.Disease,'' '')= ''''
  then MIMSCLINT1005.Diseases else mimsclm1000.Disease end as Disease,
  isnull(IMENCAREP1000.CARENAME,'' '')  as  Hospital_NAME,
  CARESTATE AS HOSP_STATE,
  CARECITY AS HOSP_CITY,

  CASE WHEN IMENCAREP1000.STATUS=''Y'' AND IMENCAREP1000.AUTHORISE=1 AND IMENCAREP1000.Live=''Y'' THEN ''NETWORK'' ELSE ''NON-NETWORK'' END AS HOSP_STATUS,

  CASE WHEN MIMSCLM1000.PRECA=2 THEN  MIMSCLM1000.FCDT ELSE '''' END AS REJECTION_DATE,
  ''MAIN CLAIM''    AS HOSP_TYPE,
  CASE WHEN MIMSCLM1000.PRECA=3 THEN dbo.[fn_QRYshow](MIMSCLINT1005.FILENO) ELSE '''' END AS QUERY_REMARKS,
  CASE WHEN MIMSCLM1000.PRECA=2 THEN dbo.[fn_rejshow](MIMSCLINT1005.FILENO) ELSE '''' END AS REJECTION_REASON,
  CASE WHEN MIMSCLM1000.PRECA=1 THEN dbo.[fn_DEDshow](MIMSCLINT1005.FILENO) ELSE '''' END AS DED_REMARKS,si AS SUM_INSURED

  FROM            VIEW_ICD3LEVEL RIGHT OUTER JOIN
  MIMSCLINT1005 INNER JOIN
  MIMSUN1000 ON SUBSTRING(MIMSCLINT1005.POLNO, 1, 6) = MIMSUN1000.offcode AND MIMSCLINT1005.MISBRID = MIMSUN1000.BRID ON
  VIEW_ICD3LEVEL.FILENO = MIMSCLINT1005.FILENO LEFT OUTER JOIN
  MIMSCLICD1000 ON MIMSCLINT1005.FILENO = MIMSCLICD1000.FILENO LEFT OUTER JOIN
  IMENCAREP1000 ON MIMSCLINT1005.NPCODE = IMENCAREP1000.CAREPROVIDERCODE LEFT OUTER JOIN
  IMENSMEM1000 ON MIMSCLINT1005.MEMCODE = IMENSMEM1000.MemCode LEFT OUTER JOIN
  MIMSCLM1000 ON MIMSCLINT1005.FILENO = MIMSCLM1000.FILENO LEFT OUTER JOIN
  VIEWCHQ RIGHT OUTER JOIN
  MIMSFINAPP1000 ON VIEWCHQ.FILENOS = MIMSFINAPP1000.FILENO ON MIMSCLM1000.FILENO = MIMSFINAPP1000.FILENO
  inner join MIMSP1000 mimsp on mimsp.PCODE=MIMSCLINT1005.PropCODE
  where AGCODE='''+@AgCode+''' and (MIMSCLINT1005.FCDT <='''+@Todt+''') AND (MIMSUN1000.OFFTYPE NOT LIKE ''REG%'')
  AND (MIMSCLINT1005.CASHLESSREIMB = 0) AND (MIMSUN1000.AUTHORISE = 1)
  AND FURCL=0
  AND MIMSCLINT1005.FILENO NOT IN (SELECT FILENO FROM MIMSCLINT1005 WHERE CASHLESSREIMB=1)
  AND MIMSCLINT1005.FILENO  IN (SELECT FILENOS FROM IMENSCLCS1003  GROUP BY FILENOS  HAVING SUM(AAMOUNT)>0)'
   if @RO!=''
   begin
    set @Sql1= @Sql1+'  AND MIMSCLINT1005.polno= '''+ @RO+'''  '
   end

  print (@Sql+@Sql1)
  exec (@Sql+@Sql1)

 end

end
