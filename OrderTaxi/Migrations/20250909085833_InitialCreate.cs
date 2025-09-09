using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OrderTaxi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    role_id = table.Column<int>(type: "integer", nullable: false),
                    role_name = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.role_id);
                });

            migrationBuilder.CreateTable(
                name: "service",
                columns: table => new
                {
                    service_id = table.Column<int>(type: "integer", nullable: false),
                    service_name = table.Column<string>(type: "character varying", nullable: true),
                    price_per_minute = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("service_pkey", x => x.service_id);
                });

            migrationBuilder.CreateTable(
                name: "client",
                columns: table => new
                {
                    client_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fio = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    birthday = table.Column<DateOnly>(type: "date", nullable: true),
                    address = table.Column<string>(type: "character varying", nullable: true),
                    email = table.Column<string>(type: "character varying", nullable: true),
                    password = table.Column<string>(type: "character varying", nullable: true),
                    role = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("client_pkey", x => x.client_id);
                    table.ForeignKey(
                        name: "client_role_fkey",
                        column: x => x.role,
                        principalTable: "roles",
                        principalColumn: "role_id");
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    role = table.Column<int>(type: "integer", nullable: false),
                    fio = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    login = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    last_enter = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    enter_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    photo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employees_pkey", x => x.id);
                    table.ForeignKey(
                        name: "employees_role_id_fkey",
                        column: x => x.role,
                        principalTable: "roles",
                        principalColumn: "role_id");
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    order_id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('order_order_id_seq'::regclass)"),
                    order_code = table.Column<string>(type: "character varying", nullable: true),
                    date = table.Column<DateOnly>(type: "date", nullable: true),
                    time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    client_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("order_pkey", x => x.order_id);
                    table.ForeignKey(
                        name: "order_client_id_fkey",
                        column: x => x.client_id,
                        principalTable: "client",
                        principalColumn: "client_id");
                });

            migrationBuilder.CreateTable(
                name: "order_services",
                columns: table => new
                {
                    order_id = table.Column<int>(type: "integer", nullable: false),
                    service_id = table.Column<int>(type: "integer", nullable: false),
                    rent_time = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("order_services_pkey", x => new { x.order_id, x.service_id });
                    table.ForeignKey(
                        name: "order_services_order_id_fkey",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "order_id");
                    table.ForeignKey(
                        name: "order_services_service_id_fkey",
                        column: x => x.service_id,
                        principalTable: "service",
                        principalColumn: "service_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_client_role",
                table: "client",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "employees_login_key",
                table: "employees",
                column: "login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_role",
                table: "employees",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "IX_order_services_service_id",
                table: "order_services",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_client_id",
                table: "orders",
                column: "client_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "order_services");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "service");

            migrationBuilder.DropTable(
                name: "client");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
