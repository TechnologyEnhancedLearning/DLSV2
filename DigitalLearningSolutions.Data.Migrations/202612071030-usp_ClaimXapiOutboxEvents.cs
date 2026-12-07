namespace DigitalLearningSolutions.Data.Migrations
{
    using FluentMigrator;
    [Migration(202612071030)]
    public class ClaimXapiOutboxEvents : Migration
    {
        public override void Up()
        {
            Execute.Sql(Properties.Resources.TD_8183_usp_ClaimXapiOutboxEvents_UP);
        }
        public override void Down()
        {
            Execute.Sql("DROP PROCEDURE IF EXISTS [dbo].[usp_ClaimXapiOutboxEvents]");
        }
    }
}
