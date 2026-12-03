USE Chinook;
GO

-- Lista de países para el filtro
CREATE OR ALTER PROCEDURE dbo.usp_Pais_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT BillingCountry AS Nombre
    FROM dbo.Invoice
    ORDER BY BillingCountry;
END
GO

-- Facturas por rango de fechas y país (opcional)
CREATE OR ALTER PROCEDURE dbo.usp_Factura_ObtenerPorFecha
    @Desde DATE,
    @Hasta DATE,
    @Pais  NVARCHAR(40) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT i.InvoiceId                         AS FacturaId,
           c.FirstName + N' ' + c.LastName     AS Cliente,
           i.BillingCountry                    AS Pais,
           i.InvoiceDate                       AS Fecha,
           i.Total
    FROM dbo.Invoice i
    INNER JOIN dbo.Customer c ON c.CustomerId = i.CustomerId
    WHERE i.InvoiceDate >= @Desde
      AND i.InvoiceDate <  DATEADD(DAY, 1, @Hasta)
      AND (@Pais IS NULL OR i.BillingCountry = @Pais)
    ORDER BY i.InvoiceDate, i.InvoiceId;
END
GO