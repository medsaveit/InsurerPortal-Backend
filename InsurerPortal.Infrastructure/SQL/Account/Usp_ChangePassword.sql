CREATE PROCEDURE [dbo].[Usp_ChangePassword]
(
@OldPass varchar(50),
@NPass varchar(50),
@Fcby varchar(50)
)
AS
BEGIN
    if exists(select UserPass from MEDLOGIN where LOGINID=@Fcby and master.dbo.sp_MyCLRDecrpt(LOGINPASS)=@oldpass)
    BEGIN
        update MEDLOGIN
        set LOGINPASS=master.dbo.sp_MyCLREncrpt(@NPass),
            PSWChange=1,
            PSWChangeDT=GETDATE(),
            USERPASS=PWDENCRYPT(@NPass)
        where LOGINID=@Fcby and master.dbo.sp_MyCLRDecrpt(LOGINPASS)=@OldPass
    END
END
GO
