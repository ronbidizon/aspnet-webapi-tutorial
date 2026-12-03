DELIMITER //

CREATE PROCEDURE sp_GetStockById(IN p_Id INT)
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
    WHERE Id = p_Id
    LIMIT 1;
END //

DELIMITER ;