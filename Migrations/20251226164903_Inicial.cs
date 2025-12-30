using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helluz.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alumnos",
                columns: table => new
                {
                    IdAlumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Carnet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    Celular = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NroEmergencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumnos", x => x.IdAlumno);
                });

            migrationBuilder.CreateTable(
                name: "Disciplinas",
                columns: table => new
                {
                    IdDisciplina = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreDisciplina = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disciplinas", x => x.IdDisciplina);
                });

            migrationBuilder.CreateTable(
                name: "Membresias",
                columns: table => new
                {
                    IdMembresia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Costo = table.Column<float>(type: "real", nullable: false),
                    DiasPorSemana = table.Column<int>(type: "int", nullable: false),
                    Duracion = table.Column<int>(type: "int", nullable: false),
                    UnidadTiempo = table.Column<int>(type: "int", nullable: false),
                    FechaActivo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaInactivo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EsPromocion = table.Column<bool>(type: "bit", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Membresias", x => x.IdMembresia);
                });

            migrationBuilder.CreateTable(
                name: "Sucursales",
                columns: table => new
                {
                    IdAlumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Departamento = table.Column<int>(type: "int", nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpRed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mascara = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sucursales", x => x.IdAlumno);
                });

            migrationBuilder.CreateTable(
                name: "TokenQrs",
                columns: table => new
                {
                    IdToken = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaGeneracion = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TokenQrs", x => x.IdToken);
                });

            migrationBuilder.CreateTable(
                name: "AsistenciaAlumnos",
                columns: table => new
                {
                    IdAsistenciaAlumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Hora = table.Column<TimeOnly>(type: "time", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    IdAlumno = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsistenciaAlumnos", x => x.IdAsistenciaAlumno);
                    table.ForeignKey(
                        name: "FK_AsistenciaAlumnos_Alumnos_IdAlumno",
                        column: x => x.IdAlumno,
                        principalTable: "Alumnos",
                        principalColumn: "IdAlumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    IdSucursal = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Sucursales_IdSucursal",
                        column: x => x.IdSucursal,
                        principalTable: "Sucursales",
                        principalColumn: "IdAlumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Instructors",
                columns: table => new
                {
                    IdInstructor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Carnet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Celular = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructors", x => x.IdInstructor);
                    table.ForeignKey(
                        name: "FK_Instructors_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Horarios",
                columns: table => new
                {
                    IdHorario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    Lunes = table.Column<bool>(type: "bit", nullable: false),
                    IdDisciplinaLunes = table.Column<int>(type: "int", nullable: true),
                    Martes = table.Column<bool>(type: "bit", nullable: false),
                    IdDisciplinaMartes = table.Column<int>(type: "int", nullable: true),
                    Miercoles = table.Column<bool>(type: "bit", nullable: false),
                    IdDisciplinaMiercoles = table.Column<int>(type: "int", nullable: true),
                    Jueves = table.Column<bool>(type: "bit", nullable: false),
                    IdDisciplinaJueves = table.Column<int>(type: "int", nullable: true),
                    Viernes = table.Column<bool>(type: "bit", nullable: false),
                    IdDisciplinaViernes = table.Column<int>(type: "int", nullable: true),
                    IdInstructor = table.Column<int>(type: "int", nullable: true),
                    IdSucursal = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios", x => x.IdHorario);
                    table.ForeignKey(
                        name: "FK_Horarios_Disciplinas_IdDisciplinaJueves",
                        column: x => x.IdDisciplinaJueves,
                        principalTable: "Disciplinas",
                        principalColumn: "IdDisciplina");
                    table.ForeignKey(
                        name: "FK_Horarios_Disciplinas_IdDisciplinaLunes",
                        column: x => x.IdDisciplinaLunes,
                        principalTable: "Disciplinas",
                        principalColumn: "IdDisciplina");
                    table.ForeignKey(
                        name: "FK_Horarios_Disciplinas_IdDisciplinaMartes",
                        column: x => x.IdDisciplinaMartes,
                        principalTable: "Disciplinas",
                        principalColumn: "IdDisciplina");
                    table.ForeignKey(
                        name: "FK_Horarios_Disciplinas_IdDisciplinaMiercoles",
                        column: x => x.IdDisciplinaMiercoles,
                        principalTable: "Disciplinas",
                        principalColumn: "IdDisciplina");
                    table.ForeignKey(
                        name: "FK_Horarios_Disciplinas_IdDisciplinaViernes",
                        column: x => x.IdDisciplinaViernes,
                        principalTable: "Disciplinas",
                        principalColumn: "IdDisciplina");
                    table.ForeignKey(
                        name: "FK_Horarios_Instructors_IdInstructor",
                        column: x => x.IdInstructor,
                        principalTable: "Instructors",
                        principalColumn: "IdInstructor");
                    table.ForeignKey(
                        name: "FK_Horarios_Sucursales_IdSucursal",
                        column: x => x.IdSucursal,
                        principalTable: "Sucursales",
                        principalColumn: "IdAlumno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsistenciaInstructor",
                columns: table => new
                {
                    IdAsistenciaInstructor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Hora = table.Column<TimeOnly>(type: "time", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    IdInstructor = table.Column<int>(type: "int", nullable: false),
                    HorarioIdHorario = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsistenciaInstructor", x => x.IdAsistenciaInstructor);
                    table.ForeignKey(
                        name: "FK_AsistenciaInstructor_Horarios_HorarioIdHorario",
                        column: x => x.HorarioIdHorario,
                        principalTable: "Horarios",
                        principalColumn: "IdHorario");
                    table.ForeignKey(
                        name: "FK_AsistenciaInstructor_Instructors_IdInstructor",
                        column: x => x.IdInstructor,
                        principalTable: "Instructors",
                        principalColumn: "IdInstructor",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Inscripcions",
                columns: table => new
                {
                    IdInscripcion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: false),
                    MetodoPago = table.Column<int>(type: "int", nullable: false),
                    NroPermisos = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    IdAlumno = table.Column<int>(type: "int", nullable: false),
                    IdMembresia = table.Column<int>(type: "int", nullable: false),
                    IdHorario = table.Column<int>(type: "int", nullable: false),
                    ControlDias = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscripcions", x => x.IdInscripcion);
                    table.ForeignKey(
                        name: "FK_Inscripcions_Alumnos_IdAlumno",
                        column: x => x.IdAlumno,
                        principalTable: "Alumnos",
                        principalColumn: "IdAlumno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscripcions_Horarios_IdHorario",
                        column: x => x.IdHorario,
                        principalTable: "Horarios",
                        principalColumn: "IdHorario",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscripcions_Membresias_IdMembresia",
                        column: x => x.IdMembresia,
                        principalTable: "Membresias",
                        principalColumn: "IdMembresia",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciaAlumnos_IdAlumno",
                table: "AsistenciaAlumnos",
                column: "IdAlumno");

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciaInstructor_HorarioIdHorario",
                table: "AsistenciaInstructor",
                column: "HorarioIdHorario");

            migrationBuilder.CreateIndex(
                name: "IX_AsistenciaInstructor_IdInstructor",
                table: "AsistenciaInstructor",
                column: "IdInstructor");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdDisciplinaJueves",
                table: "Horarios",
                column: "IdDisciplinaJueves");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdDisciplinaLunes",
                table: "Horarios",
                column: "IdDisciplinaLunes");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdDisciplinaMartes",
                table: "Horarios",
                column: "IdDisciplinaMartes");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdDisciplinaMiercoles",
                table: "Horarios",
                column: "IdDisciplinaMiercoles");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdDisciplinaViernes",
                table: "Horarios",
                column: "IdDisciplinaViernes");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdInstructor",
                table: "Horarios",
                column: "IdInstructor");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_IdSucursal",
                table: "Horarios",
                column: "IdSucursal");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripcions_IdAlumno",
                table: "Inscripcions",
                column: "IdAlumno");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripcions_IdHorario",
                table: "Inscripcions",
                column: "IdHorario");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripcions_IdMembresia",
                table: "Inscripcions",
                column: "IdMembresia");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_UsuarioId",
                table: "Instructors",
                column: "UsuarioId",
                unique: true,
                filter: "[UsuarioId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdSucursal",
                table: "Usuarios",
                column: "IdSucursal");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsistenciaAlumnos");

            migrationBuilder.DropTable(
                name: "AsistenciaInstructor");

            migrationBuilder.DropTable(
                name: "Inscripcions");

            migrationBuilder.DropTable(
                name: "TokenQrs");

            migrationBuilder.DropTable(
                name: "Alumnos");

            migrationBuilder.DropTable(
                name: "Horarios");

            migrationBuilder.DropTable(
                name: "Membresias");

            migrationBuilder.DropTable(
                name: "Disciplinas");

            migrationBuilder.DropTable(
                name: "Instructors");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Sucursales");
        }
    }
}
