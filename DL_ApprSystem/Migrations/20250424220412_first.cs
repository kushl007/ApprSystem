using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DL_ApprSystem.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Assessments",
                columns: table => new
                {
                    AssessmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssmtDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assessments", x => x.AssessmentID);
                });

            migrationBuilder.CreateTable(
                name: "Competencies",
                columns: table => new
                {
                    CID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competencies", x => x.CID);
                });

            migrationBuilder.CreateTable(
                name: "RoleDetails",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleDetails", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "CaseStudySolutions",
                columns: table => new
                {
                    CSID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseStudy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssessmentID = table.Column<int>(type: "int", nullable: false),
                    Soln1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comp1 = table.Column<int>(type: "int", nullable: true),
                    Soln2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comp2 = table.Column<int>(type: "int", nullable: true),
                    Soln3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comp3 = table.Column<int>(type: "int", nullable: true),
                    Soln4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comp4 = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsReviewed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseStudySolutions", x => x.CSID);
                    table.ForeignKey(
                        name: "FK_CaseStudySolutions_Assessments_AssessmentID",
                        column: x => x.AssessmentID,
                        principalTable: "Assessments",
                        principalColumn: "AssessmentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseStudySolutions_Competencies_Comp1",
                        column: x => x.Comp1,
                        principalTable: "Competencies",
                        principalColumn: "CID");
                    table.ForeignKey(
                        name: "FK_CaseStudySolutions_Competencies_Comp2",
                        column: x => x.Comp2,
                        principalTable: "Competencies",
                        principalColumn: "CID");
                    table.ForeignKey(
                        name: "FK_CaseStudySolutions_Competencies_Comp3",
                        column: x => x.Comp3,
                        principalTable: "Competencies",
                        principalColumn: "CID");
                    table.ForeignKey(
                        name: "FK_CaseStudySolutions_Competencies_Comp4",
                        column: x => x.Comp4,
                        principalTable: "Competencies",
                        principalColumn: "CID");
                });

            migrationBuilder.CreateTable(
                name: "UserDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PasswordChangeDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UserDetails_RoleDetails_RoleID",
                        column: x => x.RoleID,
                        principalTable: "RoleDetails",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudySolutions_AssessmentID",
                table: "CaseStudySolutions",
                column: "AssessmentID");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudySolutions_Comp1",
                table: "CaseStudySolutions",
                column: "Comp1");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudySolutions_Comp2",
                table: "CaseStudySolutions",
                column: "Comp2");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudySolutions_Comp3",
                table: "CaseStudySolutions",
                column: "Comp3");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudySolutions_Comp4",
                table: "CaseStudySolutions",
                column: "Comp4");

            migrationBuilder.CreateIndex(
                name: "IX_UserDetails_RoleID",
                table: "UserDetails",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaseStudySolutions");

            migrationBuilder.DropTable(
                name: "UserDetails");

            migrationBuilder.DropTable(
                name: "Assessments");

            migrationBuilder.DropTable(
                name: "Competencies");

            migrationBuilder.DropTable(
                name: "RoleDetails");
        }
    }
}
