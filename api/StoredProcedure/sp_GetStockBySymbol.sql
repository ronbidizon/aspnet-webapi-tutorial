DELIMITER //

CREATE PROCEDURE sp_GetStockBySymbol(IN p_Symbol VARCHAR(100))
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
    WHERE LOWER(Symbol) = LOWER(p_Symbol)
    LIMIT 1;
END //

DELIMITER ;