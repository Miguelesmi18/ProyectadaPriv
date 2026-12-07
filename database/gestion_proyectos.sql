-- =====================================================================
-- PROYECTADA · Base de datos gespro_dam01
-- Versión 4.0 (28/10/2026) · Microsoft SQL Server 2019+ (T-SQL, SSMS)
-- 18/11/2026: la base pasa al servidor SQL Server del centro,
--   donde el equipo solo tiene la base gespro_dam01. El script ya no toca
--   master ni borra la base: borra y vuelve a crear solo nuestras 9 tablas
--   y 2 vistas. El resto de bases del servidor son de otros equipos.
-- Mismo modelo que la v3.1 de MySQL: 9 tablas y 2 vistas.
--   · Cualquier ADMIN gestiona cualquier proyecto.
--   · Los técnicos solo ven los proyectos de los que son miembros y pueden
--     estar en varios; una tarea puede tener uno o varios técnicos.
--   · Solo imputa horas quien tiene la tarea asignada (FK compuesta).
--   · v_resumen_proyecto calcula el presupuesto (horas estimadas × coste_hora)
--     y el coste real (horas imputadas × coste_hora).
--   · Como máximo una subtarea por tarea.
-- Ejecutar entero en SQL Server Management Studio (botón "Ejecutar" o F5).
-- =====================================================================

-- En el servidor del centro la base ya existe y no se puede crear ni borrar.
-- En un SQL Server local se crea si no está.
IF DB_ID(N'gespro_dam01') IS NULL
    CREATE DATABASE gespro_dam01;
GO

USE gespro_dam01;
GO

-- SSMS ya las pone en ON; sqlcmd no, y el índice filtrado de usuario las necesita.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Se borran nuestros objetos si ya estaban: primero las vistas y después
-- las tablas, de las que dependen de otras a las principales.
DROP VIEW  IF EXISTS v_resumen_proyecto;
DROP VIEW  IF EXISTS v_tareas_bloqueadas;
DROP TABLE IF EXISTS registro_horas;
DROP TABLE IF EXISTS tarea_asignacion;
DROP TABLE IF EXISTS tarea_dependencia;
DROP TABLE IF EXISTS miembros_proyecto;
DROP TABLE IF EXISTS subtarea;
DROP TABLE IF EXISTS tarea;
DROP TABLE IF EXISTS proyecto;
DROP TABLE IF EXISTS usuario;
DROP TABLE IF EXISTS rol;
GO

-- ---------------------------------------------------------------------
-- 1. TABLAS PRINCIPALES
-- ---------------------------------------------------------------------

-- ADMIN: escritorio (gestiona TODOS los proyectos) y móvil en solo lectura.
-- TECNICO: móvil (proyectos de los que es miembro, sus tareas y sus horas).
CREATE TABLE rol (
  id_rol       INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_rol PRIMARY KEY,
  codigo       NVARCHAR(20)  NOT NULL CONSTRAINT uq_rol_codigo UNIQUE,
  nombre       NVARCHAR(50)  NOT NULL,
  descripcion  NVARCHAR(255) NULL
);
GO

-- Login por nombre_usuario + contrasena (D01 y M02). Email opcional.
CREATE TABLE usuario (
  id_usuario      INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_usuario PRIMARY KEY,
  nombre          NVARCHAR(50)  NOT NULL,
  apellidos       NVARCHAR(100) NOT NULL,
  nombre_usuario  NVARCHAR(50)  NOT NULL CONSTRAINT uq_usuario_nombre_usuario UNIQUE,
  email           NVARCHAR(100) NULL,                  -- único si se informa (índice filtrado abajo)
  contrasena      NVARCHAR(255) NOT NULL,              -- hash BCrypt, nunca texto plano
  id_rol          INT NOT NULL,
  coste_hora      DECIMAL(8,2)  NOT NULL CONSTRAINT df_usuario_coste DEFAULT 0,
  activo          BIT           NOT NULL CONSTRAINT df_usuario_activo DEFAULT 1,  -- baja = 0, nunca DELETE
  fecha_alta      DATETIME2(0)  NOT NULL CONSTRAINT df_usuario_alta DEFAULT SYSDATETIME(),
  CONSTRAINT fk_usuario_rol FOREIGN KEY (id_rol) REFERENCES rol(id_rol),
  CONSTRAINT ck_usuario_coste CHECK (coste_hora >= 0)
);
GO

-- En SQL Server un UNIQUE normal solo admite un NULL: el índice filtrado
-- permite muchos usuarios sin email y ningún email repetido.
CREATE UNIQUE INDEX ux_usuario_email ON usuario(email) WHERE email IS NOT NULL;
GO

CREATE TABLE proyecto (
  id_proyecto  INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_proyecto PRIMARY KEY,
  nombre       NVARCHAR(100) NOT NULL,
  descripcion  NVARCHAR(MAX) NULL,
  fecha_inicio DATE NOT NULL,
  fecha_fin    DATE NULL,
  estado       NVARCHAR(20) NOT NULL CONSTRAINT df_proyecto_estado DEFAULT N'PLANIFICADO',
  CONSTRAINT ck_proyecto_estado CHECK (estado IN (N'PLANIFICADO', N'EN_CURSO', N'FINALIZADO', N'CANCELADO')),
  CONSTRAINT ck_proy_fechas CHECK (fecha_fin IS NULL OR fecha_fin >= fecha_inicio)
);
GO

-- BLOQUEADA no es un estado guardado: se calcula con la vista v_tareas_bloqueadas
CREATE TABLE tarea (
  id_tarea          INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_tarea PRIMARY KEY,
  id_proyecto       INT NOT NULL,
  titulo            NVARCHAR(120) NOT NULL,
  descripcion       NVARCHAR(MAX) NULL,
  estado            NVARCHAR(20) NOT NULL CONSTRAINT df_tarea_estado DEFAULT N'POR_HACER',
  prioridad         NVARCHAR(10) NOT NULL CONSTRAINT df_tarea_prioridad DEFAULT N'MEDIA',
  fecha_inicio_prev DATE NULL,
  fecha_fin_prev    DATE NULL,
  fecha_fin_real    DATE NULL,
  CONSTRAINT fk_tarea_proyecto FOREIGN KEY (id_proyecto)
    REFERENCES proyecto(id_proyecto) ON DELETE CASCADE,
  CONSTRAINT ck_tarea_estado CHECK (estado IN (N'POR_HACER', N'EN_PROGRESO', N'EN_REVISION', N'HECHO')),
  CONSTRAINT ck_tarea_prioridad CHECK (prioridad IN (N'BAJA', N'MEDIA', N'ALTA')),
  CONSTRAINT ck_tarea_fechas CHECK (fecha_fin_prev IS NULL OR fecha_inicio_prev IS NULL
    OR fecha_fin_prev >= fecha_inicio_prev)
);
GO

-- Entidad débil 1:1: una tarea tiene una subtarea o ninguna (id_tarea UNIQUE)
CREATE TABLE subtarea (
  id_subtarea  INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_subtarea PRIMARY KEY,
  id_tarea     INT NOT NULL CONSTRAINT uq_subtarea_tarea UNIQUE,
  titulo       NVARCHAR(120) NOT NULL,
  completada   BIT NOT NULL CONSTRAINT df_subtarea_completada DEFAULT 0,
  CONSTRAINT fk_subtarea_tarea FOREIGN KEY (id_tarea)
    REFERENCES tarea(id_tarea) ON DELETE CASCADE
);
GO

-- ---------------------------------------------------------------------
-- 2. TABLAS INTERMEDIAS (relaciones N:M)
-- ---------------------------------------------------------------------

-- Técnicos de cada proyecto (D10 y D13). Que sean TECNICO lo comprueba la API.
CREATE TABLE miembros_proyecto (
  id_proyecto INT NOT NULL,
  id_usuario  INT NOT NULL,
  CONSTRAINT pk_miembros_proyecto PRIMARY KEY (id_proyecto, id_usuario),
  CONSTRAINT fk_mp_proyecto FOREIGN KEY (id_proyecto)
    REFERENCES proyecto(id_proyecto) ON DELETE CASCADE,
  CONSTRAINT fk_mp_usuario  FOREIGN KEY (id_usuario)
    REFERENCES usuario(id_usuario)   ON DELETE CASCADE
);
GO

-- SQL Server no permite dos cascadas desde la misma tabla (tarea) hacia esta:
-- id_tarea borra en cascada y id_tarea_previa es NO ACTION. La API borra antes
-- las dependencias en las que una tarea es la previa.
CREATE TABLE tarea_dependencia (
  id_tarea        INT NOT NULL,   -- la que espera
  id_tarea_previa INT NOT NULL,   -- la que debe terminar antes
  CONSTRAINT pk_tarea_dependencia PRIMARY KEY (id_tarea, id_tarea_previa),
  CONSTRAINT fk_td_tarea  FOREIGN KEY (id_tarea)
    REFERENCES tarea(id_tarea) ON DELETE CASCADE,
  CONSTRAINT fk_td_previa FOREIGN KEY (id_tarea_previa)
    REFERENCES tarea(id_tarea) ON DELETE NO ACTION,
  CONSTRAINT ck_td_no_self CHECK (id_tarea <> id_tarea_previa)
);
GO

-- Técnicos responsables de cada tarea (uno o varios) con sus horas estimadas.
CREATE TABLE tarea_asignacion (
  id_tarea        INT NOT NULL,
  id_usuario      INT NOT NULL,
  horas_estimadas DECIMAL(6,2) NOT NULL CONSTRAINT df_ta_horas DEFAULT 0,
  CONSTRAINT pk_tarea_asignacion PRIMARY KEY (id_tarea, id_usuario),
  CONSTRAINT fk_ta_tarea   FOREIGN KEY (id_tarea)
    REFERENCES tarea(id_tarea)     ON DELETE CASCADE,
  CONSTRAINT fk_ta_usuario FOREIGN KEY (id_usuario)
    REFERENCES usuario(id_usuario) ON DELETE CASCADE,
  CONSTRAINT ck_ta_horas CHECK (horas_estimadas >= 0)
);
GO

-- Horas reales. La FK compuesta a tarea_asignacion obliga a que quien imputa
-- tenga la tarea asignada. NO ACTION (= RESTRICT): las horas no se borran en cascada.
CREATE TABLE registro_horas (
  id_registro INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_registro_horas PRIMARY KEY,
  id_tarea    INT NOT NULL,
  id_usuario  INT NOT NULL,
  fecha       DATE NOT NULL,
  horas       DECIMAL(4,2) NOT NULL,
  comentario  NVARCHAR(255) NULL,
  CONSTRAINT fk_rh_asignacion FOREIGN KEY (id_tarea, id_usuario)
    REFERENCES tarea_asignacion(id_tarea, id_usuario) ON DELETE NO ACTION,
  CONSTRAINT ck_rh_horas CHECK (horas > 0 AND horas <= 24)
);
GO

-- ---------------------------------------------------------------------
-- 3. VISTAS (workflow y estadísticas)
-- ---------------------------------------------------------------------

-- Una tarea está bloqueada si alguna tarea previa no está en HECHO
CREATE VIEW v_tareas_bloqueadas AS
SELECT t.id_tarea,
       t.titulo,
       t.id_proyecto,
       COUNT(*) AS previas_pendientes
FROM tarea t
JOIN tarea_dependencia d ON d.id_tarea = t.id_tarea
JOIN tarea p             ON p.id_tarea = d.id_tarea_previa
WHERE p.estado <> N'HECHO'
GROUP BY t.id_tarea, t.titulo, t.id_proyecto;
GO

-- Resumen por proyecto: tareas, horas y dinero (modelo hora × precio).
CREATE VIEW v_resumen_proyecto AS
SELECT pr.id_proyecto,
       pr.nombre,
       pr.estado,
       (SELECT COUNT(*) FROM tarea t WHERE t.id_proyecto = pr.id_proyecto)                         AS total_tareas,
       (SELECT COUNT(*) FROM tarea t WHERE t.id_proyecto = pr.id_proyecto AND t.estado = N'HECHO') AS tareas_hechas,
       (SELECT COALESCE(SUM(a.horas_estimadas), 0)
          FROM tarea_asignacion a JOIN tarea t ON t.id_tarea = a.id_tarea
         WHERE t.id_proyecto = pr.id_proyecto)                                                     AS horas_estimadas,
       (SELECT COALESCE(SUM(r.horas), 0)
          FROM registro_horas r JOIN tarea t ON t.id_tarea = r.id_tarea
         WHERE t.id_proyecto = pr.id_proyecto)                                                     AS horas_reales,
       (SELECT COALESCE(SUM(a.horas_estimadas * u.coste_hora), 0)
          FROM tarea_asignacion a
          JOIN tarea t   ON t.id_tarea   = a.id_tarea
          JOIN usuario u ON u.id_usuario = a.id_usuario
         WHERE t.id_proyecto = pr.id_proyecto)                                                     AS presupuesto,
       (SELECT COALESCE(SUM(r.horas * u.coste_hora), 0)
          FROM registro_horas r
          JOIN tarea t   ON t.id_tarea   = r.id_tarea
          JOIN usuario u ON u.id_usuario = r.id_usuario
         WHERE t.id_proyecto = pr.id_proyecto)                                                     AS coste_real
FROM proyecto pr;
GO

-- =====================================================================
-- 4. DATOS DE PRUEBA
-- =====================================================================

SET IDENTITY_INSERT rol ON;
INSERT INTO rol (id_rol, codigo, nombre, descripcion) VALUES
 (1, N'ADMIN',   N'Administrador', N'Escritorio: gestiona usuarios y todos los proyectos y tareas. Móvil: solo lectura'),
 (2, N'TECNICO', N'Técnico',       N'Móvil: proyectos de los que es miembro, sus tareas, cambio de estado y registro de horas');
SET IDENTITY_INSERT rol OFF;
GO

-- 2 administradores (ids 1 y 5) y 3 técnicos (ids 2, 3 y 4)
-- Contraseñas de prueba: admin y marta → Admin1234! · laura, pau y nerea → Usuario1234!
SET IDENTITY_INSERT usuario ON;
INSERT INTO usuario (id_usuario, nombre, apellidos, nombre_usuario, email, contrasena, id_rol, coste_hora) VALUES
 (1, N'Admin', N'Proyectada', N'admin', N'admin@proyectada.com', N'$2b$11$dlaQYaH0g5.dA3YC/DK3B.PqdmMGukrUKJRcYLJ8GqCRSMurhC8b2', 1, 0),
 (2, N'Laura', N'Martín',     N'laura', N'laura@proyectada.com', N'$2b$11$jLo9Ky1WsfRuqjnMy0OwcOyp1n37DbcPM5/WPXMvuoZxM.DBm9bVS', 2, 25),
 (3, N'Pau',   N'Serra',      N'pau',   NULL,                    N'$2b$11$jLo9Ky1WsfRuqjnMy0OwcOyp1n37DbcPM5/WPXMvuoZxM.DBm9bVS', 2, 22),
 (4, N'Nerea', N'Gómez',      N'nerea', N'nerea@proyectada.com', N'$2b$11$jLo9Ky1WsfRuqjnMy0OwcOyp1n37DbcPM5/WPXMvuoZxM.DBm9bVS', 2, 28),
 (5, N'Marta', N'Ruiz',       N'marta', NULL,                    N'$2b$11$dlaQYaH0g5.dA3YC/DK3B.PqdmMGukrUKJRcYLJ8GqCRSMurhC8b2', 1, 0);
SET IDENTITY_INSERT usuario OFF;
GO

SET IDENTITY_INSERT proyecto ON;
INSERT INTO proyecto (id_proyecto, nombre, descripcion, fecha_inicio, fecha_fin, estado) VALUES
 (1, N'Portal de cursos',     N'Web y app para el catálogo de cursos', '2026-10-01', '2026-12-20', N'EN_CURSO'),
 (2, N'Rediseño de la marca', N'Identidad corporativa del centro',     '2026-09-15', '2026-10-10', N'FINALIZADO');
SET IDENTITY_INSERT proyecto OFF;
GO

-- Proyecto 1: Laura, Pau y Nerea. Proyecto 2: Nerea (está en los dos).
INSERT INTO miembros_proyecto (id_proyecto, id_usuario) VALUES
 (1, 2), (1, 3), (1, 4), (2, 4);
GO

SET IDENTITY_INSERT tarea ON;
INSERT INTO tarea (id_tarea, id_proyecto, titulo, estado, prioridad, fecha_inicio_prev, fecha_fin_prev, fecha_fin_real) VALUES
 (1, 1, N'Diseñar base de datos',           N'HECHO',       N'ALTA',  '2026-10-01', '2026-10-05', '2026-10-05'),
 (2, 1, N'Implementar API de usuarios',     N'EN_PROGRESO', N'ALTA',  '2026-10-06', '2026-10-17', NULL),
 (3, 1, N'Pantalla de login en escritorio', N'POR_HACER',   N'ALTA',  '2026-10-13', '2026-10-20', NULL),
 (4, 1, N'App móvil: lista de tareas',      N'POR_HACER',   N'MEDIA', '2026-10-20', '2026-11-03', NULL),
 (5, 2, N'Manual de identidad',             N'HECHO',       N'MEDIA', '2026-09-15', '2026-10-05', '2026-10-04');
SET IDENTITY_INSERT tarea OFF;
GO

-- Una subtarea o ninguna por tarea (las tareas 1 y 3 no tienen)
SET IDENTITY_INSERT subtarea ON;
INSERT INTO subtarea (id_subtarea, id_tarea, titulo, completada) VALUES
 (1, 2, N'Endpoint POST /auth/login',  0),
 (2, 4, N'Adaptador del RecyclerView', 0),
 (3, 5, N'Maquetación del manual',     1);
SET IDENTITY_INSERT subtarea OFF;
GO

-- 2 depende de 1; 3 y 4 dependen de 2 (=> 3 y 4 salen como bloqueadas)
INSERT INTO tarea_dependencia (id_tarea, id_tarea_previa) VALUES
 (2, 1), (3, 2), (4, 2);
GO

-- Las tareas 2 y 3 tienen dos técnicos cada una
INSERT INTO tarea_asignacion (id_tarea, id_usuario, horas_estimadas) VALUES
 (1, 2, 6), (2, 2, 10), (2, 3, 8), (3, 3, 8), (3, 4, 4), (4, 2, 12), (5, 4, 15);
GO

INSERT INTO registro_horas (id_tarea, id_usuario, fecha, horas, comentario) VALUES
 (1, 2, '2026-10-02', 3.5, N'Diagrama E-R'),
 (1, 2, '2026-10-03', 3.0, N'Script SQL'),
 (2, 2, '2026-10-07', 4.0, N'Modelos y DbContext'),
 (2, 3, '2026-10-07', 1.5, N'Hash de contraseñas con BCrypt'),
 (2, 3, '2026-10-08', 2.5, N'GET usuarios'),
 (5, 4, '2026-09-20', 6.0, N'Logo y paleta'),
 (5, 4, '2026-10-01', 8.0, N'Maquetación del manual');
GO

-- ---------------------------------------------------------------------
-- 5. COMPROBACIONES RÁPIDAS
-- ---------------------------------------------------------------------
-- SELECT name, type_desc FROM sys.objects WHERE type IN ('U','V') ORDER BY type, name;  -- 9 tablas y 2 vistas
-- SELECT u.nombre_usuario, r.codigo FROM usuario u JOIN rol r ON r.id_rol = u.id_rol;   -- 2 ADMIN, 3 TECNICO
-- SELECT * FROM v_tareas_bloqueadas;                  -- tareas 3 y 4
-- SELECT * FROM v_resumen_proyecto;                   -- proyecto 1: 1164 € de presupuesto, 14,5 h y 350,50 € reales
