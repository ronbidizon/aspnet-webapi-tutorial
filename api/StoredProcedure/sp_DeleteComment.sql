DELIMITER //

CREATE PROCEDURE sp_DeleteComment(IN p_Id INT)
BEGIN
    DELETE FROM Comments
    WHERE Id = p_Id;

    SELECT ROW_COUNT() AS AffectedRows;
END //

DELIMITER ;