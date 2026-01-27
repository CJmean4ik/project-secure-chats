using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chat.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class reupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileMessage_Messages_MessageId",
                table: "FileMessage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FileMessage",
                table: "FileMessage");

            migrationBuilder.RenameTable(
                name: "FileMessage",
                newName: "FileMessages");

            migrationBuilder.RenameIndex(
                name: "IX_FileMessage_MessageId",
                table: "FileMessages",
                newName: "IX_FileMessages_MessageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FileMessages",
                table: "FileMessages",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FileMessages_Messages_MessageId",
                table: "FileMessages",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileMessages_Messages_MessageId",
                table: "FileMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FileMessages",
                table: "FileMessages");

            migrationBuilder.RenameTable(
                name: "FileMessages",
                newName: "FileMessage");

            migrationBuilder.RenameIndex(
                name: "IX_FileMessages_MessageId",
                table: "FileMessage",
                newName: "IX_FileMessage_MessageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FileMessage",
                table: "FileMessage",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FileMessage_Messages_MessageId",
                table: "FileMessage",
                column: "MessageId",
                principalTable: "Messages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
