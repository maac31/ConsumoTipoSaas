-- ==========================================
-- ExploradorBaasAuth - Script MySQL
-- DB: explorador_baas_auth
-- ==========================================

CREATE DATABASE IF NOT EXISTS `explorador_baas_auth`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE `explorador_baas_auth`;

CREATE TABLE IF NOT EXISTS `usuarios` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `NombreUsuario` VARCHAR(80) NOT NULL,
  `PasswordHash` VARCHAR(200) NOT NULL,
  `FechaCreacionUtc` DATETIME(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UX_usuarios_NombreUsuario` (`NombreUsuario`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `tareas` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `UsuarioId` INT NOT NULL,
  `Titulo` VARCHAR(200) NOT NULL,
  `Completada` TINYINT(1) NOT NULL,
  `FechaCreacionUtc` DATETIME(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_tareas_UsuarioId` (`UsuarioId`),
  CONSTRAINT `FK_tareas_usuarios_UsuarioId`
    FOREIGN KEY (`UsuarioId`) REFERENCES `usuarios` (`Id`)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
