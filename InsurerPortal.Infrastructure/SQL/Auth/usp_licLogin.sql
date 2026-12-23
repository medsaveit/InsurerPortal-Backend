CREATE PROCEDURE [dbo].[usp_licLogin]
@User varchar(30),
@Password varchar(100)
AS
BEGIN
    select GRPLOGIN, BODOCODE from MEDLOGIN
    where LOGINID=@User and LOGINPASS=@Password
END
GO
