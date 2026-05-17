
use BDGym

-- Inserción de 30 clientes para la tabla Administracion.Cliente
INSERT INTO Administracion.Cliente 
(ClienteCodigo, ClienteNombres, ClienteApellidoPaterno, ClienteApellidoMaterno, ClienteTipoDocumento, ClienteNumeroDocumento, ClienteGenero, ClienteFechaNacimiento, ClienteTelefono, ClienteDireccion, ClienteEstado)
VALUES
('CLI00001', 'María Elena', 'García', 'López', 'DNI', '12345678', 'F', '1985-03-15', '987654321', 'Av. Larco 123, Trujillo', 'A'),
('CLI00002', 'Carlos Alberto', 'Rodríguez', 'Sánchez', 'DNI', '87654321', 'M', '1992-07-22', '956123789', 'Jr. Bolívar 456, La Libertad', 'A'),
('CLI00003', 'Ana Sofía', 'Martínez', 'Herrera', 'DNI', '23456789', 'F', '1988-11-08', '923456789', 'Calle Los Pinos 789, Trujillo', 'A'),
('CLI00004', 'José Luis', 'Fernández', 'Castillo', 'DNI', '34567890', 'M', '1975-12-03', '912345678', 'Av. España 321, La Libertad', 'I'),
('CLI00005', 'Lucía Isabel', 'Torres', 'Vega', 'DNI', '45678901', 'F', '1990-04-17', '901234567', 'Jr. Independencia 654, Trujillo', 'A'),
('CLI00006', 'Miguel Ángel', 'Ramírez', 'Morales', 'DNI', '56789012', 'M', '1983-09-25', '989876543', 'Calle San Martín 987, La Libertad', 'A'),
('CLI00007', 'Carmen Rosa', 'Jiménez', 'Díaz', 'DNI', '67890123', 'F', '1995-01-12', '978765432', 'Av. Mansiche 147, Trujillo', 'A'),
('CLI00008', 'Roberto Carlos', 'Vargas', 'Ruiz', 'DNI', '78901234', 'M', '1987-06-30', '967654321', 'Jr. Gamarra 258, La Libertad', 'A'),
('CLI00009', 'Patricia', 'Mendoza', 'Silva', 'DNI', '89012345', 'F', '1991-08-14', '956543210', 'Calle Las Flores 369, Trujillo', 'I'),
('CLI00010', 'Fernando José', 'Cruz', 'Paredes', 'DNI', '90123456', 'M', '1979-02-28', '945432109', 'Av. El Ejército 741, La Libertad', 'A'),
('CLI00011', 'Gabriela', 'Quispe', 'Mamani', 'DNI', '01234567', 'F', '1993-10-05', '934321098', 'Jr. Ayacucho 852, Trujillo', 'A'),
('CLI00012', 'Andrés Manuel', 'Huamán', 'Ccanto', 'DNI', '11234568', 'M', '1986-03-18', '923210987', 'Calle Bolognesi 963, La Libertad', 'A'),
('CLI00013', 'Roxana', 'Flores', 'Chávez', 'DNI', '21234569', 'F', '1989-12-07', '912109876', 'Av. Los Incas 174, Trujillo', 'A'),
('CLI00014', 'Javier Eduardo', 'Moreno', 'Gutiérrez', 'DNI', '31234570', 'M', '1994-05-23', '901098765', 'Jr. Grau 285, La Libertad', 'I'),
('CLI00015', 'Verónica', 'Prado', 'Salinas', 'DNI', '41234571', 'F', '1982-09-11', '990987654', 'Calle Pizarro 396, Trujillo', 'A'),
('CLI00016', 'Oscar Raúl', 'Delgado', 'Rojas', 'DNI', '51234572', 'M', '1996-01-26', '981876543', 'Av. La Marina 507, La Libertad', 'A'),
('CLI00017', 'Karina', 'Espinoza', 'Valdez', 'DNI', '61234573', 'F', '1984-07-19', '972765432', 'Jr. 28 de Julio 618, Trujillo', 'A'),
('CLI00018', 'Ricardo', 'Campos', 'Núñez', 'DNI', '71234574', 'M', '1991-11-02', '963654321', 'Calle Huáscar 729, La Libertad', 'A'),
('CLI00019', 'Sandra', 'Aguilar', 'Montoya', 'DNI', '81234575', 'F', '1988-04-08', '954543210', 'Av. Túpac Amaru 830, Trujillo', 'I'),
('CLI00020', 'Daniel', 'Herrera', 'Carrasco', 'DNI', '91234576', 'M', '1977-08-15', '945432100', 'Jr. Cusco 941, La Libertad', 'A'),
('CLI00021', 'Mónica', 'Vásquez', 'Peña', 'DNI', '12345679', 'F', '1992-12-21', '936321099', 'Calle Arequipa 152, Trujillo', 'A'),
('CLI00022', 'Alejandro', 'Benítez', 'Solano', 'DNI', '22345680', 'M', '1985-02-04', '927210988', 'Av. Víctor Larco 263, La Libertad', 'A'),
('CLI00023', 'Silvia', 'Ramos', 'Cordero', 'DNI', '32345681', 'F', '1990-08-27', '918109877', 'Jr. Sucre 374, Trujillo', 'A'),
('CLI00024', 'Hugo', 'Alarcón', 'Medina', 'DNI', '42345682', 'M', '1987-06-13', '909098766', 'Calle Miraflores 485, La Libertad', 'I'),
('CLI00025', 'Elena', 'Cabrera', 'Villanueva', 'DNI', '52345683', 'F', '1993-03-09', '998987655', 'Av. Los Jardines 596, Trujillo', 'A'),
('CLI00026', 'Raúl', 'Navarro', 'Ibáñez', 'DNI', '62345684', 'M', '1981-10-16', '987876544', 'Jr. Lima 607, La Libertad', 'A'),
('CLI00027', 'Tatiana', 'Guerrero', 'Sandoval', 'DNI', '72345685', 'F', '1995-05-31', '976765433', 'Calle Tacna 718, Trujillo', 'A'),
('CLI00028', 'Sergio', 'Peña', 'Huanca', 'DNI', '82345686', 'M', '1989-01-07', '965654322', 'Av. Fátima 829, La Libertad', 'A'),
('CLI00029', 'Yolanda', 'Cortez', 'Arias', 'DNI', '92345687', 'F', '1986-09-24', '954543211', 'Jr. Jerusalén 930, Trujillo', 'I'),
('CLI00030', 'Francisco', 'Reyes', 'Ponce', 'DNI', '02345688', 'M', '1994-07-18', '943432100', 'Calle Unión 041, La Libertad', 'A');


-- Inserción de 15 lesiones para la tabla Administracion.Lesion
INSERT INTO Administracion.Lesion 
(LesionCodigo, LesionDescripcion, LesionFecha, LesionGravedad, LesionEstado, LesionClienteCodigo)
VALUES
('LES0001', 'Esguince de tobillo derecho', '2024-11-15', 'Leve', 'A', 'CLI00001'),
('LES0002', 'Fractura de radio izquierdo', '2024-10-28', 'Grave', 'A', 'CLI00003'),
('LES0003', 'Contusión en rodilla izquierda', '2024-12-05', 'Leve', 'A', 'CLI00005'),
('LES0004', 'Luxación de hombro derecho', '2024-09-20', 'Moderada', 'I', 'CLI00007'),
('LES0005', 'Desgarro muscular en isquiotibiales', '2024-11-30', 'Moderada', 'A', 'CLI00002'),
('LES0006', 'Herida cortante en antebrazo', '2024-12-10', 'Leve', 'A', 'CLI00010'),
('LES0007', 'Traumatismo craneoencefálico leve', '2024-08-15', 'Moderada', 'A', 'CLI00012'),
('LES0008', 'Fractura de clavícula', '2024-07-22', 'Grave', 'A', 'CLI00015'),
('LES0009', 'Tendinitis en muñeca derecha', '2024-12-20', 'Leve', 'A', 'CLI00018'),
('LES0010', 'Quemadura de segundo grado en mano', '2024-11-08', 'Moderada', 'A', 'CLI00020'),
('LES0011', 'Esguince cervical por latigazo', '2024-09-05', 'Moderada', 'I', 'CLI00022'),
('LES0012', 'Fractura de costilla', '2024-06-18', 'Grave', 'A', 'CLI00025'),
('LES0013', 'Distensión muscular en gemelos', '2024-12-28', 'Leve', 'A', 'CLI00027'),
('LES0014', 'Contusión múltiple por caída', '2024-10-12', 'Moderada', 'A', 'CLI00030'),
('LES0015', 'Corte profundo en dedo índice', '2024-11-25', 'Leve', 'I', 'CLI00008');

	-- Inserción de 30 datos físicos para la tabla Administracion.DatoFisico (uno por cada cliente)
	INSERT INTO Administracion.DatoFisico 
	(DatoFisicoCodigo, DatoFisicoPeso, DatoFisicoAltura, DatoFisicoImc, DatoFisicoCintura, DatoFisicoCadera, DatoFisicoPecho, DatoFisicoBicep, DatoFisicoTricep, DatoFisicoMuslo, DatoFisicoPantorilla, DatoFisicoEstado, DatoFisicoClienteCodigo)
	VALUES
	-- CLI00001 - María Elena García López (F, 39 años)
	('DFI0001', 62.50, 1.65, 22.96, 68.50, 95.00, 88.00, 26.50, 23.00, 52.00, 34.50, 'A', 'CLI00001'),

	-- CLI00002 - Carlos Alberto Rodríguez Sánchez (M, 32 años)
	('DFI0002', 85.00, 1.78, 26.83, 88.00, 98.50, 102.00, 35.50, 28.50, 58.00, 38.00, 'A', 'CLI00002'),

	-- CLI00003 - Ana Sofía Martínez Herrera (F, 36 años)
	('DFI0003', 55.25, 1.60, 21.58, 64.00, 90.00, 84.50, 24.00, 21.50, 48.50, 32.00, 'A', 'CLI00003'),

	-- CLI00004 - José Luis Fernández Castillo (M, 49 años)
	('DFI0004', 92.75, 1.75, 30.29, 102.00, 105.50, 108.00, 38.00, 32.00, 62.50, 40.50, 'I', 'CLI00004'),

	-- CLI00005 - Lucía Isabel Torres Vega (F, 34 años)
	('DFI0005', 58.00, 1.68, 20.55, 66.50, 92.50, 86.00, 25.50, 22.00, 50.00, 33.50, 'A', 'CLI00005'),

	-- CLI00006 - Miguel Ángel Ramírez Morales (M, 41 años)
	('DFI0006', 78.50, 1.82, 23.71, 82.00, 95.00, 98.50, 33.00, 26.50, 55.50, 36.50, 'A', 'CLI00006'),

	-- CLI00007 - Carmen Rosa Jiménez Díaz (F, 29 años)
	('DFI0007', 52.75, 1.62, 20.09, 62.00, 88.50, 82.00, 23.50, 20.50, 47.00, 31.00, 'A', 'CLI00007'),

	-- CLI00008 - Roberto Carlos Vargas Ruiz (M, 37 años)
	('DFI0008', 88.25, 1.76, 28.51, 94.50, 102.00, 105.50, 36.50, 30.00, 60.00, 39.50, 'A', 'CLI00008'),

	-- CLI00009 - Patricia Mendoza Silva (F, 33 años)
	('DFI0009', 64.00, 1.66, 23.23, 72.00, 98.00, 90.50, 27.50, 24.00, 53.50, 35.50, 'I', 'CLI00009'),

	-- CLI00010 - Fernando José Cruz Paredes (M, 45 años)
	('DFI0010', 81.50, 1.80, 25.15, 86.00, 99.50, 100.00, 34.00, 27.50, 56.50, 37.50, 'A', 'CLI00010'),

	-- CLI00011 - Gabriela Quispe Mamani (F, 31 años)
	('DFI0011', 59.25, 1.58, 23.74, 69.50, 94.00, 87.50, 26.00, 22.50, 51.00, 33.00, 'A', 'CLI00011'),

	-- CLI00012 - Andrés Manuel Huamán Ccanto (M, 38 años)
	('DFI0012', 76.00, 1.73, 25.40, 84.00, 96.50, 96.00, 32.50, 26.00, 54.50, 36.00, 'A', 'CLI00012'),

	-- CLI00013 - Roxana Flores Chávez (F, 35 años)
	('DFI0013', 61.75, 1.64, 22.96, 70.50, 96.00, 89.00, 27.00, 23.50, 52.50, 34.00, 'A', 'CLI00013'),

	-- CLI00014 - Javier Eduardo Moreno Gutiérrez (M, 30 años)
	('DFI0014', 72.50, 1.77, 23.15, 78.00, 93.00, 94.50, 31.00, 25.00, 53.00, 35.00, 'I', 'CLI00014'),

	-- CLI00015 - Verónica Prado Salinas (F, 42 años)
	('DFI0015', 66.25, 1.67, 23.77, 74.00, 100.50, 92.00, 28.50, 25.00, 55.00, 36.50, 'A', 'CLI00015'),

	-- CLI00016 - Oscar Raúl Delgado Rojas (M, 28 años)
	('DFI0016', 69.50, 1.74, 22.94, 76.00, 91.50, 92.50, 30.00, 24.50, 52.00, 34.50, 'A', 'CLI00016'),

	-- CLI00017 - Karina Espinoza Valdez (F, 40 años)
	('DFI0017', 57.50, 1.61, 22.18, 67.00, 91.50, 85.50, 25.00, 21.50, 49.50, 32.50, 'A', 'CLI00017'),

	-- CLI00018 - Ricardo Campos Núñez (M, 33 años)
	('DFI0018', 83.75, 1.79, 26.10, 90.00, 100.00, 103.50, 35.00, 28.00, 57.50, 38.50, 'A', 'CLI00018'),

	-- CLI00019 - Sandra Aguilar Montoya (F, 36 años)
	('DFI0019', 63.50, 1.63, 23.90, 71.50, 97.50, 90.50, 27.50, 24.00, 53.00, 35.00, 'I', 'CLI00019'),

	-- CLI00020 - Daniel Herrera Carrasco (M, 47 años)
	('DFI0020', 89.00, 1.81, 27.18, 96.00, 103.50, 106.00, 37.00, 30.50, 61.00, 40.00, 'A', 'CLI00020'),

	-- CLI00021 - Mónica Vásquez Peña (F, 32 años)
	('DFI0021', 54.75, 1.59, 21.66, 63.50, 89.00, 83.00, 24.50, 21.00, 48.00, 31.50, 'A', 'CLI00021'),

	-- CLI00022 - Alejandro Benítez Solano (M, 39 años)
	('DFI0022', 77.25, 1.75, 25.22, 83.50, 96.00, 97.50, 32.50, 26.50, 55.00, 36.50, 'A', 'CLI00022'),

	-- CLI00023 - Silvia Ramos Cordero (F, 34 años)
	('DFI0023', 60.50, 1.65, 22.22, 68.00, 93.50, 87.50, 26.50, 22.50, 51.50, 33.50, 'A', 'CLI00023'),

	-- CLI00024 - Hugo Alarcón Medina (M, 37 años)
	('DFI0024', 86.50, 1.77, 27.62, 92.50, 101.50, 104.50, 36.00, 29.50, 59.50, 39.00, 'I', 'CLI00024'),

	-- CLI00025 - Elena Cabrera Villanueva (F, 31 años)
	('DFI0025', 56.25, 1.60, 21.97, 65.50, 90.50, 84.00, 24.50, 21.50, 49.00, 32.00, 'A', 'CLI00025'),

	-- CLI00026 - Raúl Navarro Ibáñez (M, 43 años)
	('DFI0026', 80.75, 1.78, 25.49, 87.00, 98.50, 99.50, 33.50, 27.00, 56.00, 37.00, 'A', 'CLI00026'),

	-- CLI00027 - Tatiana Guerrero Sandoval (F, 29 años)
	('DFI0027', 53.50, 1.63, 20.13, 61.50, 87.50, 81.50, 23.00, 20.00, 46.50, 30.50, 'A', 'CLI00027'),

	-- CLI00028 - Sergio Peña Huanca (M, 35 años)
	('DFI0028', 74.25, 1.76, 23.98, 80.50, 94.50, 95.50, 31.50, 25.50, 54.00, 35.50, 'A', 'CLI00028'),

	-- CLI00029 - Yolanda Cortez Arias (F, 38 años)
	('DFI0029', 65.75, 1.66, 23.87, 73.50, 99.00, 91.50, 28.00, 24.50, 54.50, 36.00, 'I', 'CLI00029'),

	-- CLI00030 - Francisco Reyes Ponce (M, 30 años)
	('DFI0030', 71.00, 1.75, 23.18, 77.50, 92.50, 93.50, 30.50, 24.00, 52.50, 34.50, 'A', 'CLI00030');


	-- =========================================================================================
	-- INSERCIÓN DE 5 TIPOS DE OBJETIVOS
	-- =========================================================================================

	INSERT INTO Administracion.TipoObjetivo 
	(TipoObjetivoCodigo, TipoObjetivoNombre, TipoObjetivoDescripcion, TipoObjetivoEstado)
	VALUES
	('TOB0001', 'Pérdida de Peso', 'Reducir peso corporal y grasa mediante ejercicio cardiovascular y dieta', 'A'),
	('TOB0002', 'Ganancia Muscular', 'Aumentar masa muscular mediante entrenamiento de fuerza y resistencia', 'A'),
	('TOB0003', 'Rehabilitación', 'Recuperación funcional tras lesión o cirugía mediante terapia física', 'A'),
	('TOB0004', 'Mantenimiento', 'Mantener condición física actual y prevenir deterioro', 'A'),
	('TOB0005', 'Rendimiento Deportivo', 'Mejorar capacidades específicas para competición deportiva', 'A');

	-- =========================================================================================
	-- INSERCIÓN DE 30 OBJETIVOS (UNO PARA CADA CLIENTE)
	-- =========================================================================================

	INSERT INTO Administracion.Objetivo 
	(ObjetivoCodigo, ObjetivoDescripcion, ObjetivoFechaInicio, ObjetivoFechaFin, ObjetivoEstado, ObjetivoTipoObjetivoCodigo, ObjetivoClienteCodigo)
	VALUES
	-- CLI00001 - María Elena García López (F, 39 años, IMC 22.96)
	('OBJ0001', 'Mantener peso actual y mejorar tono muscular', '2024-12-01', '2025-07-01', 'A', 'TOB0004', 'CLI00001'),

	-- CLI00002 - Carlos Alberto Rodríguez Sánchez (M, 32 años, IMC 26.83)
	('OBJ0002', 'Reducir 8kg de peso y mejorar composición corporal', '2024-11-15', '2025-07-15', 'A', 'TOB0001', 'CLI00002'),

	-- CLI00003 - Ana Sofía Martínez Herrera (F, 36 años, IMC 21.58)
	('OBJ0003', 'Aumentar 3kg de masa muscular en tren superior', '2024-12-10', '2025-08-10', 'A', 'TOB0002', 'CLI00003'),

	-- CLI00004 - José Luis Fernández Castillo (M, 49 años, IMC 30.29)
	('OBJ0004', 'Perder 15kg y controlar diabetes tipo 2', '2024-10-01', '2025-10-01', 'I', 'TOB0001', 'CLI00004'),

	-- CLI00005 - Lucía Isabel Torres Vega (F, 34 años, IMC 20.55)
	('OBJ0005', 'Preparación física para maratón local', '2024-12-15', '2025-07-15', 'A', 'TOB0005', 'CLI00005'),

	-- CLI00006 - Miguel Ángel Ramírez Morales (M, 41 años, IMC 23.71)
	('OBJ0006', 'Aumentar fuerza en press de banca y sentadilla', '2024-11-20', '2025-08-20', 'A', 'TOB0002', 'CLI00006'),

	-- CLI00007 - Carmen Rosa Jiménez Díaz (F, 29 años, IMC 20.09)
	('OBJ0007', 'Mantener condición física post-embarazo', '2024-12-05', '2025-12-05', 'A', 'TOB0004', 'CLI00007'),

	-- CLI00008 - Roberto Carlos Vargas Ruiz (M, 37 años, IMC 28.51)
	('OBJ0008', 'Rehabilitación post-operatoria de rodilla', '2024-11-01', '2025-08-01', 'A', 'TOB0003', 'CLI00008'),

	-- CLI00009 - Patricia Mendoza Silva (F, 33 años, IMC 23.23)
	('OBJ0009', 'Reducir 5kg y tonificar abdomen', '2024-10-15', '2025-08-15', 'I', 'TOB0001', 'CLI00009'),

	-- CLI00010 - Fernando José Cruz Paredes (M, 45 años, IMC 25.15)
	('OBJ0010', 'Mejorar resistencia cardiovascular', '2024-12-01', '2025-09-01', 'A', 'TOB0004', 'CLI00010'),

	-- CLI00011 - Gabriela Quispe Mamani (F, 31 años, IMC 23.74)
	('OBJ0011', 'Aumentar masa muscular en piernas', '2024-11-25', '2025-07-25', 'A', 'TOB0002', 'CLI00011'),

	-- CLI00012 - Andrés Manuel Huamán Ccanto (M, 38 años, IMC 25.40)
	('OBJ0012', 'Rehabilitación de lesión cervical', '2024-09-10', '2025-08-10', 'A', 'TOB0003', 'CLI00012'),

	-- CLI00013 - Roxana Flores Chávez (F, 35 años, IMC 22.96)
	('OBJ0013', 'Preparación para competencia de natación', '2024-12-20', '2025-08-20', 'A', 'TOB0005', 'CLI00013'),

	-- CLI00014 - Javier Eduardo Moreno Gutiérrez (M, 30 años, IMC 23.15)
	('OBJ0014', 'Ganar 5kg de masa muscular magra', '2024-11-05', '2025-08-05', 'I', 'TOB0002', 'CLI00014'),

	-- CLI00015 - Verónica Prado Salinas (F, 42 años, IMC 23.77)
	('OBJ0015', 'Mantener flexibilidad y prevenir lesiones', '2024-12-15', '2025-12-15', 'A', 'TOB0004', 'CLI00015'),

	-- CLI00016 - Oscar Raúl Delgado Rojas (M, 28 años, IMC 22.94)
	('OBJ0016', 'Entrenamiento para torneo de fútbol', '2024-12-01', '2025-07-01', 'A', 'TOB0005', 'CLI00016'),

	-- CLI00017 - Karina Espinoza Valdez (F, 40 años, IMC 22.18)
	('OBJ0017', 'Reducir 3kg y mejorar definición muscular', '2024-11-10', '2025-08-10', 'A', 'TOB0001', 'CLI00017'),

	-- CLI00018 - Ricardo Campos Núñez (M, 33 años, IMC 26.10)
	('OBJ0018', 'Rehabilitación de fractura de clavícula', '2024-08-01', '2025-08-01', 'A', 'TOB0003', 'CLI00018'),

	-- CLI00019 - Sandra Aguilar Montoya (F, 36 años, IMC 23.90)
	('OBJ0019', 'Perder 7kg para evento especial', '2024-10-20', '2025-08-20', 'I', 'TOB0001', 'CLI00019'),

	-- CLI00020 - Daniel Herrera Carrasco (M, 47 años, IMC 27.18)
	('OBJ0020', 'Reducir 10kg y mejorar salud cardiovascular', '2024-11-30', '2025-08-30', 'A', 'TOB0001', 'CLI00020'),

	-- CLI00021 - Mónica Vásquez Peña (F, 32 años, IMC 21.66)
	('OBJ0021', 'Aumentar fuerza y resistencia general', '2024-12-05', '2025-08-05', 'A', 'TOB0002', 'CLI00021'),

	-- CLI00022 - Alejandro Benítez Solano (M, 39 años, IMC 25.22)
	('OBJ0022', 'Mantener condición física actual', '2024-12-10', '2025-12-10', 'A', 'TOB0004', 'CLI00022'),

	-- CLI00023 - Silvia Ramos Cordero (F, 34 años, IMC 22.22)
	('OBJ0023', 'Preparación para medio maratón', '2024-11-15', '2025-08-15', 'A', 'TOB0005', 'CLI00023'),

	-- CLI00024 - Hugo Alarcón Medina (M, 37 años, IMC 27.62)
	('OBJ0024', 'Rehabilitación de múltiples contusiones', '2024-10-15', '2025-12-15', 'I', 'TOB0003', 'CLI00024'),

	-- CLI00025 - Elena Cabrera Villanueva (F, 31 años, IMC 21.97)
	('OBJ0025', 'Ganar 2kg de masa muscular en glúteos', '2024-12-01', '2025-07-01', 'A', 'TOB0002', 'CLI00025'),

	-- CLI00026 - Raúl Navarro Ibáñez (M, 43 años, IMC 25.49)
	('OBJ0026', 'Reducir 6kg y mejorar condición física', '2024-11-20', '2025-10-20', 'A', 'TOB0001', 'CLI00026'),

	-- CLI00027 - Tatiana Guerrero Sandoval (F, 29 años, IMC 20.13)
	('OBJ0027', 'Mantener peso y mejorar flexibilidad', '2024-12-15', '2025-10-15', 'A', 'TOB0004', 'CLI00027'),

	-- CLI00028 - Sergio Peña Huanca (M, 35 años, IMC 23.98)
	('OBJ0028', 'Aumentar masa muscular en brazos', '2024-11-25', '2025-08-25', 'A', 'TOB0002', 'CLI00028'),

	-- CLI00029 - Yolanda Cortez Arias (F, 38 años, IMC 23.87)
	('OBJ0029', 'Rehabilitación de tendinitis en muñeca', '2024-11-01', '2025-09-01', 'I', 'TOB0003', 'CLI00029'),

	-- CLI00030 - Francisco Reyes Ponce (M, 30 años, IMC 23.18)
	('OBJ0030', 'Entrenamiento para competencia de CrossFit', '2024-12-01', '2025-08-01', 'A', 'TOB0005', 'CLI00030');


	-- =========================================================================================
	-- INSERCIÓN DE 30 HISTORIALES DE RUTINA (UNO PARA CADA CLIENTE)
	-- =========================================================================================

	INSERT INTO Administracion.HistorialRutina 
	(HistorialRutinaCodigo, HistorialRutinaFecha, HistorialRutinaParteCuerpo, HistorialRutinaTiempo, HistorialRutinaEstado, HistorialRutinaClienteCodigo)
	VALUES
	-- CLI00001 - María Elena García López (Mantenimiento)
	('HRU0001', '2024-12-20', 'Cuerpo Completo', 60.00, 'A', 'CLI00001'),

	-- CLI00002 - Carlos Alberto Rodríguez Sánchez (Pérdida de peso)
	('HRU0002', '2024-12-19', 'Cardio y Core', 75.00, 'A', 'CLI00002'),

	-- CLI00003 - Ana Sofía Martínez Herrera (Ganancia muscular tren superior)
	('HRU0003', '2024-12-21', 'Tren Superior', 50.00, 'A', 'CLI00003'),

	-- CLI00004 - José Luis Fernández Castillo (Pérdida de peso - Inactivo)
	('HRU0004', '2024-11-15', 'Cardio Moderado', 45.00, 'I', 'CLI00004'),

	-- CLI00005 - Lucía Isabel Torres Vega (Preparación maratón)
	('HRU0005', '2024-12-22', 'Cardio Resistencia', 90.00, 'A', 'CLI00005'),

	-- CLI00006 - Miguel Ángel Ramírez Morales (Ganancia de fuerza)
	('HRU0006', '2024-12-18', 'Fuerza Tren Inferior', 65.00, 'A', 'CLI00006'),

	-- CLI00007 - Carmen Rosa Jiménez Díaz (Mantenimiento post-embarazo)
	('HRU0007', '2024-12-20', 'Funcional Suave', 40.00, 'A', 'CLI00007'),

	-- CLI00008 - Roberto Carlos Vargas Ruiz (Rehabilitación rodilla)
	('HRU0008', '2024-12-17', 'Rehabilitación', 35.00, 'A', 'CLI00008'),

	-- CLI00009 - Patricia Mendoza Silva (Pérdida de peso - Inactiva)
	('HRU0009', '2024-11-20', 'Cardio y Tonificación', 55.00, 'I', 'CLI00009'),

	-- CLI00010 - Fernando José Cruz Paredes (Resistencia cardiovascular)
	('HRU0010', '2024-12-21', 'Cardio Intervalos', 70.00, 'A', 'CLI00010'),

	-- CLI00011 - Gabriela Quispe Mamani (Ganancia muscular piernas)
	('HRU0011', '2024-12-19', 'Tren Inferior', 55.00, 'A', 'CLI00011'),

	-- CLI00012 - Andrés Manuel Huamán Ccanto (Rehabilitación cervical)
	('HRU0012', '2024-12-16', 'Rehabilitación Cuello', 30.00, 'A', 'CLI00012'),

	-- CLI00013 - Roxana Flores Chávez (Preparación natación)
	('HRU0013', '2024-12-22', 'Natación Técnica', 80.00, 'A', 'CLI00013'),

	-- CLI00014 - Javier Eduardo Moreno Gutiérrez (Ganancia muscular - Inactivo)
	('HRU0014', '2024-11-25', 'Hipertrofia', 60.00, 'I', 'CLI00014'),

	-- CLI00015 - Verónica Prado Salinas (Flexibilidad y prevención)
	('HRU0015', '2024-12-20', 'Yoga y Estiramiento', 45.00, 'A', 'CLI00015'),

	-- CLI00016 - Oscar Raúl Delgado Rojas (Entrenamiento fútbol)
	('HRU0016', '2024-12-21', 'Fútbol Específico', 85.00, 'A', 'CLI00016'),

	-- CLI00017 - Karina Espinoza Valdez (Pérdida de peso y definición)
	('HRU0017', '2024-12-18', 'HIIT y Tonificación', 50.00, 'A', 'CLI00017'),

	-- CLI00018 - Ricardo Campos Núñez (Rehabilitación clavícula)
	('HRU0018', '2024-12-15', 'Rehabilitación Hombro', 40.00, 'A', 'CLI00018'),

	-- CLI00019 - Sandra Aguilar Montoya (Pérdida de peso - Inactiva)
	('HRU0019', '2024-11-30', 'Cardio Moderado', 45.00, 'I', 'CLI00019'),

	-- CLI00020 - Daniel Herrera Carrasco (Pérdida de peso cardiovascular)
	('HRU0020', '2024-12-19', 'Cardio Intenso', 65.00, 'A', 'CLI00020'),

	-- CLI00021 - Mónica Vásquez Peña (Fuerza y resistencia)
	('HRU0021', '2024-12-22', 'Fuerza Funcional', 55.00, 'A', 'CLI00021'),

	-- CLI00022 - Alejandro Benítez Solano (Mantenimiento)
	('HRU0022', '2024-12-20', 'Entrenamiento Mixto', 60.00, 'A', 'CLI00022'),

	-- CLI00023 - Silvia Ramos Cordero (Preparación medio maratón)
	('HRU0023', '2024-12-21', 'Running Progresivo', 75.00, 'A', 'CLI00023'),

	-- CLI00024 - Hugo Alarcón Medina (Rehabilitación contusiones - Inactivo)
	('HRU0024', '2024-11-10', 'Rehabilitación General', 25.00, 'I', 'CLI00024'),

	-- CLI00025 - Elena Cabrera Villanueva (Ganancia muscular glúteos)
	('HRU0025', '2024-12-20', 'Glúteos y Piernas', 50.00, 'A', 'CLI00025'),

	-- CLI00026 - Raúl Navarro Ibáñez (Pérdida de peso y condición)
	('HRU0026', '2024-12-18', 'Cardio y Fuerza', 70.00, 'A', 'CLI00026'),

	-- CLI00027 - Tatiana Guerrero Sandoval (Mantenimiento y flexibilidad)
	('HRU0027', '2024-12-22', 'Pilates y Estiramiento', 45.00, 'A', 'CLI00027'),

	-- CLI00028 - Sergio Peña Huanca (Ganancia muscular brazos)
	('HRU0028', '2024-12-19', 'Tren Superior', 55.00, 'A', 'CLI00028'),

	-- CLI00029 - Yolanda Cortez Arias (Rehabilitación muñeca - Inactiva)
	('HRU0029', '2024-11-15', 'Rehabilitación Muñeca', 20.00, 'I', 'CLI00029'),

	-- CLI00030 - Francisco Reyes Ponce (Entrenamiento CrossFit)
	('HRU0030', '2024-12-21', 'CrossFit WOD', 90.00, 'A', 'CLI00030');


	-- =========================================================================================
	-- INSERCIÓN DE 30 REGISTROS DE PROGRESO (UNO PARA CADA CLIENTE CON DATOS FÍSICOS)
	-- =========================================================================================

	INSERT INTO Administracion.Progreso 
	(ProgresoCodigo, ProgresoFecha, ProgresoDescripcion, ProgresoPeso, ProgresoAltura, ProgresoImc, ProgresoCintura, ProgresoCadera, ProgresoPecho, ProgresoBicep, ProgresoTricep, ProgresoMuslo, ProgresoPantorrilla, ProgresoEstado, ProgresoClienteCodigo)
	VALUES
	-- CLI00001 - María Elena García López (Mantenimiento)
	('PRO0001', '2024-12-15', 'Evaluación mensual - mantiene peso ideal', 62.25, 1.65, 22.86, 68.00, 94.50, 87.50, 26.75, 23.25, 52.25, 34.75, 'A', 'CLI00001'),

	-- CLI00002 - Carlos Alberto Rodríguez Sánchez (Pérdida de peso)
	('PRO0002', '2024-12-10', 'Progreso positivo - pérdida de 2kg en 4 semanas', 83.00, 1.78, 26.20, 86.50, 97.00, 101.00, 35.25, 28.25, 57.50, 37.75, 'A', 'CLI00002'),

	-- CLI00003 - Ana Sofía Martínez Herrera (Ganancia muscular)
	('PRO0003', '2024-12-12', 'Aumento masa muscular tren superior', 56.00, 1.60, 21.88, 64.50, 90.50, 85.50, 24.75, 22.25, 49.00, 32.25, 'A', 'CLI00003'),

	-- CLI00004 - José Luis Fernández Castillo (Inactivo)
	('PRO0004', '2024-11-01', 'Última evaluación antes de pausa', 92.75, 1.75, 30.29, 102.00, 105.50, 108.00, 38.00, 32.00, 62.50, 40.50, 'I', 'CLI00004'),

	-- CLI00005 - Lucía Isabel Torres Vega (Preparación maratón)
	('PRO0005', '2024-12-18', 'Excelente condición cardiovascular', 57.50, 1.68, 20.37, 66.00, 92.00, 85.50, 25.25, 21.75, 49.75, 33.25, 'A', 'CLI00005'),

	-- CLI00006 - Miguel Ángel Ramírez Morales (Ganancia de fuerza)
	('PRO0006', '2024-12-14', 'Incremento notable en masa muscular', 80.25, 1.82, 24.24, 83.00, 96.50, 100.00, 34.00, 27.50, 56.50, 37.25, 'A', 'CLI00006'),

	-- CLI00007 - Carmen Rosa Jiménez Díaz (Mantenimiento)
	('PRO0007', '2024-12-16', 'Recuperación post-embarazo excelente', 53.25, 1.62, 20.30, 62.50, 89.00, 82.50, 24.00, 21.00, 47.50, 31.25, 'A', 'CLI00007'),

	-- CLI00008 - Roberto Carlos Vargas Ruiz (Rehabilitación)
	('PRO0008', '2024-12-13', 'Rehabilitación rodilla en progreso', 87.50, 1.76, 28.24, 93.50, 101.00, 104.50, 36.25, 29.75, 59.50, 39.25, 'A', 'CLI00008'),

	-- CLI00009 - Patricia Mendoza Silva (Inactiva)
	('PRO0009', '2024-11-10', 'Evaluación previa a pausa temporal', 64.00, 1.66, 23.23, 72.00, 98.00, 90.50, 27.50, 24.00, 53.50, 35.50, 'I', 'CLI00009'),

	-- CLI00010 - Fernando José Cruz Paredes (Resistencia)
	('PRO0010', '2024-12-17', 'Mejora significativa en resistencia', 80.75, 1.80, 24.92, 85.00, 98.50, 99.00, 33.75, 27.25, 56.00, 37.25, 'A', 'CLI00010'),

	-- CLI00011 - Gabriela Quispe Mamani (Ganancia muscular piernas)
	('PRO0011', '2024-12-15', 'Desarrollo muscular en tren inferior', 60.00, 1.58, 24.03, 70.00, 94.50, 88.00, 26.25, 22.75, 52.00, 33.50, 'A', 'CLI00011'),

	-- CLI00012 - Andrés Manuel Huamán Ccanto (Rehabilitación)
	('PRO0012', '2024-12-11', 'Recuperación cervical satisfactoria', 75.50, 1.73, 25.22, 83.50, 96.00, 95.50, 32.25, 25.75, 54.25, 35.75, 'A', 'CLI00012'),

	-- CLI00013 - Roxana Flores Chávez (Preparación natación)
	('PRO0013', '2024-12-19', 'Excelente forma física para competencia', 61.25, 1.64, 22.77, 70.00, 95.50, 88.50, 26.75, 23.25, 52.25, 33.75, 'A', 'CLI00013'),

	-- CLI00014 - Javier Eduardo Moreno Gutiérrez (Inactivo)
	('PRO0014', '2024-11-20', 'Última medición antes de pausa', 72.50, 1.77, 23.15, 78.00, 93.00, 94.50, 31.00, 25.00, 53.00, 35.00, 'I', 'CLI00014'),

	-- CLI00015 - Verónica Prado Salinas (Flexibilidad)
	('PRO0015', '2024-12-16', 'Mantiene flexibilidad y tono muscular', 65.75, 1.67, 23.59, 73.50, 100.00, 91.50, 28.25, 24.75, 54.75, 36.25, 'A', 'CLI00015'),

	-- CLI00016 - Oscar Raúl Delgado Rojas (Entrenamiento deportivo)
	('PRO0016', '2024-12-17', 'Preparación óptima para torneo', 70.25, 1.74, 23.19, 76.50, 92.00, 93.50, 30.50, 25.00, 52.50, 35.00, 'A', 'CLI00016'),

	-- CLI00017 - Karina Espinoza Valdez (Definición muscular)
	('PRO0017', '2024-12-14', 'Reducción grasa corporal notable', 56.75, 1.61, 21.91, 66.50, 91.00, 85.00, 24.75, 21.25, 49.25, 32.25, 'A', 'CLI00017'),

	-- CLI00018 - Ricardo Campos Núñez (Rehabilitación)
	('PRO0018', '2024-12-12', 'Rehabilitación clavícula completa', 83.25, 1.79, 25.98, 89.50, 99.50, 103.00, 34.75, 27.75, 57.25, 38.25, 'A', 'CLI00018'),

	-- CLI00019 - Sandra Aguilar Montoya (Inactiva)
	('PRO0019', '2024-11-25', 'Evaluación previa a reactivación', 63.50, 1.63, 23.90, 71.50, 97.50, 90.50, 27.50, 24.00, 53.00, 35.00, 'I', 'CLI00019'),

	-- CLI00020 - Daniel Herrera Carrasco (Pérdida de peso)
	('PRO0020', '2024-12-15', 'Progreso en pérdida de peso', 86.50, 1.81, 26.42, 94.00, 102.00, 104.50, 36.50, 30.00, 60.50, 39.75, 'A', 'CLI00020'),

	-- CLI00021 - Mónica Vásquez Peña (Fuerza general)
	('PRO0021', '2024-12-18', 'Incremento fuerza y resistencia', 55.50, 1.59, 21.97, 64.00, 89.50, 83.50, 25.00, 21.50, 48.50, 32.00, 'A', 'CLI00021'),

	-- CLI00022 - Alejandro Benítez Solano (Mantenimiento)
	('PRO0022', '2024-12-16', 'Mantiene condición física óptima', 77.00, 1.75, 25.14, 83.00, 95.50, 97.00, 32.25, 26.25, 54.75, 36.25, 'A', 'CLI00022'),

	-- CLI00023 - Silvia Ramos Cordero (Preparación running)
	('PRO0023', '2024-12-17', 'Excelente preparación para medio maratón', 60.00, 1.65, 22.04, 67.50, 93.00, 87.00, 26.25, 22.25, 51.25, 33.25, 'A', 'CLI00023'),

	-- CLI00024 - Hugo Alarcón Medina (Inactivo)
	('PRO0024', '2024-11-05', 'Evaluación inicial rehabilitación', 86.50, 1.77, 27.62, 92.50, 101.50, 104.50, 36.00, 29.50, 59.50, 39.00, 'I', 'CLI00024'),

	-- CLI00025 - Elena Cabrera Villanueva (Ganancia muscular)
	('PRO0025', '2024-12-16', 'Desarrollo muscular en glúteos', 57.00, 1.60, 22.27, 66.00, 91.50, 84.50, 25.00, 22.00, 49.75, 32.50, 'A', 'CLI00025'),

	-- CLI00026 - Raúl Navarro Ibáñez (Pérdida de peso)
	('PRO0026', '2024-12-14', 'Reducción peso y mejora condición', 79.25, 1.78, 25.00, 85.50, 97.50, 98.50, 33.25, 26.75, 55.50, 36.75, 'A', 'CLI00026'),

	-- CLI00027 - Tatiana Guerrero Sandoval (Mantenimiento)
	('PRO0027', '2024-12-18', 'Flexibilidad y peso estables', 53.75, 1.63, 20.22, 61.75, 88.00, 82.00, 23.25, 20.25, 47.00, 30.75, 'A', 'CLI00027'),

	-- CLI00028 - Sergio Peña Huanca (Ganancia muscular)
	('PRO0028', '2024-12-15', 'Crecimiento muscular en brazos', 75.00, 1.76, 24.21, 81.00, 95.50, 96.50, 32.25, 26.25, 54.50, 36.00, 'A', 'CLI00028'),

	-- CLI00029 - Yolanda Cortez Arias (Inactiva)
	('PRO0029', '2024-11-10', 'Evaluación previa a rehabilitación', 65.75, 1.66, 23.87, 73.50, 99.00, 91.50, 28.00, 24.50, 54.50, 36.00, 'I', 'CLI00029'),

	-- CLI00030 - Francisco Reyes Ponce (CrossFit)
	('PRO0030', '2024-12-17', 'Preparación óptima para competencia', 71.75, 1.75, 23.43, 78.00, 93.50, 94.50, 31.00, 24.50, 53.25, 35.00, 'A', 'CLI00030');


	-- =========================================================================================
	-- INSERCIÓN DE ROLES
	-- Incluye Recepcionista, Administrador, Entrenador, Gerente y Limpieza
	-- =========================================================================================
	INSERT INTO Administracion.Rol (RolCodigo, RolNombre, RolDescripcion, RolEstado)
	VALUES
	('ROL0001', 'Administrador', 'Gestiona y supervisa todas las operaciones del gimnasio', 'A'),
	('ROL0002', 'Recepcionista', 'Atiende a los clientes, gestiona citas y pagos', 'A'),
	('ROL0003', 'Entrenador', 'Diseña rutinas de ejercicio y supervisa a los clientes', 'A'),
	('ROL0004', 'Gerente', 'Responsable de la dirección general y estrategia del negocio', 'A'),
	('ROL0005', 'Limpieza', 'Mantiene la limpieza y el orden de las instalaciones', 'A');

	-- =========================================================================================
	-- INSERCIÓN DE EMPLEADOS
	-- 10 empleados con una mezcla de roles, incluyendo los especificados
	-- =========================================================================================
	INSERT INTO Administracion.Empleado (EmpleadoCodigo, EmpleadoNombres, EmpleadoApellidoPaterno, EmpleadoApellidoMaterno, EmpleadoTipoDocumento, EmpleadoNumeroDocumento, EmpleadoGenero, EmpleadoFechaNacimiento, EmpleadoTelefono, EmpleadoDireccion, EmpleadoEstado, EmpleadoRolCodigo)
	VALUES
	-- Empleados con roles que tendrán usuario
	('EMP0001', 'Juan', 'Pérez', 'González', 'DNI', '1000000001', 'M', '1980-05-10', '910000001', 'Av. Principal 100', 'A', 'ROL0001'), -- Administrador
	('EMP0002', 'Ana', 'López', 'Martínez', 'DNI', '1000000002', 'F', '1992-03-20', '910000002', 'Calle Falsa 123', 'A', 'ROL0002'),   -- Recepcionista
	('EMP0003', 'Pedro', 'García', 'Sánchez', 'DNI', '1000000003', 'M', '1988-11-15', '910000003', 'Jr. Unión 456', 'A', 'ROL0003'),   -- Entrenador
	('EMP0004', 'Sofía', 'Ramírez', 'Díaz', 'DNI', '1000000004', 'F', '1995-07-01', '910000004', 'Av. Las Flores 789', 'A', 'ROL0002'), -- Recepcionista
	('EMP0005', 'Luis', 'Fernández', 'Ruiz', 'DNI', '1000000005', 'M', '1983-09-25', '910000005', 'Calle Sol 321', 'A', 'ROL0003'),   -- Entrenador
	('EMP0006', 'Laura', 'Torres', 'Vega', 'DNI', '1000000006', 'F', '1990-01-08', '910000006', 'Jr. Luna 654', 'A', 'ROL0001'),     -- Administrador
	('EMP0011', 'admin', 'admin', 'admin', 'DNI', '0000000', 'M', '1990-01-08', '2222222', 'Jr. Luna 654', 'A', 'ROL0001'),     -- Administrador
	-- Empleados con roles que NO tendrán usuario
	('EMP0007', 'Miguel', 'Herrera', 'Castro', 'DNI', '1000000007', 'M', '1975-04-12', '910000007', 'Av. Estrellas 987', 'A', 'ROL0004'), -- Gerente
	('EMP0008', 'Elena', 'Silva', 'Mendoza', 'DNI', '1000000008', 'F', '1987-12-03', '910000008', 'Calle Nubes 147', 'A', 'ROL0005'),   -- Limpieza
	('EMP0009', 'Ricardo', 'Vargas', 'Quispe', 'DNI', '1000000009', 'M', '1998-06-19', '910000009', 'Jr. Montañas 258', 'A', 'ROL0005'), -- Limpieza
	('EMP0010', 'Carla', 'Díaz', 'Paredes', 'DNI', '1000000010', 'F', '1985-02-28', '910000010', 'Av. Ríos 369', 'A', 'ROL0004');    -- Gerente

	-- =========================================================================================
	-- INSERCIÓN DE USUARIOS
	-- Solo para empleados con rol Recepcionista, Administrador o Entrenador
	-- =========================================================================================
	-- Re-insertar usuarios con el procedimiento corregido
	EXEC Administracion.spUsuarioInsertar 'USU0001', 'admin', '0192023a7bbd73250516f069df18b500', 'A', 'EMP00011';
	EXEC Administracion.spUsuarioInsertar 'USU0002', 'recepc_ana', '73a054cc528f91ca1bbdda3589b6a22d', 'A', 'EMP0002';
	EXEC Administracion.spUsuarioInsertar 'USU0003', 'entren_pedro', 'ba1b5d9d26dd50164b5fb53a948e5cdf', 'A', 'EMP0003';
	EXEC Administracion.spUsuarioInsertar 'USU0004', 'recepc_sofia', '8be94dd00b806f02ba760b745f7294eb', 'A', 'EMP0004';
	EXEC Administracion.spUsuarioInsertar 'USU0005', 'entren_luis', '02af9113f12b3d2f63f4f4c65e54c313', 'A', 'EMP0005';
	EXEC Administracion.spUsuarioInsertar 'USU0006', 'admin_laura', '88691bcead13c6914e9fbbc0bc30a0a8', 'A', 'EMP0006';

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA HISTORIALUSUARIO
	-- 5 registros de historial de usuario
	-- =========================================================================================
	INSERT INTO Administracion.HistorialUsuario (HistorialUsuarioFecha, HistorialUsuarioUsuarioCodigo)
	VALUES
	('2024-12-01 08:30:00', 'USU0001'), -- Juan Pérez (Administrador)
	('2024-12-01 09:00:00', 'USU0002'), -- Ana López (Recepcionista)
	('2024-12-02 07:45:00', 'USU0003'), -- Pedro García (Entrenador)
	('2024-12-02 10:15:00', 'USU0004'), -- Sofía Ramírez (Recepcionista)
	('2024-12-03 06:30:00', 'USU0005'); -- Luis Fernández (Entrenador)

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA HISTORIALREGISTROCLIENTE
	-- 10 registros de historial de registro de clientes
	-- =========================================================================================
	INSERT INTO Administracion.HistorialRegistroCliente (HistorialRegistroClienteFecha, HistorialRegistroClienteClienteCodigo, HistorialRegistroClienteUsuarioCodigo)
	VALUES
	('2024-12-01 09:15:00', 'CLI00001', 'USU0002'), -- Cliente María Elena registrado por Recepcionista Ana
	('2024-12-01 10:00:00', 'CLI00003', 'USU0002'), -- Cliente Ana Sofía registrado por Recepcionista Ana
	('2024-12-02 08:00:00', 'CLI00005', 'USU0004'), -- Cliente Lucía Isabel registrado por Recepcionista Sofía
	('2024-12-02 11:30:00', 'CLI00007', 'USU0004'), -- Cliente Carmen Rosa registrado por Recepcionista Sofía
	('2024-12-03 09:45:00', 'CLI00009', 'USU0002'), -- Cliente Patricia registrado por Recepcionista Ana
	('2024-12-04 14:00:00', 'CLI00011', 'USU0004'), -- Cliente Gabriela registrado por Recepcionista Sofía
	('2024-12-05 10:30:00', 'CLI00013', 'USU0002'), -- Cliente Roxana registrado por Recepcionista Ana
	('2024-12-06 16:10:00', 'CLI00015', 'USU0004'), -- Cliente Verónica registrado por Recepcionista Sofía
	('2024-12-07 08:50:00', 'CLI00017', 'USU0002'), -- Cliente Karina registrado por Recepcionista Ana
	('2024-12-08 12:20:00', 'CLI00019', 'USU0004'); -- Cliente Sandra registrado por Recepcionista Sofía






	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA OPERACION.PLANES
	-- 20 planes para ContratoPlan y 5 planes genéricos para Membresía
	-- =========================================================================================
	INSERT INTO Operacion.Planes (PlanesCodigo, PlanesNombre, PlanesPrecioBase, PlanesDuracion, PlanesDescripcion, PlanesEstado)
	VALUES
	-- Planes para ContratoPlan (20)
	('PLA0001', 'Plan Bronce Mensual', 30.00, '1 Mes', 'Acceso básico al gimnasio por un mes', 'A'),
	('PLA0002', 'Plan Plata Trimestral', 80.00, '3 Meses', 'Acceso estándar al gimnasio por tres meses', 'A'),
	('PLA0003', 'Plan Oro Semestral', 150.00, '6 Meses', 'Acceso premium al gimnasio por seis meses', 'A'),
	('PLA0004', 'Plan Platino Anual', 280.00, '1 Año', 'Acceso ilimitado al gimnasio por un año', 'A'),
	('PLA0005', 'Plan Flex 10 Sesiones', 45.00, '10 Sesiones', 'Paquete de 10 sesiones de gimnasio', 'A'),
	('PLA0006', 'Plan Cardio Express', 25.00, '1 Mes', 'Acceso solo a área de cardio', 'A'),
	('PLA0007', 'Plan Fuerza Total', 35.00, '1 Mes', 'Acceso solo a área de pesas', 'A'),
	('PLA0008', 'Plan Yoga & Pilates', 40.00, '1 Mes', 'Clases ilimitadas de yoga y pilates', 'A'),
	('PLA0009', 'Plan Familiar Trimestral', 200.00, '3 Meses', 'Plan para 2 adultos y 2 niños', 'A'),
	('PLA0010', 'Plan Estudiante Mensual', 20.00, '1 Mes', 'Descuento especial para estudiantes', 'A'),
	('PLA0011', 'Plan Senior Anual', 200.00, '1 Año', 'Plan especial para adultos mayores', 'A'),
	('PLA0012', 'Plan Personalizado 1 mes', 100.00, '1 Mes', 'Entrenamiento personalizado con entrenador', 'A'),
	('PLA0013', 'Plan Recuperación Lesiones', 60.00, '1 Mes', 'Sesiones de rehabilitación y fisioterapia', 'A'),
	('PLA0014', 'Plan Nutrición y Fitness', 70.00, '1 Mes', 'Asesoría nutricional y plan de ejercicios', 'A'),
	('PLA0015', 'Plan Cross Training', 50.00, '1 Mes', 'Acceso a clases de cross training', 'A'),
	('PLA0016', 'Plan Express Semanal', 15.00, '1 Semana', 'Acceso completo por una semana', 'A'),
	('PLA0017', 'Plan Grupal Mensual', 40.00, '1 Mes', 'Clases grupales ilimitadas', 'A'),
	('PLA0018', 'Plan Vacaciones 2 Semanas', 25.00, '2 Semanas', 'Acceso temporal para visitantes', 'A'),
	('PLA0019', 'Plan Empresa Anual', 500.00, '1 Año', 'Paquete corporativo para empleados', 'A'),
	('PLA0020', 'Plan Desafío 90 Días', 120.00, '3 Meses', 'Plan intensivo para transformación corporal', 'A'),
	-- Planes genéricos para Membresía (5)
	('PLA0021', 'Membresía Básica', 25.00, 'Mensual', 'Membresía con acceso a instalaciones básicas', 'A'),
	('PLA0022', 'Membresía Plus', 40.00, 'Mensual', 'Membresía con acceso a clases y piscina', 'A'),
	('PLA0023', 'Membresía VIP', 60.00, 'Mensual', 'Membresía con acceso total y beneficios exclusivos', 'A'),
	('PLA0024', 'Membresía Anual Estándar', 250.00, 'Anual', 'Membresía anual con acceso estándar', 'A'),
	('PLA0025', 'Membresía Familiar Anual', 450.00, 'Anual', 'Membresía anual para toda la familia', 'A');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA OPERACION.MEMBRESIA
	-- 10 membresías para 10 clientes, asociadas a los planes genéricos y empleados
	-- Se han asignado empleados con rol 'Entrenador' (EMP0003, EMP0005)
	-- =========================================================================================
	INSERT INTO Operacion.Membresia (MembresiaCodigo, MembresiaPrecioFinal, MembresiaEstado, MembresiaPlanesCodigo, MembresiaEmpleadoCodigo)
	VALUES
	('MEM0001', 25.00, 'A', 'PLA0021', 'EMP0003'), -- Asignado a Entrenador Pedro
	('MEM0002', 40.00, 'A', 'PLA0022', 'EMP0005'), -- Asignado a Entrenador Luis
	('MEM0003', 60.00, 'A', 'PLA0023', 'EMP0003'), -- Asignado a Entrenador Pedro
	('MEM0004', 250.00, 'A', 'PLA0024', 'EMP0005'), -- Asignado a Entrenador Luis
	('MEM0005', 25.00, 'A', 'PLA0021', 'EMP0003'), -- Asignado a Entrenador Pedro
	('MEM0006', 40.00, 'A', 'PLA0022', 'EMP0005'), -- Asignado a Entrenador Luis
	('MEM0007', 60.00, 'A', 'PLA0023', 'EMP0003'), -- Asignado a Entrenador Pedro
	('MEM0008', 250.00, 'A', 'PLA0024', 'EMP0005'), -- Asignado a Entrenador Luis
	('MEM0009', 450.00, 'A', 'PLA0025', 'EMP0003'), -- Asignado a Entrenador Pedro
	('MEM0010', 25.00, 'A', 'PLA0021', 'EMP0005'); -- Asignado a Entrenador Luis

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA OPERACION.CONTRATO
	-- 2 contratos: uno para planes y otro para membresías
	-- =========================================================================================
	INSERT INTO Operacion.Contrato (ContratoCodigo, ContratoDescripcion, ContratoTipo, ContratoEstado)
	VALUES
	('CON0001', 'Contrato para Planes de Entrenamiento', 'P', 'A'),
	('CON0002', 'Contrato para Membresías de Gimnasio', 'M', 'A');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA OPERACION.CONTRATOPLAN
	-- 20 contratos plan para 20 clientes y 20 planes
	-- =========================================================================================
	INSERT INTO Operacion.ContratoPlan (ContratoPlanCodigo, ContratoPlanEstado, ContratoPlanContratoCodigo, ContratoPlanPlanesCodigo, ContratoPlanClienteCodigo)
	VALUES
	('CPL0001', 'A', 'CON0001', 'PLA0001', 'CLI00001'),
	('CPL0002', 'A', 'CON0001', 'PLA0002', 'CLI00002'),
	('CPL0003', 'A', 'CON0001', 'PLA0003', 'CLI00003'),
	('CPL0004', 'A', 'CON0001', 'PLA0004', 'CLI00004'),
	('CPL0005', 'A', 'CON0001', 'PLA0005', 'CLI00005'),
	('CPL0006', 'A', 'CON0001', 'PLA0006', 'CLI00006'),
	('CPL0007', 'A', 'CON0001', 'PLA0007', 'CLI00007'),
	('CPL0008', 'A', 'CON0001', 'PLA0008', 'CLI00008'),
	('CPL0009', 'A', 'CON0001', 'PLA0009', 'CLI00009'),
	('CPL0010', 'A', 'CON0001', 'PLA0010', 'CLI00010'),
	('CPL0011', 'A', 'CON0001', 'PLA0011', 'CLI00011'),
	('CPL0012', 'A', 'CON0001', 'PLA0012', 'CLI00012'),
	('CPL0013', 'A', 'CON0001', 'PLA0013', 'CLI00013'),
	('CPL0014', 'A', 'CON0001', 'PLA0014', 'CLI00014'),
	('CPL0015', 'A', 'CON0001', 'PLA0015', 'CLI00015'),
	('CPL0016', 'A', 'CON0001', 'PLA0016', 'CLI00016'),
	('CPL0017', 'A', 'CON0001', 'PLA0017', 'CLI00017'),
	('CPL0018', 'A', 'CON0001', 'PLA0018', 'CLI00018'),
	('CPL0019', 'A', 'CON0001', 'PLA0019', 'CLI00019'),
	('CPL0020', 'A', 'CON0001', 'PLA0020', 'CLI00020');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA OPERACION.CONTRATOMEMBRESIA
	-- 10 contratos membresía para 10 clientes y 10 membresías
	-- =========================================================================================
	INSERT INTO Operacion.ContratoMembresia (ContratoMembresiaCodigo, ContratoMembresiaEstado, ContratoMembresiaContratoCodigo, ContratoMembresiaMembresiaCodigo, ContratoMembresiaClienteCodigo)
	VALUES
	('CME0001', 'A', 'CON0002', 'MEM0001', 'CLI00021'),
	('CME0002', 'A', 'CON0002', 'MEM0002', 'CLI00022'),
	('CME0003', 'A', 'CON0002', 'MEM0003', 'CLI00023'),
	('CME0004', 'A', 'CON0002', 'MEM0004', 'CLI00024'),
	('CME0005', 'A', 'CON0002', 'MEM0005', 'CLI00025'),
	('CME0006', 'A', 'CON0002', 'MEM0006', 'CLI00026'),
	('CME0007', 'A', 'CON0002', 'MEM0007', 'CLI00027'),
	('CME0008', 'A', 'CON0002', 'MEM0008', 'CLI00028'),
	('CME0009', 'A', 'CON0002', 'MEM0009', 'CLI00029'),
	('CME0010', 'A', 'CON0002', 'MEM0010', 'CLI00030');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA FINANZA.METODOPAGO
	-- 4 métodos de pago
	-- =========================================================================================
	INSERT INTO Finanza.MetodoPago (MetodoPagoCodigo, MetodoPagoNombre, MetodoPagoEstado)
	VALUES
	('MPA0001', 'Efectivo', 'A'),
	('MPA0002', 'Tarjeta de Crédito', 'A'),
	('MPA0003', 'Tarjeta de Débito', 'A'),
	('MPA0004', 'Transferencia Bancaria', 'A');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA FINANZA.PAGOCONTRATOPLAN
	-- 20 pagos para los contratos de plan
	-- =========================================================================================
	INSERT INTO Finanza.PagoContratoPlan (PagoContratoPlanCodigo, PagoContratoPlanFecha, PagoContratoPlanMonto, PagoContratoPlanEstado, PagoContratoPlanContratoPlanCodigo, PagocontratoPlanMetodoPagoCodigo)
	VALUES
	('PCP0001', '2024-12-01', 30.00, 'A', 'CPL0001', 'MPA0001'),
	('PCP0002', '2024-12-02', 80.00, 'A', 'CPL0002', 'MPA0002'),
	('PCP0003', '2024-12-03', 150.00, 'A', 'CPL0003', 'MPA0003'),
	('PCP0004', '2024-12-04', 280.00, 'A', 'CPL0004', 'MPA0004'),
	('PCP0005', '2024-12-05', 45.00, 'A', 'CPL0005', 'MPA0001'),
	('PCP0006', '2024-12-06', 25.00, 'A', 'CPL0006', 'MPA0002'),
	('PCP0007', '2024-12-07', 35.00, 'A', 'CPL0007', 'MPA0003'),
	('PCP0008', '2024-12-08', 40.00, 'A', 'CPL0008', 'MPA0004'),
	('PCP0009', '2024-12-09', 200.00, 'A', 'CPL0009', 'MPA0001'),
	('PCP0010', '2024-12-10', 20.00, 'A', 'CPL0010', 'MPA0002'),
	('PCP0011', '2024-12-11', 200.00, 'A', 'CPL0011', 'MPA0003'),
	('PCP0012', '2024-12-12', 100.00, 'A', 'CPL0012', 'MPA0004'),
	('PCP0013', '2024-12-13', 60.00, 'A', 'CPL0013', 'MPA0001'),
	('PCP0014', '2024-12-14', 70.00, 'A', 'CPL0014', 'MPA0002'),
	('PCP0015', '2024-12-15', 50.00, 'A', 'CPL0015', 'MPA0003'),
	('PCP0016', '2024-12-16', 15.00, 'A', 'CPL0016', 'MPA0004'),
	('PCP0017', '2024-12-17', 40.00, 'A', 'CPL0017', 'MPA0001'),
	('PCP0018', '2024-12-18', 25.00, 'A', 'CPL0018', 'MPA0002'),
	('PCP0019', '2024-12-19', 500.00, 'A', 'CPL0019', 'MPA0003'),
	('PCP0020', '2024-12-20', 120.00, 'A', 'CPL0020', 'MPA0004');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA FINANZA.PAGOCONTRATOMEMBRESIA
	-- 10 pagos para los contratos de membresía
	-- =========================================================================================
	INSERT INTO Finanza.PagoContratoMembresia (PagoContratoMembresiaCodigo, PagoContratoMembresiaFecha, PagoContratoMembresiaMonto, PagoContratoMembresiaEstado, PagoContratoMembresiaContratoMembresiaCodigo, PagoContratoMembresiaMetodoPagoCodigo)
	VALUES
	('PCM0001', '2024-12-01', 25.00, 'A', 'CME0001', 'MPA0001'),
	('PCM0002', '2024-12-02', 40.00, 'A', 'CME0002', 'MPA0002'),
	('PCM0003', '2024-12-03', 60.00, 'A', 'CME0003', 'MPA0003'),
	('PCM0004', '2024-12-04', 250.00, 'A', 'CME0004', 'MPA0004'),
	('PCM0005', '2024-12-05', 25.00, 'A', 'CME0005', 'MPA0001'),
	('PCM0006', '2024-12-06', 40.00, 'A', 'CME0006', 'MPA0002'),
	('PCM0007', '2024-12-07', 60.00, 'A', 'CME0007', 'MPA0003'),
	('PCM0008', '2024-12-08', 250.00, 'A', 'CME0008', 'MPA0004'),
	('PCM0009', '2024-12-09', 450.00, 'A', 'CME0009', 'MPA0001'),
	('PCM0010', '2024-12-10', 25.00, 'A', 'CME0010', 'MPA0002');

	-- =========================================================================================
	-- INSERCIÓN DE DATOS PARA LA TABLA OPERACION.ASISTENCIA
	-- 30 registros de asistencia para cada cliente
	-- =========================================================================================
	INSERT INTO Operacion.Asistencia (AsistenciaFecha, AsistenciaClienteCodigo)
	VALUES
	('2024-05-28', 'CLI00001'),
	('2024-05-28', 'CLI00002'),
	('2024-05-29', 'CLI00003'),
	('2024-05-29', 'CLI00004'),
	('2024-05-30', 'CLI00005'),
	('2024-05-30', 'CLI00006'),
	('2024-05-31', 'CLI00007'),
	('2024-05-31', 'CLI00008'),
	('2024-06-01', 'CLI00009'),
	('2024-06-01', 'CLI00010'),
	('2024-05-28', 'CLI00011'),
	('2024-05-28', 'CLI00012'),
	('2024-05-29', 'CLI00013'),
	('2024-05-29', 'CLI00014'),
	('2024-05-30', 'CLI00015'),
	('2024-05-30', 'CLI00016'),
	('2024-05-31', 'CLI00017'),
	('2024-05-31', 'CLI00018'),
	('2024-06-01', 'CLI00019'),
	('2024-06-01', 'CLI00020'),
	('2024-05-28', 'CLI00021'),
	('2024-05-28', 'CLI00022'),
	('2024-05-29', 'CLI00023'),
	('2024-05-29', 'CLI00024'),
	('2024-05-30', 'CLI00025'),
	('2024-05-30', 'CLI00026'),
	('2024-05-31', 'CLI00027'),
	('2024-05-31', 'CLI00028'),
	('2024-06-01', 'CLI00029'),
	('2024-06-01', 'CLI00030');


	-- =========================================================================================
	-- INSERCIÓN DE INTERFACES DEL SISTEMA DE GIMNASIO
	-- =========================================================================================

	-- Interfaces identificadas del código VB.NET Principal
	INSERT INTO Administracion.Interfaz (InterfazCodigo, InterfazNombre, InterfazEstado) VALUES
	('INT0001', 'frmAcercaNosotros', 'A'),
	('INT0002', 'frmRegistrarCliente', 'A'),
	('INT0003', 'frmGestionarDatosFisicos', 'A'),
	('INT0004', 'frmRegistrarLesiones', 'A'),
	('INT0005', 'frmTipoObjetivo', 'A'),
	('INT0006', 'frmObjetivoCliente', 'A'),
	('INT0007', 'frmProgresoCliente', 'A'),
	('INT0008', 'frmHistorialRutina', 'A'),
	('INT0009', 'frmHistorialRegistroCliente', 'A'),
	('INT0010', 'frmGestionarPlanes', 'A'),
	('INT0011', 'frmCrearMembresia', 'A'),
	('INT0012', 'frmGestionarContratos', 'A'),
	('INT0013', 'frmContratoPlan', 'A'),
	('INT0014', 'frmContratoMembresia', 'A'),
	('INT0015', 'frmRegistroAsistencia', 'A'),
	('INT0016', 'frmMetodoPago', 'A'),
	('INT0017', 'frmPagoContratoPlan', 'A'),
	('INT0018', 'frmPagoContratoMembresia', 'A'),
	('INT0019', 'frmHistorialPago', 'A'),
	('INT0020', 'frmGestionarRoles', 'A'),
	('INT0021', 'frmRegistrarEmpleado', 'A'),
	('INT0022', 'frmCrearUsuario', 'A'),
	('INT0023', 'frmHistorialUsuarios', 'A');

	