CREATE OR ALTER PROCEDURE dbo.usp_ClaimXapiOutboxEvents
    @BatchSize INT = 100,
    @ClaimTimeoutMinutes INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BatchSize <= 0 OR @BatchSize > 1000
        THROW 50001, 'BatchSize must be between 1 and 1000.', 1;

    IF @ClaimTimeoutMinutes <= 0
        THROW 50002, 'ClaimTimeoutMinutes must be greater than zero.', 1;

    DECLARE @Now DATETIME2(3) = SYSUTCDATETIME();

    ;WITH EventsToClaim AS
    (
        SELECT TOP (@BatchSize)
            *
        FROM dbo.XapiOutbox WITH
        (
            UPDLOCK,
            READPAST,
            ROWLOCK
        )
        WHERE
            Status = 'Pending'
            OR
            (
                Status = 'Publishing'
                AND
                (
                    ClaimedForPublishingDate IS NULL
                    OR ClaimedForPublishingDate <=
                        DATEADD(MINUTE, -@ClaimTimeoutMinutes, @Now)
                )
            )
        ORDER BY ID
    )
    UPDATE EventsToClaim
    SET
        Status = 'Publishing',
        ClaimedForPublishingDate = @Now

    OUTPUT
        inserted.ID,
        inserted.EventKey,
        inserted.EventType,
        inserted.EventVersion,
        inserted.SourceTable,
        inserted.SourceRecordID,
        inserted.EventDate,
        inserted.StatementID,
        inserted.Status,
        inserted.CreatedDate,
        inserted.ClaimedForPublishingDate;
END;
GO

CREATE NONCLUSTERED INDEX IX_XapiOutbox_Status_ClaimedDate_ID
ON dbo.XapiOutbox
(
    Status,
    ClaimedForPublishingDate,
    ID
);
GO