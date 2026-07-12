using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace A3melEhh.Migrations
{
    /// <inheritdoc />
    public partial class MakeEventOptionalInTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_to_be_done_Events_EventID",
                table: "task_to_be_done");

            migrationBuilder.AlterColumn<int>(
                name: "EventID",
                table: "task_to_be_done",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_task_to_be_done_Events_EventID",
                table: "task_to_be_done",
                column: "EventID",
                principalTable: "Events",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_to_be_done_Events_EventID",
                table: "task_to_be_done");

            migrationBuilder.AlterColumn<int>(
                name: "EventID",
                table: "task_to_be_done",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_task_to_be_done_Events_EventID",
                table: "task_to_be_done",
                column: "EventID",
                principalTable: "Events",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
