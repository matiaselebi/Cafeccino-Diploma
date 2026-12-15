-- Cambios de la version 2.0 (el mismo bloque que aplica el instalador al final de Cafeccino_2.0.sql).
-- El programa lo ejecuta al arrancar solo si a la base le falta algo de la 2.0. Cada parte se puede ejecutar mas de una vez.
-- ===================== Version 2.0 =====================
-- Se aplica siempre (instalacion nueva y reinstalacion). Cada parte se puede ejecutar mas de una vez.
GO
-- ---- Bitacora de cambios de productos (T06.3 y T06.4) ----
IF COL_LENGTH('Producto', 'Activo_389ME') IS NULL
    ALTER TABLE Producto ADD Activo_389ME bit NOT NULL CONSTRAINT DF_Producto_Activo DEFAULT 1
GO

IF OBJECT_ID('Producto_C') IS NULL
    CREATE TABLE Producto_C (
        IdProductoC_389ME int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Producto_C PRIMARY KEY,
        CodProducto_389ME int NOT NULL CONSTRAINT FK_Producto_C_Producto REFERENCES Producto (CodProducto_389ME),
        Fecha_389ME date NOT NULL,
        Hora_389ME time(0) NOT NULL,
        Nombre_389ME nvarchar(50) NOT NULL,
        Titulo_389ME nvarchar(100) NOT NULL,
        Precio_389ME decimal(10, 2) NOT NULL,
        Stock_389ME int NOT NULL,
        Activo_389ME bit NOT NULL,
        Act_389ME bit NOT NULL,
        DVH_389ME int NULL
    )
GO

-- Los productos que ya existian arrancan con su version actual
INSERT INTO Producto_C (CodProducto_389ME, Fecha_389ME, Hora_389ME, Nombre_389ME, Titulo_389ME, Precio_389ME, Stock_389ME, Activo_389ME, Act_389ME)
SELECT p.CodProducto_389ME, CAST(GETDATE() AS date), CAST(GETDATE() AS time(0)), p.Nombre_389ME, p.Titulo_389ME, p.Precio_389ME, p.Stock_389ME, p.Activo_389ME, 1
FROM Producto p
WHERE NOT EXISTS (SELECT 1 FROM Producto_C c WHERE c.CodProducto_389ME = p.CodProducto_389ME)
GO

CREATE OR ALTER TRIGGER TR_Producto_Cambios ON Producto
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Al activar una version anterior el programa avisa con SESSION_CONTEXT:
    -- solo cambia la marca Act de una version que ya existe, no se guarda una nueva.
    IF CAST(SESSION_CONTEXT(N'Operacion') AS varchar(50)) = 'Activacion' RETURN;

    -- Productos nuevos o con algun dato cambiado. El cambio del digito verificador no cuenta.
    DECLARE @cambiados TABLE (CodProducto_389ME int PRIMARY KEY);
    INSERT INTO @cambiados
    SELECT i.CodProducto_389ME
    FROM inserted i
    LEFT JOIN deleted d ON d.CodProducto_389ME = i.CodProducto_389ME
    WHERE d.CodProducto_389ME IS NULL
       OR d.Nombre_389ME <> i.Nombre_389ME OR d.Titulo_389ME <> i.Titulo_389ME
       OR d.Precio_389ME <> i.Precio_389ME OR d.Stock_389ME <> i.Stock_389ME
       OR d.Activo_389ME <> i.Activo_389ME;

    -- La version que era la actual deja de serlo
    UPDATE Producto_C SET Act_389ME = 0
    WHERE Act_389ME = 1 AND CodProducto_389ME IN (SELECT CodProducto_389ME FROM @cambiados);

    INSERT INTO Producto_C (CodProducto_389ME, Fecha_389ME, Hora_389ME, Nombre_389ME, Titulo_389ME, Precio_389ME, Stock_389ME, Activo_389ME, Act_389ME)
    SELECT i.CodProducto_389ME, CAST(GETDATE() AS date), CAST(GETDATE() AS time(0)),
           i.Nombre_389ME, i.Titulo_389ME, i.Precio_389ME, i.Stock_389ME, i.Activo_389ME, 1
    FROM inserted i
    INNER JOIN @cambiados c ON c.CodProducto_389ME = i.CodProducto_389ME;
END
GO

-- Traducciones (espanol = 2, ingles = 1) del menu Maestros y de la pantalla Bitacora de cambios
DECLARE @textos TABLE (Formulario varchar(100), Control varchar(100), Es nvarchar(200), En nvarchar(200));
INSERT INTO @textos VALUES
    ('frmInicio', 'maestrosToolStripMenuItem', N'Maestros', N'Masters'),
    ('frmAuditoriaCambios', 'lblCodigo_389ME', N'Cod. Prod.', N'Product code'),
    ('frmAuditoriaCambios', 'lblNombre_389ME', N'Nombre', N'Name'),
    ('frmAuditoriaCambios', 'btnAplicar_389ME', N'Aplicar', N'Apply'),
    ('frmAuditoriaCambios', 'btnActivar_389ME', N'Activar', N'Activate'),
    ('frmAuditoriaCambios', 'btnSalir_389ME', N'Salir', N'Exit'),
    ('frmAuditoriaCambios', 'lblFechaInicio_389ME', N'Fecha Ini.', N'Start date'),
    ('frmAuditoriaCambios', 'lblFechaFin_389ME', N'Fecha Fin', N'End date'),
    ('frmAuditoriaCambios', 'btnLimpiar_389ME', N'Limpiar', N'Clear'),
    ('Grillas', 'IdProductoC', N'Versión', N'Version'),
    ('Grillas', 'Hora', N'Hora', N'Time'),
    ('Grillas', 'Activo', N'Activo', N'Active'),
    ('Grillas', 'Act', N'Act', N'Current');

INSERT INTO ControlIdioma (Formulario, NombreControl, TextoOriginal)
SELECT t.Formulario, t.Control, t.Es FROM @textos t
WHERE NOT EXISTS (SELECT 1 FROM ControlIdioma c WHERE c.Formulario = t.Formulario AND c.NombreControl = t.Control);

INSERT INTO Traduccion (IdIdioma, IdControl, Texto)
SELECT i.IdIdioma, c.IdControl, CASE i.IdIdioma WHEN 2 THEN t.Es ELSE t.En END
FROM @textos t
INNER JOIN ControlIdioma c ON c.Formulario = t.Formulario AND c.NombreControl = t.Control
CROSS JOIN (SELECT 1 AS IdIdioma UNION ALL SELECT 2) i
WHERE NOT EXISTS (SELECT 1 FROM Traduccion x WHERE x.IdControl = c.IdControl AND x.IdIdioma = i.IdIdioma);
GO

-- ---- Reporte inteligente: permiso del menu y traducciones ----
IF NOT EXISTS (SELECT 1 FROM Permiso WHERE Nombre = 'reporteInteligenteToolStripMenuItem')
    INSERT INTO Permiso (Nombre, EsPerfil, EsFamilia) VALUES ('reporteInteligenteToolStripMenuItem', 0, 0)

INSERT INTO Permiso_Permiso (CodPadre, CodHijo)
SELECT padre.CodPermiso, hijo.CodPermiso
FROM Permiso padre, Permiso hijo
WHERE padre.Nombre = 'administrador' AND hijo.Nombre = 'reporteInteligenteToolStripMenuItem'
  AND NOT EXISTS (SELECT 1 FROM Permiso_Permiso pp WHERE pp.CodPadre = padre.CodPermiso AND pp.CodHijo = hijo.CodPermiso)
GO

-- Traducciones (espanol = 2, ingles = 1)
DECLARE @textos TABLE (Formulario varchar(100), Control varchar(100), Es nvarchar(200), En nvarchar(200));
INSERT INTO @textos VALUES
    ('frmInicio', 'reporteInteligenteToolStripMenuItem', N'Reporte inteligente', N'Smart report'),
    ('frmReporteInteligente', 'frmReporteInteligente', N'Reporte inteligente', N'Smart report'),
    ('frmReporteInteligente', 'lblTipo_389ME', N'Tipo de reporte:', N'Report type:'),
    ('frmReporteInteligente', 'btnGenerar_389ME', N'Generar reporte', N'Generate report');

INSERT INTO ControlIdioma (Formulario, NombreControl, TextoOriginal)
SELECT t.Formulario, t.Control, t.Es FROM @textos t
WHERE NOT EXISTS (SELECT 1 FROM ControlIdioma c WHERE c.Formulario = t.Formulario AND c.NombreControl = t.Control);

INSERT INTO Traduccion (IdIdioma, IdControl, Texto)
SELECT i.IdIdioma, c.IdControl, CASE i.IdIdioma WHEN 2 THEN t.Es ELSE t.En END
FROM @textos t
INNER JOIN ControlIdioma c ON c.Formulario = t.Formulario AND c.NombreControl = t.Control
CROSS JOIN (SELECT 1 AS IdIdioma UNION ALL SELECT 2) i
WHERE NOT EXISTS (SELECT 1 FROM Traduccion x WHERE x.IdControl = c.IdControl AND x.IdIdioma = i.IdIdioma);
GO

-- Los digitos verificadores de las tablas que cambiaron se recalculan solos la primera vez que arranca el programa
-- (si una tabla no tiene su DVV guardado, el sistema calcula sus digitos por primera vez)
DELETE FROM DigitoVerificador WHERE Tabla IN ('Producto', 'Producto_C', 'Permiso', 'Permiso_Permiso', 'ControlIdioma', 'Traduccion')
GO
