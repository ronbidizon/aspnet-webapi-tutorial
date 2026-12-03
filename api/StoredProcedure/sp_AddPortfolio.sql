DELIMITER //

CREATE PROCEDURE sp_AddPortfolio(
    IN p_AppUserId VARCHAR(255),
    IN p_StockId INT
)
BEGIN
    INSERT INTO Portfolios (AppUserId, StockId)
    VALUES (p_AppUserId, p_StockId);

    SELECT
        AppUserId,
        StockId
    FROM Portfolios
    WHERE AppUserId = p_AppUserId AND StockId = p_StockId
    LIMIT 1;
END //

DELIMITER ;