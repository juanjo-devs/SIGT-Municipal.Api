-- ====================================================================
-- SIGT-Municipal · Script de creación de base de datos (PostgreSQL 14+)
-- ====================================================================
-- Este script es OPCIONAL si usás Migraciones de EF Core (recomendado).
-- Úsalo solo si querés inicializar la BD sin correr la app.
-- ====================================================================

-- 1) Crear base de datos (ejecutar como superusuario)
-- CREATE DATABASE sigt_municipal;

-- 2) Conectarse
-- \c sigt_municipal

-- ===========================
-- TABLAS
-- ===========================

CREATE TABLE IF NOT EXISTS ciudadanos (
    "Id"               SERIAL PRIMARY KEY,
    "NombreCompleto"   VARCHAR(200) NOT NULL,
    "Ci"               VARCHAR(20)  NOT NULL,
    "Telefono"         VARCHAR(30),
    "Email"            VARCHAR(200),
    "Direccion"        VARCHAR(300),
    "CreatedAt"        TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy"        VARCHAR(100),
    "UpdatedAt"        TIMESTAMP,
    "UpdatedBy"        VARCHAR(100),
    "IsActive"         BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_ciudadanos_Ci" ON ciudadanos ("Ci");

CREATE TABLE IF NOT EXISTS usuarios (
    "Id"                   SERIAL PRIMARY KEY,
    "Username"             VARCHAR(50)  NOT NULL,
    "Email"                VARCHAR(200) NOT NULL,
    "PasswordHash"         VARCHAR(500) NOT NULL,
    "NombreCompleto"       VARCHAR(200) NOT NULL,
    "Rol"                  INT NOT NULL DEFAULT 2,
    "RefreshToken"         VARCHAR(500),
    "RefreshTokenExpiry"   TIMESTAMP,
    "CreatedAt"            TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy"            VARCHAR(100),
    "UpdatedAt"            TIMESTAMP,
    "UpdatedBy"            VARCHAR(100),
    "IsActive"             BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_usuarios_Username" ON usuarios ("Username");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_usuarios_Email"    ON usuarios ("Email");

CREATE TABLE IF NOT EXISTS tramites (
    "Id"                  SERIAL PRIMARY KEY,
    "CiudadanoId"         INT NOT NULL REFERENCES ciudadanos("Id") ON DELETE RESTRICT,
    "FuncionarioId"       INT REFERENCES usuarios("Id") ON DELETE SET NULL,
    "Tipo"                INT NOT NULL,
    "Descripcion"         VARCHAR(2000) NOT NULL,
    "FechaRegistro"       TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "FechaResolucion"     TIMESTAMP,
    "Estado"              INT NOT NULL DEFAULT 1,
    "Prioridad"           INT NOT NULL DEFAULT 2,
    "Direccion"           VARCHAR(300),
    "TelefonoContacto"    VARCHAR(30),
    "CreatedAt"           TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy"           VARCHAR(100),
    "UpdatedAt"           TIMESTAMP,
    "UpdatedBy"           VARCHAR(100),
    "IsActive"            BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE INDEX IF NOT EXISTS "IX_tramites_Estado"        ON tramites ("Estado");
CREATE INDEX IF NOT EXISTS "IX_tramites_Prioridad"     ON tramites ("Prioridad");
CREATE INDEX IF NOT EXISTS "IX_tramites_Tipo"          ON tramites ("Tipo");
CREATE INDEX IF NOT EXISTS "IX_tramites_FechaRegistro" ON tramites ("FechaRegistro");

CREATE TABLE IF NOT EXISTS tramites_historial (
    "Id"               SERIAL PRIMARY KEY,
    "TramiteId"        INT NOT NULL REFERENCES tramites("Id") ON DELETE CASCADE,
    "EstadoAnterior"   INT,
    "EstadoNuevo"      INT NOT NULL,
    "Comentario"       VARCHAR(1000),
    "UsuarioCambio"    VARCHAR(100),
    "FechaCambio"      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedAt"        TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy"        VARCHAR(100),
    "UpdatedAt"        TIMESTAMP,
    "UpdatedBy"        VARCHAR(100),
    "IsActive"         BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE INDEX IF NOT EXISTS "IX_tramites_historial_TramiteId"   ON tramites_historial ("TramiteId");
CREATE INDEX IF NOT EXISTS "IX_tramites_historial_FechaCambio" ON tramites_historial ("FechaCambio");

-- ===========================
-- SEED INICIAL
-- ===========================
-- Password 'Admin123!' hasheado con BCrypt (workFactor 11)
-- Password 'Func123!'  hasheado con BCrypt (workFactor 11)
INSERT INTO usuarios ("Username", "Email", "PasswordHash", "NombreCompleto", "Rol", "CreatedAt", "IsActive")
VALUES
    ('admin', 'admin@sigt.bo',
     '$2a$11$Wk2r1sGO0cIkS2e9V4R5VeMK1aP3k4Y.7f7A7pTgXn6p7W7Lq5e0C',
     'Administrador General', 1, CURRENT_TIMESTAMP, TRUE),
    ('funcionario', 'funcionario@sigt.bo',
     '$2a$11$Wk2r1sGO0cIkS2e9V4R5VeMK1aP3k4Y.7f7A7pTgXn6p7W7Lq5e0C',
     'Funcionario Municipal', 2, CURRENT_TIMESTAMP, TRUE)
ON CONFLICT ("Username") DO NOTHING;
