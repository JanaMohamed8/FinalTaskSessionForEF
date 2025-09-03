using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalTaskSessionForEF.Migrations
{
    /// <inheritdoc />
    public partial class AddEachschedulelinksaCourseInstructorandClassroomRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClassroomId",
                table: "CourseSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "CourseSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InstructorId",
                table: "CourseSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CourseSchedules_ClassroomId",
                table: "CourseSchedules",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSchedules_CourseId",
                table: "CourseSchedules",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSchedules_InstructorId",
                table: "CourseSchedules",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseSchedules_Classrooms_ClassroomId",
                table: "CourseSchedules",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "ClassroomId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseSchedules_Courses_CourseId",
                table: "CourseSchedules",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseSchedules_Instructors_InstructorId",
                table: "CourseSchedules",
                column: "InstructorId",
                principalTable: "Instructors",
                principalColumn: "InstructorId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseSchedules_Classrooms_ClassroomId",
                table: "CourseSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseSchedules_Courses_CourseId",
                table: "CourseSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseSchedules_Instructors_InstructorId",
                table: "CourseSchedules");

            migrationBuilder.DropIndex(
                name: "IX_CourseSchedules_ClassroomId",
                table: "CourseSchedules");

            migrationBuilder.DropIndex(
                name: "IX_CourseSchedules_CourseId",
                table: "CourseSchedules");

            migrationBuilder.DropIndex(
                name: "IX_CourseSchedules_InstructorId",
                table: "CourseSchedules");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                table: "CourseSchedules");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "CourseSchedules");

            migrationBuilder.DropColumn(
                name: "InstructorId",
                table: "CourseSchedules");
        }
    }
}
