CREATE PROCEDURE [dbo].[usp_UpdateInsurerContactDetails]
@Name varchar(20)='',
@MobileNo varchar(10)='',
@EmailID varchar(30)='',
@ICCode varchar(30)='',
@LUBY varchar(30)='',
@AgCode varchar(100)='',
@flag char='1'
AS
BEGIN
    if @flag='1'
    begin
        update MIMSCORE.MIMSINS1000
        set ContactPerson=@Name, NEMAIL=@EmailID, MOBILE=@MobileNo, LUBY=@LUBY, LUDT=GETDATE()
        where OFFCODE=@ICCode
    end
    if @flag='2'
    begin
        select ContactPerson, NEMAIL, MOBILE from mimscore.MIMSINS1000 where OFFCODE=@ICCode
    end
END
GO
