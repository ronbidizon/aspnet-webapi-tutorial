DELIMITER //

CREATE PROCEDURE sp_GetStocksFiltered(
    IN p_Symbol VARCHAR(100),
    IN p_CompanyName VARCHAR(255),
    IN p_SortBy VARCHAR(50),
    IN p_IsDescending BOOLEAN,
    IN p_Skip INT,
    IN p_Take INT
)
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
    WHERE (p_Symbol IS NULL OR p_Symbol = '' OR Symbol LIKE CONCAT('%', p_Symbol, '%'))
      AND (p_CompanyName IS NULL OR p_CompanyName = '' OR CompanyName LIKE CONCAT('%', p_CompanyName, '%'))
    ORDER BY
        CASE WHEN LOWER(IFNULL(p_SortBy, '')) = 'symbol' AND p_IsDescending = 1 THEN Symbol END DESC,
        CASE WHEN LOWER(IFNULL(p_SortBy, '')) = 'symbol' AND p_IsDescending = 0 THEN Symbol END ASC,
        Id ASC
    LIMIT p_Take OFFSET p_Skip;
END //

DELIMITER ;