DELIMITER //

CREATE PROCEDURE sp_GetUserPortfolio(IN p_AppUserId VARCHAR(255))
BEGIN
    SELECT
        s.Id,
        s.Symbol,
        s.CompanyName,
        s.Purchase,
        s.LastDiv,
        s.Industry,
        s.MarketCap
    FROM Portfolios p
    INNER JOIN Stocks s ON p.StockId = s.Id
    WHERE p.AppUserId = p_AppUserId;
END //

DELIMITER ;