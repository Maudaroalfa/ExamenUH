-- ExamenDB: base de datos del proyecto ExamenUH
-- Se ejecuta completo de principio a fin (F5 en SSMS).
-- Si la base ya existe, la borra y la vuelve a crear.

-- Necesario para el indice filtrado de Respuesta
set quoted_identifier on
set ansi_nulls on
go

use master
go

if db_id('ExamenDB') is not null
begin
    alter database ExamenDB set single_user with rollback immediate
    drop database ExamenDB
end
go

create database ExamenDB
go

use ExamenDB
go

-- =========================================
-- TABLAS
-- =========================================

create table Roles
(
    IdRol int identity(1,1) primary key,
    Nombre varchar(30) not null,
    constraint UQ_Roles_Nombre unique (Nombre)
)
go

-- Tipo de pregunta (seleccion unica, falso o verdadero, etc.)
create table Tipo
(
    IdTipo int identity(1,1) primary key,
    Nombre varchar(50) not null,
    constraint UQ_Tipo_Nombre unique (Nombre)
)
go

create table Persona
(
    IdPersona int identity(1,1) primary key,
    Identificacion varchar(20) not null,
    Nombre varchar(50) not null,
    Apellidos varchar(80) not null,
    constraint UQ_Persona_Identificacion unique (Identificacion)
)
go

create table Usuario
(
    IdUsuario int identity(1,1) primary key,
    IdPersona int not null foreign key references Persona(IdPersona),
    IdRol int not null foreign key references Roles(IdRol),
    Correo varchar(100) not null,
    ClaveHash char(64) not null, -- SHA-256 de la clave, nunca la clave
    constraint UQ_Usuario_Correo unique (Correo),
    constraint UQ_Usuario_Persona unique (IdPersona)
)
go

create table Pregunta
(
    IdPregunta int identity(1,1) primary key,
    IdTipo int not null foreign key references Tipo(IdTipo),
    Enunciado varchar(300) not null
)
go

-- Si se borra una pregunta se borran sus opciones (on delete cascade)
create table Respuesta
(
    IdRespuesta int identity(1,1) primary key,
    IdPregunta int not null foreign key references Pregunta(IdPregunta) on delete cascade,
    Descripcion varchar(200) not null,
    EsCorrecta bit not null default 0
)
go

-- Solo puede haber una respuesta correcta por pregunta
create unique index UX_Respuesta_UnaCorrecta on Respuesta(IdPregunta) where EsCorrecta = 1
go

-- Un intento es una vez que un usuario hace el examen
create table Intento
(
    IdIntento int identity(1,1) primary key,
    IdUsuario int not null foreign key references Usuario(IdUsuario),
    FechaInicio datetime not null default getdate(),
    FechaFin datetime null,
    TotalPreguntas int null,
    Aciertos int null,
    Nota decimal(5,2) null,
    Finalizado bit not null default 0
)
go

-- Lo que respondio el usuario en cada pregunta de un intento.
-- La llave primaria (IdIntento, IdPregunta) impide guardar dos respuestas para la misma pregunta.
create table IntentoRespuesta
(
    IdIntento int not null foreign key references Intento(IdIntento),
    IdPregunta int not null foreign key references Pregunta(IdPregunta),
    IdRespuesta int not null foreign key references Respuesta(IdRespuesta),
    FechaRespuesta datetime not null default getdate(),
    primary key (IdIntento, IdPregunta)
)
go

-- =========================================
-- PROCEDIMIENTOS: ROLES
-- =========================================

create procedure sp_Rol_Listar
as
begin
    select IdRol as 'Codigo', Nombre from Roles order by IdRol
end
go

create procedure sp_Rol_Agregar
    @Nombre varchar(30)
as
begin
    insert into Roles (Nombre) values (@Nombre)
end
go

create procedure sp_Rol_Actualizar
    @IdRol int,
    @Nombre varchar(30)
as
begin
    update Roles set Nombre = @Nombre where IdRol = @IdRol
end
go

create procedure sp_Rol_Eliminar
    @IdRol int
as
begin
    delete from Roles where IdRol = @IdRol
end
go

-- =========================================
-- PROCEDIMIENTOS: TIPO
-- =========================================

create procedure sp_Tipo_Listar
as
begin
    select IdTipo as 'Codigo', Nombre from Tipo order by IdTipo
end
go

create procedure sp_Tipo_Agregar
    @Nombre varchar(50)
as
begin
    insert into Tipo (Nombre) values (@Nombre)
end
go

create procedure sp_Tipo_Actualizar
    @IdTipo int,
    @Nombre varchar(50)
as
begin
    update Tipo set Nombre = @Nombre where IdTipo = @IdTipo
end
go

create procedure sp_Tipo_Eliminar
    @IdTipo int
as
begin
    delete from Tipo where IdTipo = @IdTipo
end
go

-- =========================================
-- PROCEDIMIENTOS: PERSONA
-- =========================================

create procedure sp_Persona_Listar
as
begin
    select IdPersona as 'Codigo', Identificacion as 'Identificación', Nombre, Apellidos
    from Persona order by IdPersona
end
go

create procedure sp_Persona_Agregar
    @Identificacion varchar(20),
    @Nombre varchar(50),
    @Apellidos varchar(80)
as
begin
    insert into Persona (Identificacion, Nombre, Apellidos)
    values (@Identificacion, @Nombre, @Apellidos)
end
go

create procedure sp_Persona_Actualizar
    @IdPersona int,
    @Identificacion varchar(20),
    @Nombre varchar(50),
    @Apellidos varchar(80)
as
begin
    update Persona
    set Identificacion = @Identificacion, Nombre = @Nombre, Apellidos = @Apellidos
    where IdPersona = @IdPersona
end
go

create procedure sp_Persona_Eliminar
    @IdPersona int
as
begin
    delete from Persona where IdPersona = @IdPersona
end
go

-- =========================================
-- PROCEDIMIENTOS: USUARIO
-- =========================================

create procedure sp_Usuario_Listar
as
begin
    select u.IdUsuario as 'Codigo', u.Correo,
           p.IdPersona as 'Cod. persona', p.Nombre + ' ' + p.Apellidos as 'Persona',
           r.IdRol as 'Cod. rol', r.Nombre as 'Rol'
    from Usuario u
    inner join Persona p on p.IdPersona = u.IdPersona
    inner join Roles r on r.IdRol = u.IdRol
    order by u.IdUsuario
end
go

create procedure sp_Usuario_Agregar
    @IdPersona int,
    @IdRol int,
    @Correo varchar(100),
    @ClaveHash char(64)
as
begin
    insert into Usuario (IdPersona, IdRol, Correo, ClaveHash)
    values (@IdPersona, @IdRol, @Correo, @ClaveHash)
end
go

-- Si @ClaveHash viene null se deja la clave que ya tenia
create procedure sp_Usuario_Actualizar
    @IdUsuario int,
    @IdPersona int,
    @IdRol int,
    @Correo varchar(100),
    @ClaveHash char(64)
as
begin
    update Usuario
    set IdPersona = @IdPersona, IdRol = @IdRol, Correo = @Correo,
        ClaveHash = isnull(@ClaveHash, ClaveHash)
    where IdUsuario = @IdUsuario
end
go

create procedure sp_Usuario_Eliminar
    @IdUsuario int
as
begin
    delete from Usuario where IdUsuario = @IdUsuario
end
go

-- Login: compara el hash, nunca la clave
create procedure sp_Usuario_Validar
    @Correo varchar(100),
    @ClaveHash char(64)
as
begin
    select u.IdUsuario, p.Nombre + ' ' + p.Apellidos as NombreCompleto, r.Nombre as Rol
    from Usuario u
    inner join Persona p on p.IdPersona = u.IdPersona
    inner join Roles r on r.IdRol = u.IdRol
    where u.Correo = @Correo and u.ClaveHash = @ClaveHash
end
go

-- =========================================
-- PROCEDIMIENTOS: PREGUNTA
-- =========================================

create procedure sp_Pregunta_Listar
as
begin
    select pr.IdPregunta as 'Codigo', t.IdTipo as 'Cod. tipo', t.Nombre as 'Tipo', pr.Enunciado,
           (select count(*) from Respuesta r where r.IdPregunta = pr.IdPregunta) as 'Opciones'
    from Pregunta pr
    inner join Tipo t on t.IdTipo = pr.IdTipo
    order by pr.IdPregunta
end
go

-- Devuelve el codigo de la pregunta nueva
create procedure sp_Pregunta_Agregar
    @IdTipo int,
    @Enunciado varchar(300)
as
begin
    insert into Pregunta (IdTipo, Enunciado) values (@IdTipo, @Enunciado)
    select cast(scope_identity() as int)
end
go

create procedure sp_Pregunta_Actualizar
    @IdPregunta int,
    @IdTipo int,
    @Enunciado varchar(300)
as
begin
    update Pregunta set IdTipo = @IdTipo, Enunciado = @Enunciado where IdPregunta = @IdPregunta
end
go

create procedure sp_Pregunta_Eliminar
    @IdPregunta int
as
begin
    delete from Pregunta where IdPregunta = @IdPregunta
end
go

-- =========================================
-- PROCEDIMIENTOS: RESPUESTA (opciones de una pregunta)
-- =========================================

create procedure sp_Respuesta_Listar
    @IdPregunta int
as
begin
    select IdRespuesta as 'Codigo', Descripcion as 'Descripción',
           case when EsCorrecta = 1 then 'Sí' else 'No' end as 'Correcta'
    from Respuesta
    where IdPregunta = @IdPregunta
    order by IdRespuesta
end
go

-- Cuantas respuestas correctas tiene una pregunta sin contar @IdRespuesta
create procedure sp_Respuesta_ContarCorrectas
    @IdPregunta int,
    @IdRespuesta int
as
begin
    select count(*) from Respuesta
    where IdPregunta = @IdPregunta and EsCorrecta = 1 and IdRespuesta <> @IdRespuesta
end
go

create procedure sp_Respuesta_Agregar
    @IdPregunta int,
    @Descripcion varchar(200),
    @EsCorrecta bit
as
begin
    insert into Respuesta (IdPregunta, Descripcion, EsCorrecta)
    values (@IdPregunta, @Descripcion, @EsCorrecta)
end
go

create procedure sp_Respuesta_Actualizar
    @IdRespuesta int,
    @IdPregunta int,
    @Descripcion varchar(200),
    @EsCorrecta bit
as
begin
    update Respuesta set Descripcion = @Descripcion, EsCorrecta = @EsCorrecta
    where IdRespuesta = @IdRespuesta and IdPregunta = @IdPregunta
end
go

create procedure sp_Respuesta_Eliminar
    @IdRespuesta int,
    @IdPregunta int
as
begin
    delete from Respuesta where IdRespuesta = @IdRespuesta and IdPregunta = @IdPregunta
end
go

-- =========================================
-- PROCEDIMIENTOS: EXAMEN
-- =========================================

-- Si el usuario tiene un intento sin terminar lo continua; si no, crea uno nuevo
create procedure sp_Intento_Iniciar
    @IdUsuario int
as
begin
    declare @IdIntento int

    select top 1 @IdIntento = IdIntento from Intento
    where IdUsuario = @IdUsuario and Finalizado = 0
    order by IdIntento desc

    if @IdIntento is null
    begin
        insert into Intento (IdUsuario) values (@IdUsuario)
        set @IdIntento = scope_identity()
    end

    select @IdIntento
end
go

-- Preguntas del examen (solo las que tienen opciones)
create procedure sp_Examen_Preguntas
as
begin
    select IdPregunta, Enunciado from Pregunta pr
    where exists (select 1 from Respuesta r where r.IdPregunta = pr.IdPregunta)
    order by IdPregunta
end
go

-- Opciones de una pregunta, sin decir cual es la correcta
create procedure sp_Examen_Opciones
    @IdPregunta int
as
begin
    select IdRespuesta, Descripcion from Respuesta
    where IdPregunta = @IdPregunta
    order by IdRespuesta
end
go

-- Guarda o cambia la respuesta de una pregunta.
-- Solo guarda si el intento es del usuario, no esta finalizado
-- y la respuesta pertenece a esa pregunta.
create procedure sp_Intento_GuardarRespuesta
    @IdIntento int,
    @IdUsuario int,
    @IdPregunta int,
    @IdRespuesta int
as
begin
    if exists (select 1 from Intento where IdIntento = @IdIntento and IdUsuario = @IdUsuario and Finalizado = 0)
       and exists (select 1 from Respuesta where IdRespuesta = @IdRespuesta and IdPregunta = @IdPregunta)
    begin
        if exists (select 1 from IntentoRespuesta where IdIntento = @IdIntento and IdPregunta = @IdPregunta)
            update IntentoRespuesta set IdRespuesta = @IdRespuesta, FechaRespuesta = getdate()
            where IdIntento = @IdIntento and IdPregunta = @IdPregunta
        else
            insert into IntentoRespuesta (IdIntento, IdPregunta, IdRespuesta)
            values (@IdIntento, @IdPregunta, @IdRespuesta)
    end
end
go

-- Respuesta que ya habia elegido en esa pregunta (0 si no ha respondido)
create procedure sp_Intento_RespuestaGuardada
    @IdIntento int,
    @IdPregunta int
as
begin
    select isnull((select IdRespuesta from IntentoRespuesta
                   where IdIntento = @IdIntento and IdPregunta = @IdPregunta), 0)
end
go

-- Detalle de un intento: cada pregunta, lo que respondio y si acerto
create procedure sp_Intento_Detalle
    @IdIntento int
as
begin
    select pr.IdPregunta, pr.Enunciado,
           isnull(elegida.Descripcion, 'Sin responder') as RespuestaElegida,
           isnull(elegida.EsCorrecta, 0) as Acerto,
           correcta.Descripcion as RespuestaCorrecta
    from Pregunta pr
    left join IntentoRespuesta ir on ir.IdPregunta = pr.IdPregunta and ir.IdIntento = @IdIntento
    left join Respuesta elegida on elegida.IdRespuesta = ir.IdRespuesta
    left join Respuesta correcta on correcta.IdPregunta = pr.IdPregunta and correcta.EsCorrecta = 1
    where exists (select 1 from Respuesta r where r.IdPregunta = pr.IdPregunta)
    order by pr.IdPregunta
end
go

-- Preguntas que fallo o no respondio en un intento (para la pagina de resultado)
create procedure sp_Intento_Falladas
    @IdIntento int
as
begin
    select pr.Enunciado as 'Pregunta',
           isnull(elegida.Descripcion, 'Sin responder') as 'Su respuesta',
           correcta.Descripcion as 'Respuesta correcta'
    from Pregunta pr
    left join IntentoRespuesta ir on ir.IdPregunta = pr.IdPregunta and ir.IdIntento = @IdIntento
    left join Respuesta elegida on elegida.IdRespuesta = ir.IdRespuesta
    left join Respuesta correcta on correcta.IdPregunta = pr.IdPregunta and correcta.EsCorrecta = 1
    where exists (select 1 from Respuesta r where r.IdPregunta = pr.IdPregunta)
      and isnull(elegida.EsCorrecta, 0) = 0
    order by pr.IdPregunta
end
go

-- Guarda la nota. Solo funciona una vez: si ya estaba finalizado no cambia nada.
create procedure sp_Intento_Finalizar
    @IdIntento int,
    @IdUsuario int,
    @TotalPreguntas int,
    @Aciertos int,
    @Nota decimal(5,2)
as
begin
    update Intento
    set FechaFin = getdate(), TotalPreguntas = @TotalPreguntas, Aciertos = @Aciertos,
        Nota = @Nota, Finalizado = 1
    where IdIntento = @IdIntento and IdUsuario = @IdUsuario and Finalizado = 0
end
go

create procedure sp_Intento_Obtener
    @IdIntento int
as
begin
    select i.IdIntento, i.IdUsuario, p.Nombre + ' ' + p.Apellidos as NombreCompleto,
           isnull(i.TotalPreguntas, 0) as TotalPreguntas,
           isnull(i.Aciertos, 0) as Aciertos, isnull(i.Nota, 0) as Nota, i.Finalizado
    from Intento i
    inner join Usuario u on u.IdUsuario = i.IdUsuario
    inner join Persona p on p.IdPersona = u.IdPersona
    where i.IdIntento = @IdIntento
end
go

-- Historial: si @IdUsuario es 0 devuelve todos (administrador)
create procedure sp_Intento_Historial
    @IdUsuario int,
    @NotaMinima decimal(5,2)
as
begin
    select i.IdIntento as 'Intento', p.Nombre + ' ' + p.Apellidos as 'Estudiante',
           convert(varchar(16), i.FechaInicio, 120) as 'Inicio',
           convert(varchar(16), i.FechaFin, 120) as 'Fin',
           i.Aciertos, i.Nota,
           case when i.Finalizado = 0 then 'En curso'
                when i.Nota >= @NotaMinima then 'Aprobado'
                else 'Reprobado' end as 'Estado'
    from Intento i
    inner join Usuario u on u.IdUsuario = i.IdUsuario
    inner join Persona p on p.IdPersona = u.IdPersona
    where @IdUsuario = 0 or i.IdUsuario = @IdUsuario
    order by i.IdIntento desc
end
go

-- =========================================
-- DATOS INICIALES
-- =========================================

insert into Roles (Nombre) values ('Administrador'), ('Estudiante')

insert into Tipo (Nombre) values ('Selección única'), ('Falso o verdadero')

insert into Persona (Identificacion, Nombre, Apellidos) values
('100000001', 'Admin', 'General'),
('100000002', 'Ana', 'Mora Solís'),
('100000003', 'Luis', 'Vargas Rojas')

-- Claves de prueba: se guardan como SHA-256 (igual que lo hace el C#)
insert into Usuario (IdPersona, IdRol, Correo, ClaveHash) values
(1, 1, 'admin@uh.ac.cr', convert(char(64), hashbytes('SHA2_256', 'Admin123'), 2)),
(2, 2, 'ana@uh.ac.cr', convert(char(64), hashbytes('SHA2_256', 'Estudiante123'), 2)),
(3, 2, 'luis@uh.ac.cr', convert(char(64), hashbytes('SHA2_256', 'Estudiante123'), 2))

-- 20 preguntas (tipo 1 = seleccion unica, tipo 2 = falso o verdadero)
insert into Pregunta (IdTipo, Enunciado) values
(1, '¿Qué palabra se usa en C# para declarar una variable de tipo entero?'),
(1, '¿Qué instrucción de SQL se usa para consultar datos de una tabla?'),
(1, '¿Qué instrucción de SQL agrega un registro nuevo a una tabla?'),
(1, '¿Qué propiedad del SqlCommand indica que se va a ejecutar un procedimiento almacenado?'),
(1, '¿Qué método del SqlCommand se usa para un insert, update o delete?'),
(1, '¿Qué restricción de SQL impide que se repita el valor de una columna?'),
(1, '¿Qué capa es la que se comunica con la base de datos?'),
(1, '¿Qué evento de una página ASP.NET se ejecuta cada vez que se carga?'),
(1, '¿Qué propiedad indica si la página se cargó por un clic (postback)?'),
(1, '¿Qué control de ASP.NET se usa para mostrar datos en forma de tabla?'),
(1, '¿Qué palabra de C# se usa para manejar un error dentro de un try?'),
(1, '¿Qué objeto de ASP.NET guarda datos de un usuario entre una página y otra?'),
(1, '¿Qué tipo de dato de C# guarda verdadero o falso?'),
(1, '¿Qué parte de una tabla relaciona un registro con otra tabla?'),
(1, '¿Qué palabra de SQL ordena los resultados de una consulta?'),
(1, '¿Qué palabra de C# crea un objeto nuevo de una clase?'),
(2, 'Un procedimiento almacenado puede recibir parámetros.'),
(2, 'En C#, una variable static guarda un valor distinto para cada usuario del sitio.'),
(2, 'La clave de un usuario se debe guardar en texto plano para poder compararla.'),
(2, 'Una llave primaria puede tener valores repetidos.')

insert into Respuesta (IdPregunta, Descripcion, EsCorrecta) values
(1, 'int', 1), (1, 'string', 0), (1, 'bool', 0), (1, 'char', 0),
(2, 'insert', 0), (2, 'select', 1), (2, 'update', 0), (2, 'delete', 0),
(3, 'insert', 1), (3, 'select', 0), (3, 'create', 0), (3, 'alter', 0),
(4, 'CommandText', 0), (4, 'CommandType', 1), (4, 'Connection', 0), (4, 'Parameters', 0),
(5, 'ExecuteReader', 0), (5, 'ExecuteNonQuery', 1), (5, 'Fill', 0),
(6, 'unique', 1), (6, 'null', 0), (6, 'default', 0), (6, 'identity', 0),
(7, 'Capa de presentación', 0), (7, 'Capa lógica', 0), (7, 'Capa de datos', 1),
(8, 'Page_Load', 1), (8, 'Click', 0), (8, 'Unload', 0), (8, 'Init del botón', 0),
(9, 'IsValid', 0), (9, 'IsPostBack', 1), (9, 'Visible', 0), (9, 'Enabled', 0),
(10, 'Label', 0), (10, 'TextBox', 0), (10, 'GridView', 1), (10, 'Button', 0),
(11, 'catch', 1), (11, 'else', 0), (11, 'return', 0), (11, 'break', 0),
(12, 'Session', 1), (12, 'Label', 0), (12, 'Response', 0), (12, 'DataTable', 0),
(13, 'bool', 1), (13, 'int', 0), (13, 'double', 0), (13, 'string', 0),
(14, 'Llave primaria', 0), (14, 'Llave foránea', 1), (14, 'Índice', 0), (14, 'Procedimiento almacenado', 0),
(15, 'group by', 0), (15, 'where', 0), (15, 'order by', 1), (15, 'having', 0),
(16, 'new', 1), (16, 'class', 0), (16, 'void', 0), (16, 'static', 0),
(17, 'Verdadero', 1), (17, 'Falso', 0),
(18, 'Verdadero', 0), (18, 'Falso', 1),
(19, 'Verdadero', 0), (19, 'Falso', 1),
(20, 'Verdadero', 0), (20, 'Falso', 1)
go
