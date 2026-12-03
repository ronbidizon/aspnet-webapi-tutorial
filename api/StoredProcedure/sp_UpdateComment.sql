DELIMITER //

CREATE PROCEDURE sp_UpdateComment(
    IN p_Id INT,
    IN p_Title VARCHAR(255),
    IN p_Content TEXT
)
BEGIN
    UPDATE Comments
    SET
        Title = p_Title,
        Content = p_Content
    WHERE Id = p_Id;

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