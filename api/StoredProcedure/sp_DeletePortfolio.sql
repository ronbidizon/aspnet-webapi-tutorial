DELIMITER //

CREATE PROCEDURE sp_DeletePortfolio(
    IN p_AppUserId VARCHAR(255),
    IN p_StockId INT
)
BEGIN
    DELETE FROM Portfolios
    WHERE AppUserId = p_AppUserId AND StockId = p_StockId;

    SELECT ROW_COUNT() AS AffectedRows;
END //

DELIMITER ;