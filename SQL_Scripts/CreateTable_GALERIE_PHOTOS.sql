-- ======================================================
-- SCRIPT CREATION TABLE GALERIE_PHOTOS
-- ======================================================
-- Ce script crée la table pour stocker les photos de galerie
-- Exécutez ce script dans SQL Server Management Studio
-- ======================================================

-- Vérifier si la table existe
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'GALERIE_PHOTOS')
BEGIN
    -- Créer la table GALERIE_PHOTOS
    CREATE TABLE [dbo].[GALERIE_PHOTOS]
    (
        [ID_PHOTO] INT PRIMARY KEY IDENTITY(1,1),
        [IDSERVSITE] INT NOT NULL,
        [CHEMIN_PHOTO] NVARCHAR(MAX) NOT NULL,
        [ORDRE] INT NOT NULL DEFAULT 1,
        [DATE_UPLOAD] DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [FK_GALERIE_PHOTOS_SERVICESITE] 
            FOREIGN KEY ([IDSERVSITE]) 
            REFERENCES [SERVICESITE] ([IDSERVSITE]) 
            ON DELETE CASCADE
    )

    -- Créer un index sur IDSERVSITE pour les performances
    CREATE INDEX [IX_GALERIE_PHOTOS_IDSERVSITE] 
        ON [dbo].[GALERIE_PHOTOS] ([IDSERVSITE])

    PRINT 'Table GALERIE_PHOTOS créée avec succès!'
END
ELSE
BEGIN
    PRINT 'La table GALERIE_PHOTOS existe déjà.'
END

-- ======================================================
-- Vérification : Afficher le schéma de la table
-- ======================================================
SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'GALERIE_PHOTOS'
