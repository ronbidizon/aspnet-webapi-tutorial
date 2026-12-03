DELIMITER //

CREATE PROCEDURE sp_GetCommentById(IN p_Id INT)
BEGIN
    SELECT
        Id,
        Title,
        Content,
        CreatedOn,
        StockId,
        AppUserId
    FROM Comments
    WHERE Id = p_Id
    LIMIT 1;
END //

DELIMITER ;