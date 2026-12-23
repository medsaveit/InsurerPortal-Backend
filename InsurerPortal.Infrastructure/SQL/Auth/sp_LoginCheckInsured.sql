CREATE PROCEDURE [dbo].[sp_LoginCheckInsured]
@polno varchar(30),
@birthdate varchar(20)
AS
BEGIN
    declare @year varchar(4)
    declare @month char(2)
    declare @day char(2)

    declare @date varchar(20)
    set @year=substring(@birthdate,5,9)
    set @month=substring(@birthdate,3,4)
    set @day=substring(@birthdate,1,2)
    set @date=(@year+@month+@day)

    select [sample-birth-date], [sample-policy-number], * from mimscore.lic
    where [sample-relationship]='L'
    and [sample-policy-number]=@polno
    and [sample-birth-date]=(@year+@month+@day)
END
GO
