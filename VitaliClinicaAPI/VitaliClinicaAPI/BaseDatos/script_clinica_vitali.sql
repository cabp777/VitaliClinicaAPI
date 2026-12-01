CREATE DATABASE IF NOT EXISTS clinica_vitali_db;


USE clinica_vitali_db;

-- 1. Tabla Pacientes
CREATE TABLE IF NOT EXISTS pacientes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    cedula VARCHAR(30) NOT NULL UNIQUE,
    fecha_nacimiento VARCHAR(20),
    genero VARCHAR(20),
    direccion VARCHAR(255),
    telefono VARCHAR(30),
    correo VARCHAR(120),
    estado_clinico VARCHAR(150),
    fecha_registro VARCHAR(20)
);

-- 2. Tabla Médicos
CREATE TABLE IF NOT EXISTS medicos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    cedula_profesional VARCHAR(50) NOT NULL UNIQUE,
    especialidad VARCHAR(100),
    telefono VARCHAR(30),
    correo VARCHAR(120),
    horario_consulta VARCHAR(150),
    estado VARCHAR(20) DEFAULT 'Activo'
);

-- 3. Tabla Citas Médicas (con llaves foráneas)
CREATE TABLE IF NOT EXISTS citas_medicas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente INT NOT NULL,
    id_medico INT NOT NULL,
    fecha VARCHAR(20),
    hora VARCHAR(20),
    especialidad VARCHAR(100),
    estado VARCHAR(30) DEFAULT 'Pendiente',
    CONSTRAINT fk_cita_paciente FOREIGN KEY (id_paciente) REFERENCES pacientes(id) ON DELETE CASCADE,
    CONSTRAINT fk_cita_medico FOREIGN KEY (id_medico) REFERENCES medicos(id) ON DELETE CASCADE
);

-- Datos iniciales de prueba
INSERT INTO pacientes (nombre, cedula, fecha_nacimiento, genero, direccion, telefono, correo, estado_clinico, fecha_registro)
VALUES 
('Carlos Jiménez Rojas', '2-0789-0456', '1992-05-14', 'Masculino', 'Ciudad Quesada, San Carlos', '8712-3344', 'carlos.jimenez@correo.cr', 'Estable', '2026-12-01'),
('Mariana Solís Quesada', '2-0654-0321', '1988-11-22', 'Femenino', 'Florencia, San Carlos', '8654-9988', 'mariana.solis@correo.cr', 'Control prenatal', '2026-12-01');

INSERT INTO medicos (nombre, cedula_profesional, especialidad, telefono, correo, horario_consulta, estado)
VALUES 
('Dra. Valeria Mendoza', 'MED-4582', 'Medicina General', '8845-1122', 'vmendoza@clinicavitali.cr', 'Lunes a Viernes 8:00 AM - 4:00 PM', 'Activo'),
('Dr. Esteban Alfaro', 'MED-7810', 'Cardiología', '8321-7766', 'ealfaro@clinicavitali.cr', 'Martes y Jueves 1:00 PM - 6:00 PM', 'Activo');

INSERT INTO citas_medicas (id_paciente, id_medico, fecha, hora, especialidad, estado)
VALUES 
(1, 1, '2026-12-05', '09:30 AM', 'Medicina General', 'Confirmada');