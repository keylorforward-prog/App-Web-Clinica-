create database CitasMedicas
go
use CitasMedicas
go
create table [Procedimientos](
ID int not null primary key,
Descripcion varchar(100) not null,
PrecioActual decimal(12,2) not null,
PagoDolares char not null,
PorImp decimal(12,2) not null,
FechaRegistro datetime not null default getdate(),
Estado char not null default 'A')
go
insert into [Procedimientos](ID,Descripcion,PrecioActual,PagoDolares,PorImp)
values(44,'Blanqueamiento',45,'S',13),
(48,'Calsas',28500,'C',13),
(53,'Extracción',40,'S',13),
(71,'Tratamiento nervios',400,'S',13)
go
create table [Usuarios](
Email varchar(150) not null primary key,
NombreCompleto varchar(200) not null,
Telefono varchar(25) not null,
Password varchar(100) not null,
FechaRegistro datetime not null default getdate(),
Estado char not null default 'A')
go
insert into [Usuarios](Email,NombreCompleto,Telefono,Password)
values('jcruz@gmail.com','Jorge Cruz','6069-7852','ucr2024')
go
create table [Citas](
ID  int not null identity primary key,
Email varchar(150) not null,
FechaHora datetime not null,
IDProcedimiento int not null,
FechaRegistro datetime not null default getdate(),
MontoTotal decimal(12,2) not null,
Estado char not null default 'A')
go
alter table [Citas] add
constraint [Fk_Citas_Procedimiento] foreign key(IDProcedimiento)
References[Procedimientos](ID)
go
alter table [Citas] add
constraint [Fk_Citas_Usuarios] foreign key(Email)
References[Usuarios](Email)
go
