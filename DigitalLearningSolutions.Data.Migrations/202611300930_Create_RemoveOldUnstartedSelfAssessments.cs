using FluentMigrator;
using System;

namespace DigitalLearningSolutions.Data.Migrations
{
    [Migration(202611300930)]
    public class Create_RemoveOldUnstartedSelfAssessments : Migration
    {
        public override void Up()
        {
            Execute.Sql(Properties.Resources.TD_7969_CreateSP_RemoveOldUnstartedSelfAssessments_Up);
        }
        public override void Down()
        {
            Execute.Sql(@"DROP PROCEDURE [dbo].[RemoveOldUnstartedSelfAssessments]");
        }
    }
}
