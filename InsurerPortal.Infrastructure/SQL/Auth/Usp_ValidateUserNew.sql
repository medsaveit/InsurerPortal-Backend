CREATE PROCEDURE [dbo].[Usp_ValidateUserNew]
@UserName as varchar(50),
@UserPass as Varchar(100)
AS
BEGIN
    IF LEN(@UserName) >= 4 AND LEFT(@UserName, 4) IN ('C001', 'B001', 'B002')
    BEGIN
        select '1' AS HCODE, CAREPROVIDERCODE as loginid, '' as BRANCH, '' as NAME, '' as UserGroupId,
        '' as RowId, '' as GRPLOGIN, '' as inscomp, '' as USERLEVEL, LoginStatus as AUTHORISE, '0' as code,
        1 as INOUT, 0 as ActiveLogIn, 0 as LOGINCHECK
        from imencarep1000
        where status='Y' and UPPER(LTRIM(RTRIM(CAREPROVIDERCODE)))=@UserName and LTRIM(RTRIM(HPass))=@UserPass
    END
    else
    begin
        Declare @ActiveLogin as int, @LoginIP as varchar(20)
        set @ActiveLogin = 0
        set @LoginIP = ''

        if exists(select LoginId from MedLogin1007 where LoginId=@UserName and Active=1)
        Begin
            select @LoginIP = LoginIP from MedLogin1007 where LoginId=@UserName and Active=1
        End

        if @username in ('MPAdmin1', 'MPAdmin2', 'MPAdmin3')
        begin
            select '0' as code, '1' AS HCODE, a.LOGINCHECK, a.loginid, a.BRANCH, a.NAME, UserGroupId,
            b.grp_desp, 0 as AUTHORISE, a.RowId, a.GRPLOGIN,
            @ActiveLogin as ActiveLogIn, @LoginIP as LoginIP, ISNULL(INOUT, 0) as INOUT,
            isnull(DATEDIFF(DAY, UserPassLUDT, GETDATE()), 0) as DAYSPEN, a.USERLEVEL, a.inscomp,
            a.BRANCH as BRID, PSWChange
            from medlogin a left outer join MIMSGROUP1000 b on a.UserGroupId = b.grp_id and b.IsActive=1
            where a.LOGINID=@UserName and pwdcompare(@UserPass, userpass) = 1 and STATUS='1'
        end
        else
        begin
            select '0' as code, '1' AS HCODE, a.LOGINCHECK, a.loginid, a.BRANCH, a.NAME, UserGroupId,
            b.grp_desp, a.AUTHORISE, a.RowId, a.GRPLOGIN,
            @ActiveLogin as ActiveLogIn, @LoginIP as LoginIP, ISNULL(INOUT, 0) as INOUT,
            isnull(DATEDIFF(DAY, UserPassLUDT, GETDATE()), 0) as DAYSPEN, a.USERLEVEL, a.inscomp,
            a.BRANCH as BRID, PSWChange
            from medlogin a left outer join MIMSGROUP1000 b on a.UserGroupId = b.grp_id and b.IsActive=1
            where a.LOGINID=@UserName and pwdcompare(@UserPass, userpass) = 1 and STATUS='1'
        end
    end
END
GO
