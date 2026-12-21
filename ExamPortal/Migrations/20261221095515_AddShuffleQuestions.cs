using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddShuffleQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShuffleQuestions",
                table: "Exams",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShuffleQuestions",
                table: "Exams");
        }
    }
}
