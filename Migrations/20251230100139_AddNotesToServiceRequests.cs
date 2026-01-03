using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarManagmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddNotesToServiceRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bills_ServiceRequests_ServiceRequestRequestId",
                table: "Bills");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AspNetUsers_UserId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_ServiceRequests_ServiceRequestRequestId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_AspNetUsers_UserId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Cars_CarId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_ServiceTypes_ServiceTypeId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffAssignments_AspNetUsers_StaffId",
                table: "StaffAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffAssignments_ServiceRequests_ServiceRequestRequestId",
                table: "StaffAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StaffAssignments_ServiceRequestRequestId",
                table: "StaffAssignments");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_ServiceRequestRequestId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Bills_ServiceRequestRequestId",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "ServiceRequestRequestId",
                table: "StaffAssignments");

            migrationBuilder.DropColumn(
                name: "ServiceRequestRequestId",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "ServiceRequestRequestId",
                table: "Bills");

            migrationBuilder.RenameColumn(
                name: "StaffAssignmentId",
                table: "StaffAssignments",
                newName: "AssignmentId");

            migrationBuilder.AlterColumn<int>(
                name: "StaffId",
                table: "StaffAssignments",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "ServiceRequests",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Cars",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.StaffId);
                    table.ForeignKey(
                        name: "FK_Staff_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StaffAssignments_RequestId",
                table: "StaffAssignments",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_RequestId",
                table: "Feedbacks",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Bills_RequestId",
                table: "Bills",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_UserId",
                table: "Staff",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bills_ServiceRequests_RequestId",
                table: "Bills",
                column: "RequestId",
                principalTable: "ServiceRequests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AspNetUsers_UserId",
                table: "Cars",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_ServiceRequests_RequestId",
                table: "Feedbacks",
                column: "RequestId",
                principalTable: "ServiceRequests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_AspNetUsers_UserId",
                table: "ServiceRequests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Cars_CarId",
                table: "ServiceRequests",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "CarId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_ServiceTypes_ServiceTypeId",
                table: "ServiceRequests",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "ServiceTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffAssignments_ServiceRequests_RequestId",
                table: "StaffAssignments",
                column: "RequestId",
                principalTable: "ServiceRequests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffAssignments_Staff_StaffId",
                table: "StaffAssignments",
                column: "StaffId",
                principalTable: "Staff",
                principalColumn: "StaffId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bills_ServiceRequests_RequestId",
                table: "Bills");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_AspNetUsers_UserId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_ServiceRequests_RequestId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_AspNetUsers_UserId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Cars_CarId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_ServiceTypes_ServiceTypeId",
                table: "ServiceRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffAssignments_ServiceRequests_RequestId",
                table: "StaffAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffAssignments_Staff_StaffId",
                table: "StaffAssignments");

            migrationBuilder.DropTable(
                name: "Staff");

            migrationBuilder.DropIndex(
                name: "IX_StaffAssignments_RequestId",
                table: "StaffAssignments");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_RequestId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Bills_RequestId",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ServiceRequests");

            migrationBuilder.RenameColumn(
                name: "AssignmentId",
                table: "StaffAssignments",
                newName: "StaffAssignmentId");

            migrationBuilder.AlterColumn<string>(
                name: "StaffId",
                table: "StaffAssignments",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ServiceRequestRequestId",
                table: "StaffAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "ServiceRequests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceRequestRequestId",
                table: "Feedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Cars",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceRequestRequestId",
                table: "Bills",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StaffAssignments_ServiceRequestRequestId",
                table: "StaffAssignments",
                column: "ServiceRequestRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_ServiceRequestRequestId",
                table: "Feedbacks",
                column: "ServiceRequestRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Bills_ServiceRequestRequestId",
                table: "Bills",
                column: "ServiceRequestRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bills_ServiceRequests_ServiceRequestRequestId",
                table: "Bills",
                column: "ServiceRequestRequestId",
                principalTable: "ServiceRequests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_AspNetUsers_UserId",
                table: "Cars",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_ServiceRequests_ServiceRequestRequestId",
                table: "Feedbacks",
                column: "ServiceRequestRequestId",
                principalTable: "ServiceRequests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_AspNetUsers_UserId",
                table: "ServiceRequests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Cars_CarId",
                table: "ServiceRequests",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "CarId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_ServiceTypes_ServiceTypeId",
                table: "ServiceRequests",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "ServiceTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffAssignments_AspNetUsers_StaffId",
                table: "StaffAssignments",
                column: "StaffId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffAssignments_ServiceRequests_ServiceRequestRequestId",
                table: "StaffAssignments",
                column: "ServiceRequestRequestId",
                principalTable: "ServiceRequests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
