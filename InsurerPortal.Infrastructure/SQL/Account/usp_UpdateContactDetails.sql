CREATE PROCEDURE [dbo].[usp_UpdateContactDetails]
@Name varchar(30)='',
@AgCode varchar(30)='',
@MobileNo varchar(10)='',
@EmailID varchar(30)='',
@LUBY varchar(30)='',
@flag char='1'
AS
BEGIN
    if @flag='1'
    begin
        if exists (select * from MIMSAG1000 where AgentCode=@AgCode)
        begin
            update MIMSAG1000
            set Name=@Name, MOBILE=@MobileNo, EMAIL=@EmailID, LUBY=@LUBY, LUDT=GETDATE()
            where AgentCode=@AgCode
        end
        else
        begin
            insert into MIMSAG1000(name, AgentCode, Mobile, Email)
            values(@Name, @AgCode, @MobileNo, @EmailID)
        end
    end
    else if @flag='2'
    begin
        select Name, MOBILE, EMAIL from MIMSAG1000 where AgentCode=@AgCode
    end
END
GO
