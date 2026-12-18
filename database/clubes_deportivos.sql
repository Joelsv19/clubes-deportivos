CREATE DATABASE IF NOT EXISTS clubes_deportivos
    CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE clubes_deportivos;

CREATE TABLE IF NOT EXISTS clubes (
    club_id INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL,
    deporte VARCHAR(80) NOT NULL,
    ubicacion VARCHAR(150) NOT NULL,
    fecha_fundacion DATE NOT NULL,
    PRIMARY KEY (club_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS miembros (
    miembro_id INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(80) NOT NULL,
    apellido VARCHAR(80) NOT NULL,
    email VARCHAR(254) NOT NULL,
    telefono VARCHAR(30) NOT NULL,
    club_id INT NOT NULL,
    PRIMARY KEY (miembro_id),
    INDEX ix_miembros_club_id (club_id),
    CONSTRAINT fk_miembros_clubes FOREIGN KEY (club_id)
        REFERENCES clubes (club_id) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB;
