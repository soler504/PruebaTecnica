-- Create database BodegaMantenimiento

use BodegaMantenimiento;

Create table departamentos
(
id int identity(1,1) not null,
nombre varchar(200) not null,
constraint pk_departamentos_id primary key(id)
);

Create table cuadrillas
(
id int identity(1,1) not null,
nombre varchar(200) not null,
departamentoId int not null,
constraint pk_cuadrillas_id primary key(id),
constraint fk_cuadrillas_departamentoId foreign key(departamentoId) references departamentos(id)
);

Create table tecnicos
(
id int identity(1,1) not null,
nombre varchar(200) not null,
apellido varchar(200) not null,
cuadrillaId int not null,
constraint pk_tecnicos_id primary key(id),
constraint fk_tecnicos_cuadrillaId foreign key(cuadrillaId) references cuadrillas(id)
);


insert into departamentos
(nombre)
values('departamento 1'), ('departamento 2')

insert into cuadrillas
values('cuadrilla 1', 1),
('cuadrilla 2', 1),
('cuadrilla 3', 1),
('cuadrilla 1', 2),
('cuadrilla 2', 2)

insert into tecnicos
values ('Isabella', 'Pascualli', 1),
('Pedro', 'Infante', 1),
('Zendaya', 'Coleman', 3),
('Tom', 'Holland', 2),
('Jacob', 'Elordi', 2)

-----_______________________________________________________________________________________________-----
Create table categoriasHerramientas
(
id int identity(1,1) not null,
nombre varchar(200) not null,
constraint pk_categoriasHerramientas_id primary key(id),
);

Create table herramientas
(
id int identity(1,1) not null,
nombre varchar(200) not null,
categoriaId int not null,
constraint pk_herramientas_id primary key(id),
constraint fk_herramientas_categoriaId foreign key(categoriaId) references categoriasHerramientas(id)
)

insert into categoriasHerramientas
values ('Electricas')


insert into herramientas
values ('Taladro', 1),
('Sierra', 1),
('Lijadora', 1),
('Pulidora', 1)

-----_______________________________________________________________________________________________-----
Create table estados
(
id int identity(1,1) not null,
nombre varchar(200) not null,
constraint pk_estados_id primary key(id),
);

insert into estados
VALUES ('Prestado'),
('Devuelto'),
('Devuelto con mora')

Create table prestamos
(
id int identity(1,1) not null,
tecnicoId int not null,
herramientaId int not null,
cantidad int not null,
valorReposicion DECIMAL (10,2) NOT NULL,
fechaSalida DATETIME NOT NULL,
fechaDevolucion DATETIME NULL,
diasPrestamos INT NOT NULL,
estadoId int not null,
estaAnulado BIT NOT NULL,
fechaCreacion DATETIME NOT NULL,
fechaModificacion DATETIME NULL,
constraint pk_prestamos_id primary key(id),
constraint fk_prestamos_estadoId foreign key(estadoId) references estados(id),
constraint fk_prestamos_tecnicoId foreign key(tecnicoId) references tecnicos(id),
constraint fk_prestamos_herramientaId foreign key(herramientaId) references herramientas(id)
)