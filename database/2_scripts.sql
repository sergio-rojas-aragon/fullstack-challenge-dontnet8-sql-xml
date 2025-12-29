/****** Object:  UserDefinedTableType [dbo].[TipoActualizacionComuna]  ******/
CREATE TYPE [dbo].[TipoActualizacionComuna] AS TABLE(
	[idComuna] [int] NOT NULL,
	[idRegion] [int] NOT NULL,
	[Comuna] [nvarchar](128) NOT NULL,
	[InformacionAdicional] [xml] NOT NULL
)


/****** Object:  StoredProcedure [dbo].[SP_GetComuna] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create PROCEDURE [dbo].[SP_GetComuna]
    @idRegion int,
    @idComuna int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        idComuna,
        IdRegion,
        Comuna,
        InformacionAdicional
    FROM 
        [dbo].[Comuna]
    where idRegion = @idRegion and idComuna = @idComuna
    ORDER BY 
        Comuna;
END
GO

/****** Object:  StoredProcedure [dbo].[SP_GetComunasByRegion] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GetComunasByRegion]
    @idRegion int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        idComuna,
        IdRegion,
        Comuna,
        InformacionAdicional
    FROM 
        [dbo].[Comuna]
    where idRegion = @idRegion
    ORDER BY 
        Comuna;
END
GO

/****** Object:  StoredProcedure [dbo].[SP_GetRegion] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create PROCEDURE [dbo].[SP_GetRegion]
    @idRegion int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        idRegion, 
        Region
    FROM 
        [dbo].[Region]
    where idRegion = @idRegion
    ORDER BY 
        Region;
END
GO

/****** Object:  StoredProcedure [dbo].[SP_ListarRegiones]  ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ListarRegiones]
AS
BEGIN
    -- Evita que se muestre el conteo de filas afectadas.
    SET NOCOUNT ON;

    -- Selecciona todos los campos de la tabla Region.
    SELECT 
        idRegion, 
        Region
    FROM 
        [dbo].[Region]
    ORDER BY 
        Region;
END
GO

/****** Object:  StoredProcedure [dbo].[SP_MERGEComuna] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_MERGEComuna]
	@DatosComuna dbo.TipoActualizacionComuna READONLY
as
begin
	set nocount on;

	MERGE dbo.Comuna as T
	USING @DatosComuna as S
	on (T.idComuna = S.IdComuna)

	WHEN MATCHED THEN
		Update set
			T.idRegion = S.idRegion,
			T.Comuna = S.Comuna,
			T.InformacionAdicional = S.InformacionAdicional

	WHEN NOT MATCHED BY TARGET THEN
		Insert ( idRegion, Comuna, InformacionAdicional )
			values(
				S.idRegion,
				S.Comuna,
				S.InformacionAdicional
			)

	OUTPUT $action;
end
	
GO
