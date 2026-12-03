DELIMITER //

CREATE PROCEDURE sp_GetAllComments()
BEGIN
    SELECT
        Id,
        Title,
        Content,
        CreatedOn,
        StockId,
        AppUserId
    FROM Comments
    ORDER BY Id DESC;
END //

DELIMITER ;