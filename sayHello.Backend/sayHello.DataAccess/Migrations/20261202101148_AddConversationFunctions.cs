using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sayHello.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddConversationFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.Sql(@"
            CREATE FUNCTION dbo.GetConversationDetails (@UserId INT)
            RETURNS TABLE
            AS
            RETURN
            (
                SELECT
                    t.PartnerId          AS ChatPartnerId,
                    p.Username           AS ChatPartnerName,
                    p.ProfilePictureUrl  AS ChatPartnerImage,
                    (SELECT COUNT(*) FROM dbo.Messages u
                    WHERE u.SenderId = t.PartnerId AND u.ReceiverId = @UserId
                        AND u.GroupId IS NULL AND u.ReadStatus <> 'Read') AS UnReadMessagesCount,
                    t.Content            AS LastMessage,
                    t.ReadStatus         AS LastMessageStatus,
                    p.Bio                AS Bio,
                    CAST(0 AS INT)       AS IsReceiver,
                    t.SendDT             AS LastMessageTime,
                    p.LastLogin          AS LastLoginForReceiver
                FROM (
                    SELECT
                        CASE WHEN m.SenderId = @UserId THEN m.ReceiverId ELSE m.SenderId END AS PartnerId,
                        m.SenderId, m.Content, m.ReadStatus, m.SendDT,
                        ROW_NUMBER() OVER (
                            PARTITION BY CASE WHEN m.SenderId = @UserId THEN m.ReceiverId ELSE m.SenderId END
                            ORDER BY m.SendDT DESC, m.MessageId DESC) AS rn
                    FROM dbo.Messages m
                    WHERE m.GroupId IS NULL AND m.ReceiverId IS NOT NULL
                    AND (m.SenderId = @UserId OR m.ReceiverId = @UserId)
                ) t
                INNER JOIN dbo.Users p ON p.UserId = t.PartnerId
                WHERE t.rn = 1 AND t.SenderId = @UserId
            );");

                migrationBuilder.Sql(@"
            CREATE FUNCTION dbo.GetReceivedConversationDetails (@UserId INT)
            RETURNS TABLE
            AS
            RETURN
            (
                SELECT
                    t.PartnerId          AS ChatPartnerId,
                    p.Username           AS ChatPartnerName,
                    p.ProfilePictureUrl  AS ChatPartnerImage,
                    (SELECT COUNT(*) FROM dbo.Messages u
                    WHERE u.SenderId = t.PartnerId AND u.ReceiverId = @UserId
                        AND u.GroupId IS NULL AND u.ReadStatus <> 'Read') AS UnReadMessagesCount,
                    t.Content            AS LastMessage,
                    t.ReadStatus         AS LastMessageStatus,
                    p.Bio                AS Bio,
                    CAST(1 AS INT)       AS IsReceiver,
                    t.SendDT             AS LastMessageTime,
                    p.LastLogin          AS LastLoginForReceiver
                FROM (
                    SELECT
                        CASE WHEN m.SenderId = @UserId THEN m.ReceiverId ELSE m.SenderId END AS PartnerId,
                        m.SenderId, m.Content, m.ReadStatus, m.SendDT,
                        ROW_NUMBER() OVER (
                            PARTITION BY CASE WHEN m.SenderId = @UserId THEN m.ReceiverId ELSE m.SenderId END
                            ORDER BY m.SendDT DESC, m.MessageId DESC) AS rn
                    FROM dbo.Messages m
                    WHERE m.GroupId IS NULL AND m.ReceiverId IS NOT NULL
                    AND (m.SenderId = @UserId OR m.ReceiverId = @UserId)
                ) t
                INNER JOIN dbo.Users p ON p.UserId = t.PartnerId
                WHERE t.rn = 1 AND t.SenderId <> @UserId
            );");
            }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.GetConversationDetails;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.GetReceivedConversationDetails;");
        }
    }
}
