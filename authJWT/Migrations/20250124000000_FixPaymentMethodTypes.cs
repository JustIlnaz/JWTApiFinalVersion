using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace authJWT.Migrations
{
    /// <inheritdoc />
    public partial class FixPaymentMethodTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Изменяем тип CardNumber с int на nvarchar(19)
            migrationBuilder.AlterColumn<string>(
                name: "CardNumber",
                table: "PaymentMethods",
                type: "nvarchar(19)",
                maxLength: 19,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 19);

            // Изменяем тип CodeCVC с int на nvarchar(4)
            migrationBuilder.AlterColumn<string>(
                name: "CodeCVC",
                table: "PaymentMethods",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Откат изменений
            migrationBuilder.AlterColumn<int>(
                name: "CardNumber",
                table: "PaymentMethods",
                type: "int",
                maxLength: 19,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(19)",
                oldMaxLength: 19);

            migrationBuilder.AlterColumn<int>(
                name: "CodeCVC",
                table: "PaymentMethods",
                type: "int",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4)",
                oldMaxLength: 4);
        }
    }
}

