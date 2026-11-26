--create database SunriseCo;

alter database SunriseCo modify name = SunriseItd;

sp_renameDB SunriseItd, BrightStars;

alter database BrightStars set single_user with rollback immediate;
drop database BrightStars;

create database SunriseCo;

use SunriseCo;
create table Sectors 
(
   Id int,
   Name nvarchar(50),
   Description nvarchar(max),
);

select Id, Name from Sectors;
select * from Sectors;

insert into Sectors (Id, Name, Description) values (10, 'A' , 'Sectors A');
insert into Sectors (Id, Name, Description) values (20, 'B' , 'Sectors B');
insert into Sectors (Id, Name, Description) values (30, 'C' , 'Sectors c');
insert into Sectors (Id, Name, Description) 
values (40, 'D' , 'Sectors D'),
       (50, 'E' , 'Sectors E'),
       (60, 'F' , 'Sectors F'),
       (70, 'G' , 'Sectors G'),
       (80, 'H' , 'Sectors H');

select * from Sectors;

update Sectors set Name = 'S', 
Description = 'The Sector S' where Id = 40;

delete from Sectors where Id = 50;

use SunriseCo;

select * from Employees

create table Departments
(
	Id int primary key identity(1, 1),
	Name nvarchar(60) not null,
	Description nvarchar(max)
)

select * from Departments;
insert into Departments(Name, Description)
values('Web Dev', 'Web Development'),
      ('QA', 'Quality Assurance'),
	  ('Mob Dev', 'Mobile App Development');

insert into Departments(Name) values('ABC');
insert into Departments(Description, Name) values('Top Managment', 'TM');

create table Employees
(
	Id int primary key identity(1,1),
	FullName nvarchar(60) not null,
	NationalId nvarchar(14) unique,
	BirthDate datetime2,
	Position nvarchar(30),
	Country nvarchar(25) default 'Egypt',
	Salary decimal(18,2) check(Salary >= 6000 and Salary <= 60000),
	IsActive bit,
	DepartmentId int foreign key references Departments(Id) on delete no action,
	ManagerId int foreign key references Employees(Id) on delete no action
);

insert into Employees(FullName, NationalId, BirthDate, Position, Salary, IsActive, DepartmentId, ManagerId)
values('Osama Ahmed', '10020030040055', '1980/2/25 18:35:45', 'CEO', 29500.75, 1, 4, null);
insert into Employees values('Bahaa Mahmoud', '60005000400033', '1980/5/16 20:35:45', 'CTO', 'Egypt', 25000, 1, 4, 1);
insert into Employees values('Bassam Ali', '10203040506', '1985/10/27 09:11:58','Team Leader', 'Egypt', 22500, 1, 1, 2);
insert into Employees values('Wael Ali', '11122233344455', '1991/10/15 20:35:45', 'Team Leader', 'Egypt', 21500.25, 1, 2, 2);
insert into Employees values('Bahaa Hassan', '10002000300044', '1993/12/29 16:25:15', 'Senior Tester', 'Sudan', 12500.25, 1, 2, 4);
insert into Employees values('Mostafa Mohammed', '11022033044', '1992/11/27 20:35:45', 'Senior Developer', 'Kuwait', 15000.75, 1, 1, 3);
insert into Employees values('Zeyad Hassan', '11002200330044', '1997/10/15 20:35:45', 'Developer', 'Egypt', 9200, 1, 1, 3);
insert into Employees values('Ahmed Omar', '30002000100099', '1998/11/25 20:35:45', 'Tester', 'Sudan', 6400, 1, 2, 4);
insert into Employees values('Hossam Ali', '90008000700066', '1988/10/27 21:35:45', 'Developer', 'Sudan', 10500, 1, 1, 3);
insert into Employees values('Osama Omar', '90007000500033', '1994/7/20 23:35:45', 'Developer', 'Egypt', 11750, 1, 1, 3);
insert into Employees values('Amr Othamn', '20004000600088', '1990/3/15 10:15:45', 'Developer', 'Sudan', 12500, 1, 1, 3);
insert into Employees values('Ayman Sallam', '99988877766655', '1987/12/13 17:11:58', 'Tester', 'Egypt', 12500, 1, 1, 4);
insert into Employees values('Nabil Omar', '10102020304', '1986/11/20 07:11:58','Senior Developer', 'Sudan', 17250, 1, 1, 3);
insert into Employees values('Mahmoud Ahmed', '90807060504', '1995/5/27 15:11:58','Tester', 'Sudan', 19500, 1, 2, 4);
insert into Employees values('Osama Mostafa', '99988877766', '1998/10/23 11:25:45','Tester', 'Egypt', 9500, 1, 2, 4);

select * from Employees where Position = 'Developer'

select * from Employees where Position != 'Developer'
select * from Employees where Position <> 'Developer'

select * from Employees where Position = 'Developer' and Country='Egypt'

select * from Employees where Salary >= 19500
select * from Employees where Salary >= 10500 and Salary <= 12500

select * from Employees where Salary between 10500 and 12500
select * from Employees where Salary not between 10500 and 12500

select * from Employees where Country = 'Kuwait' or Country = 'Sudan'

select * from Employees where Country in ('Kuwait', 'Sudan')
select * from Employees where Country not in ('Kuwait', 'Sudan')

select FullName +' ('+ Position +')' as Emplyee from Employees ;

select * from Employees where FullName like 'Mohammed%';
select * from Employees where FullName like '%Ali';
select * from Employees where FullName like '%am%';
select * from Employees where FullName like '_sama%';
select * from Employees where FullName like '%Al_';
select * from Employees where FullName like '[OWZ]%';
select * from Employees where FullName like '%[bt]%';
select * from Employees where FullName like '%[dn]';
select * from Employees where FullName not like '[OWZ]%';
select * from Employees where FullName like '[^OWZ]%';

select * from Employees order by FullName asc;
select * from Employees order by FullName; 
select * from Employees order by FullName;
select * from Employees order by Salary asc;
select * from Employees order by Salary desc;
select* from Employees order by Id asc;
select * from Employees order by Id desc;
select * from Employees order by country asc, FullName asc;
--
select top 3 * from Employees;
select top 3 * from Employees order by FullName asc;
select top 3 * from Employees order by FullName desc;
-- distinct
select distinct Country from Employees;
select distinct Position from Employees;



select distinct Position from Employees;
select distinct Country from Employees;
select distinct Position,Country from Employees;

select FullName as Name , Position as Job from Employees;
select FullName as Employee , Position as Job from Employees;
select FullName as [Full Name] , Position as Job from Employees;
select FullName as 'Full Name' , Position as Job from Employees;

select *,(Salary * 12) as [Annual Salary] from Employees;
select *,(Salary * 12) as 'Annual Salary' from Employees;

alter table Employees add Annual_Salary as (Salary * 12);

select *from Employees;

select sum (Salary) as 'Total Salaries' from Employees ;
select sum (Salary) as 'Egypt Salaries' from Employees where Country = 'Egypt' ;

update Employees set Salary = null where Id = 4 ; 
select * from Employees where Id = 4 ;

select Count(Id) as 'Number of Employees' from Employees ;
select Count(Salary) as 'Number of Salaries' from Employees ;
select Count(Salary) as 'less than 10000 Salaries' from Employees where Salary < 10000;

select avg(Salary) as 'Average Salary' from Employees ;
select avg(Salary) as 'Egypt Average Salary' from Employees where country = 'Egypt';

select max(Salary) as 'Max Salary' from Employees;
select min(Salary) as 'Min Salary' from Employees;

select Country,COUNt(Id) as 'Number of Employees' from Employees group by Country;
select Country,COUNt(*) as 'Number of Employees' from Employees group by Country;

select Position,COUNt(Id) as 'Number of Employees' from Employees group by Position;
select Position,COUNt(*) as 'Number of Employees' from Employees group by Position;

select DepartmentId,COUNt(Id) as 'Number of Employees' from Employees group by DepartmentId;
select DepartmentId,COUNt(*) as 'Number of Employees' from Employees group by DepartmentId;

select Country,Position,COUNt(Id) as 'Number of Employees' from Employees group by Country,Position;
select Country,Position,COUNt(*) as 'Number of Employees' from Employees group by Country,Position;

select Country,Sum(Salary) as 'Total Salaries' from Employees group by Country;

select Position,COUNt(Id) as 'Egyptian Employees' from Employees where Country='Egypt' group by Position;
select Position,COUNt(Id) as 'Number of Employees' from Employees  group by Position Having count(Id)>2;

declare @Number_Of_Branches tinyint;

set @Number_Of_Branches = 15;

declare @Number_Of_Employees tinyint = 75;

select @Number_Of_Branches;
print(@Number_Of_Employees);
print @Number_Of_Employees;

select DATALENGTH(@Number_Of_Branches) as "@Number_Of_Branches";

declare @Price decimal(18,2) = 1750.25;
select 'price : ' + CAST(@Price as nvarchar);
select 'price : ' + CONVERT(nvarchar,@Price);

declare @hiringDateTime datetime2 ='2015-11-27 10:15:20';

select 'Hiring Date Time : '+ CAST(@hiringDateTime as nvarchar);
select 'Hiring Date Time : '+ CONVERT(nvarchar,@hiringDateTime,101);
select 'Hiring Date Time : '+ CONVERT(nvarchar,@hiringDateTime,102);
select 'Hiring Date Time : '+ CONVERT(nvarchar,@hiringDateTime,103);
select 'Hiring Date Time : '+ CONVERT(nvarchar,@hiringDateTime,104);

select DATALENGTH(@hiringDateTime);

declare @score float = 21.25;

if (@score >= 90) 
     select 'Perfect';
else if (@score >= 80) 
     select 'Very good';
else if (@score >= 65) 
     select 'Good';
else if (@score >= 50) 
     select 'Passed';
else if (@score >= 40) 
     select 'Poor';
else 
      select 'Very poor';

select FullName ,case when Country = 'Egypt' then 'Citizen' end from Employees;

select FullName ,case when Country = 'Egypt' then 'P Citizen' else 'Foreigner' end from Employees;

update Employees set IsActive = 0 where id = 8 or id = 10;
update Employees set IsActive = null where id in(12 , 14);

select * from Employees;

select FullName ,case when  IsActive = 1 then 'Available' when IsActive = 0 then'Unavailable' else 'Unspecified' end from Employees;

declare @i int = 0;
while (@i < 10)
begin 
    print @i + 1;
    set @i += 1;

end

declare @j int = 0;
while (@j < 10)
begin 
    set @j += 1;
	if (@j % 2 = 0)
	begin
	    continue;
	end
	print @j;


end

declare @k int = 0 
while (@k <10)
begin
   set @k +=1 
   print @k

if(@k = 5)
   break
end

insert into Departments (Name, Description) values('TS', 'Technical Support')
update Employees set DepartmentId= null where Id in (6,8,11);

select * from Departments inner join Employees on Departments.Id = Employees. DepartmentId;
select * from Employees inner join Departments on Departments.Id = Employees. DepartmentId;

select Employees. Id as Employee_Id, FullName, Position, Departments. Id as Department_Id,
Name as Department_Name, Description as Department_Description
from Employees inner join Departments on Employees. DepartmentId = Departments. Id;



select Employees1.FullName, Employees1.Position,
Employees2.FullName as Manager, Employees2. Position as Manager_Position

from Employees as Employees1 inner join Employees as Employees2 
on Employees1. ManagerId = Employees2.Id

select * from Employees left join Departments on Employees. DepartmentId = Departments. Id;

select * from Departments right join Employees on Departments.Id = Employees.DepartmentId;
select * from Employees right join Departments on Employees.DepartmentId = Departments.Id;


select * from Departments full join Employees on Departments.Id = Employees.DepartmentId;
select * from Employees full join Departments on Employees.DepartmentId = Departments.Id;


select FullName , Position , (select Name from Departments where Id = DepartmentId )as Department from Employees
where  DepartmentId is not null

select FullName , position , Name as  Department from Employees inner join Departments
on Employees.DepartmentId = Departments.Id

select * from Employees
insert into Employees values ('Ayman Salah','90909080808070','1993-3-15 00:00:00',(select Position from Employees where Id = 9),
'Egypt',13500 ,1,(select DepartmentId from Employees where Id = 9),3)

update Employees set Position = (select Position from Employees where Id = 5) where id =8
select * from Employees

GO
create view EmployeeBasicView as select Id , FullName ,NationalId , BirthDate , Country from Employees
GO
select * from EmployeeBasicView

insert into EmployeeBasicView(FullName,NationalId,BirthDate,Country)
values('Ali Mamdoh','10102020303044' , '1997-2-14 00:00:00','Egypt')

update EmployeeBasicView set FullName = 'Ayman Salah' where id = 1002
delete from EmployeeBasicView where id = 1002
select * from EmployeeBasicView
GO
create view KuwaitEmployeeView as select Id , FullName ,NationalId , BirthDate , Country from Employees where Country = 'Kuwait'
GO
select * from KuwaitEmployeeView
GO
create view EmployeeSalaryPaymentView as select FullName ,NationalId ,Salary from Employees
group by FullName ,NationalId ,Salary
GO
select * from EmployeeBasicView
insert into EmployeeSalaryPaymentView values('Mahmoud Omar','90908080707066',18500)
select * from EmployeeSalaryPaymentView


select ascii('H')
select char(72)
select unicode('?')
select nchar(1571)
select lower('SQL Server')
select upper('SQL Server')
select ltrim('     SQL Server     ')
select rtrim('     SQL Serve r    ')
select trim('     SQL Server     ')
select len('SQL Server');
select CHARINDEX('e', 'SQL Server');
select REPLACE('SQL Server', 'Server', 'Database');
select left('SQL Server', 5);
select right('SQL Server', 5);
select SUBSTRING('SQL Server', 5, 3);

select SQRT(81);

select FLOOR(7.5);
select FLOOR(-7.5);

select CEILING(7.5);
select CEILING(-7.5);

select ROUND(3.567, 0);
select ROUND(3.567, 1);
select ROUND(3.567, 2);
select ROUND(3.567, 3);
select ROUND(3.567, 4);



select GETDATE();
select GETUTCDATE();
select ISDATE('27/12/1980');
select ISDATE('1980/12/27');

select DATENAME(YEAR, '1980/12/27');
select DATENAME(MONTH, '1980/12/27');
select DATENAME(DAY, '1980/12/27');
select DATENAME(DAYOFYEAR, '1980/12/27');
select DATENAME(WEEKDAY, '1980/12/27');

select DATEPART(YEAR, '1980/12/27');
select DATEPART(MONTH, '1980/12/27');
select DATEPART(DAY, '1980/12/27');
select DATEPART(DAYOFYEAR, '1980/12/27');
select DATEPART(WEEKDAY, '1980/12/27');

select YEAR('1980/12/27');
select MONTH('1980/12/27');
select DAY('1980/12/27');

select DATEDIFF(YEAR, '2018/04/15', GETDATE());
select DATEDIFF(MONTH, '1980/12/27', GETDATE());
select DATEDIFF(DAY, '1980/12/27', GETDATE());
select DATEDIFF(DAYOFYEAR, '1980/12/27', GETDATE());
select DATEDIFF(WEEKDAY, '1980/12/27', GETDATE());

select DATEADD(YEAR, -5 ,'2018/04/15');
select DATEADD(MONTH, -5 ,'2018/04/15');
select DATEADD(DAY, -5 ,'2018/04/15');
select DATEADD(WEEKDAY, -5 ,'2018/04/15');
create function CalculatePrice(@cost decimal (18,2), @profitRatio decimal(18,2))
returns decimal(18,2)
begin
return @cost + @cost * @profitRatio
end
select 'ABC', 'DEF', dbo.CalculatePrice (10000, 0.35) as 'Net Price', 'GHI';

select dbo.CalculatePrice (10000, 0.35) as 'Net Price';

create function GetDeptEmployees(@deptId int) returns table
as
return select * from Employees where DepartmentId = @deptId;

select * from dbo.GetDeptEmployees(4)
drop function dbo.GetDeptEmployees;


sp_help Departments;

create procedure sp_Insert_Department @name nvarchar(30), @description nvarchar(max)
as
begin
    insert into Departments(Name, Description) values(@name, @description)
end

select * from Departments;

create procedure sp_Select_Department @id int
as
begin
    select * from Departments where Id = @id;
end

sp_Select_Department 3

create procedure sp_Update_Department @id int, @name nvarchar(50), @description nvarchar(max)
as
begin
    update Departments set Name = @name, Description = @description where Id = @id;
end

sp_Update Department 10, 'AMT', 'AAMMTT'

select * from Departments;

create procedure sp_Delete_Department @id int
as
begin
    delete from Departments where Id = @id;
end
sp_Delete Department 9;

begin try
    begin transaction;
    insert into Departments values('AAA', 'BBB');
    delete from Departments where Id = 7;
    update Departments set Name = null where Id = 6;
    commit transaction;
end try
begin catch
    rollback transaction;
    select ERROR_MESSAGE();
end catch

Create table Logs
(
     Id int primary Key Identity(1,1),
     Description nvarchar(max),
     DateAndTime DateTime2
);

create trigger tr_Department_Insert on Departments for insert 
as
begin
	declare @deptId int , @deptName nvarchar(50);
	select @deptId = Id, @deptName = NAme from inserted;

	insert into Logs(Description, DateAndTime)
	values('A new department With Id: ' + cast (@deptId as nvarchar(30)) + ' and Name: ' + @deptName + ' and Description: ' , GETDATE());
end

select * from Logs;
select * from Departments;
insert into Departments  (Name, Description) values ('ABC', 'DEF GHI');


alter table Departments add Is_Deleted bit default 0;
select * from Departments where Is_Deleted <> 1;
update Departments set Is_Deleted = 0; 

create trigger tr_Hide_Deleted_Department on Departments instead of delete 
as
begin
    declare @DeptId int;
    select @DeptId = Id from deleted;
    update Departments set Is_Deleted = 1 where Id = @DeptId;
end

select * from Departments;
delete from Departments where Id = 5;






-- Indexes
select * from Employees;
select * from Employees where FullName = 'Hossam Ali';
-- Number of Columns:
-- 1. Simple Index (one column)
create unique index ix_Employees_FullName on Employees(FullName asc)

-- 2. Composite Index (More than one column)
create index ix_Employees_Position_Country on Employees(Position asc, Country asc)
sp_helpindex Employees

-- Sorting Original Table Data:
-- 1. Clustered often (often primary key - a table cannot contain more than one clustered index):
-- create clustered index ...............
-- 2. Nonclustered index (default type):
-- create nonclustered index .............. or create index .........

-- Data Uniqueness:
-- 1. Unique Index
-- create unique index ......
-- 2. Nonunique Index
-- create index





































































































































































































































































































































































