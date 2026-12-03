DELIMITER //

CREATE PROCEDURE sp_GetAllStocks()
BEGIN
    SELECT
        Id,
        Symbol,
        CompanyName,
        Purchase,
        LastDiv,
        Industry,
        MarketCap
    FROM Stocks
    ORDER BY Id ASC;
END //

DELIMITER ;