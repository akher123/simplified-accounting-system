
CREATE   FUNCTION accounting.fn_amount_in_words (@Amount DECIMAL(18, 2))
RETURNS NVARCHAR(500)
AS
BEGIN
    DECLARE @n BIGINT = CAST(FLOOR(ABS(ISNULL(@Amount, 0))) AS BIGINT);
    DECLARE @p INT = CAST(ROUND((ABS(ISNULL(@Amount, 0)) - @n) * 100, 0) AS INT);
    DECLARE @words NVARCHAR(500) = N'';
    DECLARE @ones TABLE (n INT PRIMARY KEY, w NVARCHAR(20));
    INSERT INTO @ones VALUES
        (0, N''), (1, N'One'), (2, N'Two'), (3, N'Three'), (4, N'Four'), (5, N'Five'), (6, N'Six'), (7, N'Seven'), (8, N'Eight'), (9, N'Nine'),
        (10, N'Ten'), (11, N'Eleven'), (12, N'Twelve'), (13, N'Thirteen'), (14, N'Fourteen'), (15, N'Fifteen'), (16, N'Sixteen'),
        (17, N'Seventeen'), (18, N'Eighteen'), (19, N'Nineteen');
    DECLARE @tens TABLE (n INT PRIMARY KEY, w NVARCHAR(20));
    INSERT INTO @tens VALUES (2, N'Twenty'), (3, N'Thirty'), (4, N'Forty'), (5, N'Fifty'), (6, N'Sixty'), (7, N'Seventy'), (8, N'Eighty'), (9, N'Ninety');

    DECLARE @chunk INT, @scale NVARCHAR(20), @part NVARCHAR(100);
    DECLARE @i INT = 0;
    IF @n = 0 SET @words = N'Zero';
    WHILE @n > 0
    BEGIN
        SET @chunk = @n % 1000;
        SET @n = @n / 1000;
        SET @part = N'';
        IF @chunk >= 100
            SET @part = (SELECT w FROM @ones WHERE n = @chunk / 100) + N' Hundred';
        SET @chunk = @chunk % 100;
        IF @chunk >= 20
            SET @part = LTRIM(@part + N' ' + (SELECT w FROM @tens WHERE n = @chunk / 10) + N' ' + (SELECT w FROM @ones WHERE n = @chunk % 10));
        ELSE IF @chunk > 0
            SET @part = LTRIM(@part + N' ' + (SELECT w FROM @ones WHERE n = @chunk));
        IF @part <> N''
        BEGIN
            SET @scale = CASE @i WHEN 1 THEN N' Thousand' WHEN 2 THEN N' Million' WHEN 3 THEN N' Billion' ELSE N'' END;
            SET @words = LTRIM(@part + @scale + N' ' + @words);
        END;
        SET @i += 1;
    END;
    SET @words = LTRIM(@words) + N' Taka';
    IF @p > 0 SET @words = @words + N' and ' + CAST(@p AS NVARCHAR(10)) + N' Paisa';
    RETURN @words + N' Only';
END;