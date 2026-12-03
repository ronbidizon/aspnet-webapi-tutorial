DELIMITER //

CREATE PROCEDURE sp_UpdateStock(
    IN p_Id INT,
    IN p_Symbol VARCHAR(100),
    IN p_CompanyName VARCHAR(255),
    IN p_Purchase DECIMAL(18,2),
    IN p_LastDiv DECIMAL(18,2),
    IN p_Industry VARCHAR(100),
    IN p_MarketCap INT
)
BEGIN
    UPDATE Stocks
    SET
        Symbol = p_Symbol,
        CompanyName = p_CompanyName,
        Purchase = p_Purchase,
        LastDiv = p_LastDiv,
        Industry = p_Industry,
        MarketCap = p_MarketCap
    WHERE Id = p_Id;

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