DELIMITER //

CREATE PROCEDURE sp_CreateComment(
    IN p_Title VARCHAR(255),
    IN p_Content TEXT,
    IN p_StockId INT,
    IN p_AppUserId VARCHAR(255)
)
BEGIN
    INSERT INTO Comments (Title, Content, CreatedOn, StockId, AppUserId)
    VALUES (p_Title, p_Content, NOW(6), p_StockId, p_AppUserId);

    SELECT
        Id,
        Title,
        Content,
        CreatedOn,
        StockId,
        AppUserId
    FROM Comments
    WHERE Id = LAST_INSERT_ID();
END //

DELIMITER ;