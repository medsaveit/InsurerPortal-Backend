CREATE PROCEDURE [dbo].[Usp_ValidateUserNewMPPower]
@UserName as varchar(50),
@UserPass as Varchar(100),
@polno as varchar(100)
AS
BEGIN
    if exists (select top 1 polno from MIMSMP1000 where polno = @polno)
    begin
        Declare @ActiveLogin as int, @LoginIP as varchar(20)
        set @ActiveLogin = 0
        set @LoginIP = ''

        insert into medlogin1002(loginid, LOGINPASS, logindate, LoginFlg)
        values (@UserName, master.dbo.sp_MyCLREncrpt(@UserPass), getdate(), 0)

        if exists(select LoginId from MedLogin1007 where LoginId=@UserName and Active=1)
        Begin
            select @LoginIP = LoginIP from MedLogin1007 where LoginId=@UserName and Active=1
        End

        if @username = 'MPAdmin2_'
        begin
            select '0' as code, '1' AS HCODE, a.LOGINCHECK, a.loginid, a.BRANCH, a.NAME, UserGroupId,
            b.grp_desp, a.AUTHORISE, a.RowId, a.GRPLOGIN,
            @ActiveLogin as ActiveLogIn, @LoginIP as LoginIP, ISNULL(INOUT, 0) as INOUT,
            isnull(DATEDIFF(DAY, UserPassLUDT, GETDATE()), 0) as DAYSPEN, a.USERLEVEL, a.inscomp,
            a.BRANCH as BRID, PSWChange, @polno as polno, MobileNo
            from medlogin a left outer join MIMSGROUP1000 b on a.UserGroupId = b.grp_id and b.IsActive=1
            where a.LOGINID=@UserName and STATUS='1' and BODOCODE=@polno
        end
        else if @polno = '1000002825005'
        begin
            select '0' as code, '1' AS HCODE, a.LOGINCHECK, a.loginid, a.BRANCH, a.NAME, UserGroupId,
            case when (a.loginid like '%ADMIN1%' and bodocode = '1000002825005') then 'MPCZ1'
                 when (a.loginid like '%ADMIN2%' and bodocode = '1000002825005') then 'MPCZ2'
                 when (a.loginid like '%ADMIN3%' and bodocode = '1000002825005') then 'MPCZ3'
                 when a.loginid like '%NODAL%' then 'MPCZ32'
                 else a.loginid end as grp_desp, a.AUTHORISE, a.RowId, a.GRPLOGIN,
            @ActiveLogin as ActiveLogIn, @LoginIP as LoginIP, ISNULL(INOUT, 0) as INOUT,
            isnull(DATEDIFF(DAY, UserPassLUDT, GETDATE()), 0) as DAYSPEN, a.USERLEVEL, a.inscomp,
            a.BRANCH as BRID, PSWChange, @polno as polno, MobileNo
            from medlogin a left outer join MIMSGROUP1000 b on a.UserGroupId = b.grp_id and b.IsActive=1
            where a.LOGINID=@UserName and pwdcompare(@UserPass, userpass) = 1 and STATUS='1' and BODOCODE=@polno
        end
        else
        begin
            select '0' as code, '1' AS HCODE, a.LOGINCHECK, a.loginid, a.BRANCH, a.NAME, UserGroupId,
            case when (a.loginid like '%ADMIN1%' and bodocode = '1000002825005') then 'MPCZ1'
                 when (a.loginid like '%ADMIN2%' and bodocode = '1000002825005') then 'MPCZ2'
                 when (a.loginid like '%ADMIN3%' and bodocode = '1000002825005') then 'MPCZ3'
                 when a.loginid like '%NODAL%' then 'MPCZ32'
                 else a.loginid end as grp_desp, a.AUTHORISE, a.RowId, a.GRPLOGIN,
            @ActiveLogin as ActiveLogIn, @LoginIP as LoginIP, ISNULL(INOUT, 0) as INOUT,
            isnull(DATEDIFF(DAY, UserPassLUDT, GETDATE()), 0) as DAYSPEN, a.USERLEVEL, a.inscomp,
            a.BRANCH as BRID, PSWChange, @polno as polno, MobileNo
            from medlogin a left outer join MIMSGROUP1000 b on a.UserGroupId = b.grp_id and b.IsActive=1
            where a.LOGINID=@UserName and pwdcompare(@UserPass, userpass) = 1 and STATUS='1' and BODOCODE=@polno
        end
    end
END
GO
