CREATE PROCEDURE [dbo].[usp_checkfirsttimeuser]
@UserName as varchar(100)='',
@pass varchar(30)='',
@type int=0
AS
BEGIN
    if @type=1
    begin
        select * from MEDLOGIN
        where LOGINID=Ltrim(Rtrim(@UserName))
        and LOGINPASS=Ltrim(Rtrim(@pass))
        and STATUS=1
        and DEPT=1
    end
    else
    begin
        select PSWChange from MEDLOGIN
        where LOGINID=@UserName
    end
END
GO
