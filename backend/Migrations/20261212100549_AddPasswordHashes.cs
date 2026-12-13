using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordHashes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 1L,
                column: "password_hash",
                value: "AQAAAAIAAYagAAAAEDiCTxfEYrCAHRvd/pK6G0ABmRF1fuORfborDFscb3ohof/gp+4CFHstz7Xecd5e7Q==");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 2L,
                column: "password_hash",
                value: "AQAAAAIAAYagAAAAEJbRcl8w4FMY+xvsBjpsVgp8SamvpXVbfO7iGG3UjQ8AmmT+GFyicKKMQ3dmniNDVw==");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 3L,
                column: "password_hash",
                value: "AQAAAAIAAYagAAAAENHdJMkkhp3pJNiHrHQFPKMshvDD9c4Y5FjoFrNTQcniBnFNN74grkzKPdwdALJfGA==");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 4L,
                column: "password_hash",
                value: "AQAAAAIAAYagAAAAEFcPCMAZlkMkfSS6L7WYtfGF1/5seVaC+LHqpcAx57fVybJnAY75xluo+Nm0adIvdQ==");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 5L,
                column: "password_hash",
                value: "AQAAAAIAAYagAAAAEJrBDQTOp+Xhw3z+gS9CbUxqF/+J9eQTgN2RZCzWsflT/+kx4Vh/ioxu+8cGEWGDyg==");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 6L,
                column: "password_hash",
                value: "AQAAAAIAAYagAAAAEE91WIhm+vjMC4dH9JdZc+L4NAAYglvpdsG7z+BDgg+QBlN4Lk8Rwr8fAaS7jigPlQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 1L,
                column: "password_hash",
                value: "$2b$12$DEMO_HASH_EMPLOYEE_000000000000000000000000000000000000");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 2L,
                column: "password_hash",
                value: "$2b$12$DEMO_HASH_ADMIN_ONE_00000000000000000000000000000000000");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 3L,
                column: "password_hash",
                value: "$2b$12$DEMO_HASH_ADMIN_TWO_00000000000000000000000000000000000");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 4L,
                column: "password_hash",
                value: "$2b$12$DEMO_HASH_HEAD_0000000000000000000000000000000000000000");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 5L,
                column: "password_hash",
                value: "$2b$12$DEMO_HASH_ADMIN_THREE_0000000000000000000000000000000000");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 6L,
                column: "password_hash",
                value: "$2b$12$DEMO_HASH_EMPLOYEE_TWO_0000000000000000000000000000000000");
        }
    }
}
