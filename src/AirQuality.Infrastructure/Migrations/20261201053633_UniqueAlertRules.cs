using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AirQuality.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UniqueAlertRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ux_alert_rules_city_pollutant_threshold",
                table: "alert_rules",
                columns: new[] { "city_id", "pollutant", "threshold" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_alert_rules_city_pollutant_threshold",
                table: "alert_rules");
        }
    }
}
