using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MottuAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateAlugueisETabelasRelacionadas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HIST_LOC_MOTO",
                table: "HISTORICO_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_LOC_USUARIO",
                table: "HISTORICO_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_LOC_VAGA_ANT",
                table: "HISTORICO_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_LOC_VAGA_NOVA",
                table: "HISTORICO_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_STATUS_ANT",
                table: "HISTORICO_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_STATUS_MOTO",
                table: "HISTORICO_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_STATUS_NOVO",
                table: "HISTORICO_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HIST_STATUS_USUARIO",
                table: "HISTORICO_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTOS_FILIAL_BASE",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTOS_STATUS_ATUAL",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTOS_TIPO",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTOS_VAGA_ATUAL",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_PERM_TIPO_USUARIO_TIPO",
                table: "PERMISSOES_TIPO_USUARIO");

            migrationBuilder.DropIndex(
                name: "IX_USUARIOS_EMAIL_USUARIO",
                table: "USUARIOS");

            migrationBuilder.DropIndex(
                name: "IX_USUARIOS_LOGIN_USUARIO",
                table: "USUARIOS");

            migrationBuilder.DropIndex(
                name: "IX_STATUS_MOTO_CATALOGO_DESCRICAO_STATUS",
                table: "STATUS_MOTO_CATALOGO");

            migrationBuilder.DropIndex(
                name: "IX_MOTOS_CHASSI_MOTO",
                table: "MOTOS");

            migrationBuilder.DropIndex(
                name: "IX_MOTOS_RENAVAM_MOTO",
                table: "MOTOS");

            migrationBuilder.DropIndex(
                name: "IX_FILIAIS_CNPJ_FILIAL",
                table: "FILIAIS");

            migrationBuilder.DropIndex(
                name: "IX_FILIAIS_NOME_FILIAL",
                table: "FILIAIS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TIPOS_USUARIO",
                table: "TIPOS_USUARIO");

            migrationBuilder.DropIndex(
                name: "IX_TIPOS_USUARIO_NOME_TIPO_USUARIO",
                table: "TIPOS_USUARIO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TIPOS_MOTO",
                table: "TIPOS_MOTO");

            migrationBuilder.DropIndex(
                name: "IX_TIPOS_MOTO_MODELO_MOTO",
                table: "TIPOS_MOTO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HISTORICO_STATUS_MOTO",
                table: "HISTORICO_STATUS_MOTO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HISTORICO_LOCALIZACAO_MOTO",
                table: "HISTORICO_LOCALIZACAO_MOTO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DADOS_EVENTO_VISAO_COMPUTACIONAL",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL");

            migrationBuilder.RenameTable(
                name: "TIPOS_USUARIO",
                newName: "TIPOS_USUARIOS");

            migrationBuilder.RenameTable(
                name: "TIPOS_MOTO",
                newName: "TIPOS_MOTOS");

            migrationBuilder.RenameTable(
                name: "HISTORICO_STATUS_MOTO",
                newName: "HIST_STATUS_MOTO");

            migrationBuilder.RenameTable(
                name: "HISTORICO_LOCALIZACAO_MOTO",
                newName: "HIST_LOCALIZACAO_MOTO");

            migrationBuilder.RenameTable(
                name: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                newName: "DADOS_EVENTOS_VC");

            migrationBuilder.RenameColumn(
                name: "COORDENADA_Z_PATIO",
                table: "VAGAS",
                newName: "COORD_Z_PATIO");

            migrationBuilder.RenameColumn(
                name: "COORDENADA_Y_PATIO",
                table: "VAGAS",
                newName: "COORD_Y_PATIO");

            migrationBuilder.RenameColumn(
                name: "COORDENADA_X_PATIO",
                table: "VAGAS",
                newName: "COORD_X_PATIO");

            migrationBuilder.RenameColumn(
                name: "DIMENSOES_PATIO_METROS_QUADRADOS",
                table: "PATIOS",
                newName: "DIMENSOES_PATIO_M2");

            migrationBuilder.RenameColumn(
                name: "ULTIMA_LOCALIZACAO_LONGITUDE",
                table: "MOTOS",
                newName: "UltimaLocalizacaoLongitude");

            migrationBuilder.RenameColumn(
                name: "ULTIMA_LOCALIZACAO_LATITUDE",
                table: "MOTOS",
                newName: "UltimaLocalizacaoLatitude");

            migrationBuilder.RenameColumn(
                name: "TIMESTAMP_ULTIMA_LOCALIZACAO",
                table: "MOTOS",
                newName: "TS_ULTIMA_LOCALIZACAO");

            migrationBuilder.RenameColumn(
                name: "TIPO_AREA",
                table: "AREAS_PATIO",
                newName: "TipoArea");

            migrationBuilder.RenameColumn(
                name: "TIMESTAMP_MUDANCA_STATUS",
                table: "HIST_STATUS_MOTO",
                newName: "TS_MUDANCA_STATUS");

            migrationBuilder.RenameColumn(
                name: "ID_HISTORICO_STATUS",
                table: "HIST_STATUS_MOTO",
                newName: "ID_HIST_STATUS");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_STATUS_MOTO_ID_USUARIO_RESPONSAVEL",
                table: "HIST_STATUS_MOTO",
                newName: "IX_HIST_STATUS_MOTO_ID_USUARIO_RESPONSAVEL");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_STATUS_MOTO_ID_STATUS_NOVO",
                table: "HIST_STATUS_MOTO",
                newName: "IX_HIST_STATUS_MOTO_ID_STATUS_NOVO");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_STATUS_MOTO_ID_STATUS_ANTERIOR",
                table: "HIST_STATUS_MOTO",
                newName: "IX_HIST_STATUS_MOTO_ID_STATUS_ANTERIOR");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_STATUS_MOTO_ID_MOTO",
                table: "HIST_STATUS_MOTO",
                newName: "IX_HIST_STATUS_MOTO_ID_MOTO");

            migrationBuilder.RenameColumn(
                name: "ID_HISTORICO_LOC",
                table: "HIST_LOCALIZACAO_MOTO",
                newName: "ID_HIST_LOCALIZACAO");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_VAGA_NOVA",
                table: "HIST_LOCALIZACAO_MOTO",
                newName: "IX_HIST_LOCALIZACAO_MOTO_ID_VAGA_NOVA");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_VAGA_ANTERIOR",
                table: "HIST_LOCALIZACAO_MOTO",
                newName: "IX_HIST_LOCALIZACAO_MOTO_ID_VAGA_ANTERIOR");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_USUARIO_REGISTRO",
                table: "HIST_LOCALIZACAO_MOTO",
                newName: "IX_HIST_LOCALIZACAO_MOTO_ID_USUARIO_REGISTRO");

            migrationBuilder.RenameIndex(
                name: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_MOTO",
                table: "HIST_LOCALIZACAO_MOTO",
                newName: "IX_HIST_LOCALIZACAO_MOTO_ID_MOTO");

            migrationBuilder.RenameColumn(
                name: "COORDENADAS_DETECCAO_IMG",
                table: "DADOS_EVENTOS_VC",
                newName: "COORDS_DETECCAO_IMG");

            migrationBuilder.RenameIndex(
                name: "IX_DADOS_EVENTO_VISAO_COMPUTACIONAL_ID_VAGA_ASSOCIADA",
                table: "DADOS_EVENTOS_VC",
                newName: "IX_DADOS_EVENTOS_VC_ID_VAGA_ASSOCIADA");

            migrationBuilder.RenameIndex(
                name: "IX_DADOS_EVENTO_VISAO_COMPUTACIONAL_ID_PATIO",
                table: "DADOS_EVENTOS_VC",
                newName: "IX_DADOS_EVENTOS_VC_ID_PATIO");

            migrationBuilder.RenameIndex(
                name: "IX_DADOS_EVENTO_VISAO_COMPUTACIONAL_ID_MOTO_ASSOCIADA",
                table: "DADOS_EVENTOS_VC",
                newName: "IX_DADOS_EVENTOS_VC_ID_MOTO_ASSOCIADA");

            migrationBuilder.AlterColumn<string>(
                name: "TIPO_VAGA",
                table: "VAGAS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50,
                oldDefaultValue: "NORMAL");

            migrationBuilder.AlterColumn<string>(
                name: "STATUS_VAGA",
                table: "VAGAS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldDefaultValue: "LIVRE");

            migrationBuilder.AlterColumn<string>(
                name: "CODIGO_VAGA",
                table: "VAGAS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<decimal>(
                name: "COORD_Z_PATIO",
                table: "VAGAS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "COORD_Y_PATIO",
                table: "VAGAS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "COORD_X_PATIO",
                table: "VAGAS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10,
                oldDefaultValue: "ATIVO");

            migrationBuilder.AlterColumn<string>(
                name: "SENHA_HASH_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "LOGIN_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_STATUS",
                table: "STATUS_MOTO_CATALOGO",
                type: "NVARCHAR2(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "COR_INDICATIVA_STATUS",
                table: "STATUS_MOTO_CATALOGO",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(7)",
                oldMaxLength: 7);

            migrationBuilder.AlterColumn<bool>(
                name: "PERMITIDO",
                table: "PERMISSOES_TIPO_USUARIO",
                type: "BOOLEAN",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "BOOLEAN",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "NOME_PATIO",
                table: "PATIOS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<decimal>(
                name: "DIMENSOES_PATIO_M2",
                table: "PATIOS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RENAVAM_MOTO",
                table: "MOTOS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(11)",
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "PLACA_MOTO",
                table: "MOTOS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(8)",
                oldMaxLength: 8);

            migrationBuilder.AlterColumn<string>(
                name: "CHASSI_MOTO",
                table: "MOTOS",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(17)",
                oldMaxLength: 17);

            migrationBuilder.AlterColumn<decimal>(
                name: "UltimaLocalizacaoLongitude",
                table: "MOTOS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(10,7)",
                oldPrecision: 10,
                oldScale: 7,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "UltimaLocalizacaoLatitude",
                table: "MOTOS",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(10,7)",
                oldPrecision: 10,
                oldScale: 7,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDERECO_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CNPJ_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(18)",
                oldMaxLength: 18);

            migrationBuilder.AlterColumn<string>(
                name: "CIDADE_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CEP_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(9)",
                oldMaxLength: 9);

            migrationBuilder.AlterColumn<string>(
                name: "TIPO_DADO_CONFIG",
                table: "CONFIGURACOES_SISTEMA",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldDefaultValue: "TEXTO");

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_CONFIG",
                table: "CONFIGURACOES_SISTEMA",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_AREA",
                table: "AREAS_PATIO",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "TipoArea",
                table: "AREAS_PATIO",
                type: "NVARCHAR2(2000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NOME_TIPO_USUARIO",
                table: "TIPOS_USUARIOS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_TIPO_USUARIO",
                table: "TIPOS_USUARIOS",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "MARCA_MOTO",
                table: "TIPOS_MOTOS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "MOTIVO_MUDANCA",
                table: "HIST_STATUS_MOTO",
                type: "NVARCHAR2(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<DateTime>(
                name: "TS_MUDANCA_STATUS",
                table: "HIST_STATUS_MOTO",
                type: "TIMESTAMP(7)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)",
                oldDefaultValueSql: "SYSTIMESTAMP");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TIMESTAMP_REGISTRO",
                table: "HIST_LOCALIZACAO_MOTO",
                type: "TIMESTAMP(7)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)",
                oldDefaultValueSql: "SYSTIMESTAMP");

            migrationBuilder.AlterColumn<decimal>(
                name: "LONGITUDE_REGISTRO",
                table: "HIST_LOCALIZACAO_MOTO",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(10,7)",
                oldPrecision: 10,
                oldScale: 7,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "LATITUDE_REGISTRO",
                table: "HIST_LOCALIZACAO_MOTO",
                type: "DECIMAL(18, 2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(10,7)",
                oldPrecision: 10,
                oldScale: 7,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS_PROCESSAMENTO",
                table: "DADOS_EVENTOS_VC",
                type: "NVARCHAR2(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20,
                oldDefaultValue: "PENDENTE");

            migrationBuilder.AlterColumn<string>(
                name: "ID_CAMERA",
                table: "DADOS_EVENTOS_VC",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "COORDS_DETECCAO_IMG",
                table: "DADOS_EVENTOS_VC",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TIPOS_USUARIOS",
                table: "TIPOS_USUARIOS",
                column: "ID_TIPO_USUARIO");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TIPOS_MOTOS",
                table: "TIPOS_MOTOS",
                column: "ID_TIPO_MOTO");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HIST_STATUS_MOTO",
                table: "HIST_STATUS_MOTO",
                column: "ID_HIST_STATUS");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HIST_LOCALIZACAO_MOTO",
                table: "HIST_LOCALIZACAO_MOTO",
                column: "ID_HIST_LOCALIZACAO");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DADOS_EVENTOS_VC",
                table: "DADOS_EVENTOS_VC",
                column: "ID_EVENTO_VC");

            migrationBuilder.CreateTable(
                name: "ALUGUEIS",
                columns: table => new
                {
                    ID_ALUGUEL = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ID_MOTO = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ID_USUARIO = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DATA_INICIO_ALUGUEL = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    DATA_FIM_ALUGUEL = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    DATA_DEVOLUCAO_REAL = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    VALOR_DIARIA = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false),
                    VALOR_TOTAL = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: true),
                    VALOR_MULTA = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: true),
                    STATUS_ALUGUEL = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    OBSERVACOES_ALUGUEL = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: false),
                    DATA_CADASTRO_ALUGUEL = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "SYSTIMESTAMP"),
                    DATA_ULTIMA_ATUALIZACAO_ALUGUEL = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALUGUEIS", x => x.ID_ALUGUEL);
                    table.ForeignKey(
                        name: "FK_ALUGUEL_MOTO",
                        column: x => x.ID_MOTO,
                        principalTable: "MOTOS",
                        principalColumn: "ID_MOTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ALUGUEL_USUARIO",
                        column: x => x.ID_USUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_EMAIL_USUARIO",
                table: "USUARIOS",
                column: "EMAIL_USUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_ALUGUEIS_ID_MOTO",
                table: "ALUGUEIS",
                column: "ID_MOTO");

            migrationBuilder.CreateIndex(
                name: "IX_ALUGUEIS_ID_USUARIO",
                table: "ALUGUEIS",
                column: "ID_USUARIO");

            migrationBuilder.AddForeignKey(
                name: "FK_HLOC_MOTO",
                table: "HIST_LOCALIZACAO_MOTO",
                column: "ID_MOTO",
                principalTable: "MOTOS",
                principalColumn: "ID_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HLOC_USUARIO",
                table: "HIST_LOCALIZACAO_MOTO",
                column: "ID_USUARIO_REGISTRO",
                principalTable: "USUARIOS",
                principalColumn: "ID_USUARIO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HLOC_VAGA_ANT",
                table: "HIST_LOCALIZACAO_MOTO",
                column: "ID_VAGA_ANTERIOR",
                principalTable: "VAGAS",
                principalColumn: "ID_VAGA",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HLOC_VAGA_NOV",
                table: "HIST_LOCALIZACAO_MOTO",
                column: "ID_VAGA_NOVA",
                principalTable: "VAGAS",
                principalColumn: "ID_VAGA",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSTATUS_ANT",
                table: "HIST_STATUS_MOTO",
                column: "ID_STATUS_ANTERIOR",
                principalTable: "STATUS_MOTO_CATALOGO",
                principalColumn: "ID_STATUS_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSTATUS_MOTO",
                table: "HIST_STATUS_MOTO",
                column: "ID_MOTO",
                principalTable: "MOTOS",
                principalColumn: "ID_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSTATUS_NOVO",
                table: "HIST_STATUS_MOTO",
                column: "ID_STATUS_NOVO",
                principalTable: "STATUS_MOTO_CATALOGO",
                principalColumn: "ID_STATUS_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSTATUS_USUARIO",
                table: "HIST_STATUS_MOTO",
                column: "ID_USUARIO_RESPONSAVEL",
                principalTable: "USUARIOS",
                principalColumn: "ID_USUARIO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTO_FILIAL",
                table: "MOTOS",
                column: "ID_FILIAL_BASE",
                principalTable: "FILIAIS",
                principalColumn: "ID_FILIAL",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTO_STATUS_ATUAL",
                table: "MOTOS",
                column: "ID_STATUS_MOTO_ATUAL",
                principalTable: "STATUS_MOTO_CATALOGO",
                principalColumn: "ID_STATUS_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTO_TIPO",
                table: "MOTOS",
                column: "ID_TIPO_MOTO",
                principalTable: "TIPOS_MOTOS",
                principalColumn: "ID_TIPO_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTO_VAGA_ATUAL",
                table: "MOTOS",
                column: "ID_VAGA_ATUAL",
                principalTable: "VAGAS",
                principalColumn: "ID_VAGA",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PERMISSAO_TIPO_USUARIO",
                table: "PERMISSOES_TIPO_USUARIO",
                column: "ID_TIPO_USUARIO",
                principalTable: "TIPOS_USUARIOS",
                principalColumn: "ID_TIPO_USUARIO",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HLOC_MOTO",
                table: "HIST_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HLOC_USUARIO",
                table: "HIST_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HLOC_VAGA_ANT",
                table: "HIST_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HLOC_VAGA_NOV",
                table: "HIST_LOCALIZACAO_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HSTATUS_ANT",
                table: "HIST_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HSTATUS_MOTO",
                table: "HIST_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HSTATUS_NOVO",
                table: "HIST_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_HSTATUS_USUARIO",
                table: "HIST_STATUS_MOTO");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTO_FILIAL",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTO_STATUS_ATUAL",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTO_TIPO",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MOTO_VAGA_ATUAL",
                table: "MOTOS");

            migrationBuilder.DropForeignKey(
                name: "FK_PERMISSAO_TIPO_USUARIO",
                table: "PERMISSOES_TIPO_USUARIO");

            migrationBuilder.DropTable(
                name: "ALUGUEIS");

            migrationBuilder.DropIndex(
                name: "IX_USUARIOS_EMAIL_USUARIO",
                table: "USUARIOS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TIPOS_USUARIOS",
                table: "TIPOS_USUARIOS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TIPOS_MOTOS",
                table: "TIPOS_MOTOS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HIST_STATUS_MOTO",
                table: "HIST_STATUS_MOTO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HIST_LOCALIZACAO_MOTO",
                table: "HIST_LOCALIZACAO_MOTO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DADOS_EVENTOS_VC",
                table: "DADOS_EVENTOS_VC");

            migrationBuilder.RenameTable(
                name: "TIPOS_USUARIOS",
                newName: "TIPOS_USUARIO");

            migrationBuilder.RenameTable(
                name: "TIPOS_MOTOS",
                newName: "TIPOS_MOTO");

            migrationBuilder.RenameTable(
                name: "HIST_STATUS_MOTO",
                newName: "HISTORICO_STATUS_MOTO");

            migrationBuilder.RenameTable(
                name: "HIST_LOCALIZACAO_MOTO",
                newName: "HISTORICO_LOCALIZACAO_MOTO");

            migrationBuilder.RenameTable(
                name: "DADOS_EVENTOS_VC",
                newName: "DADOS_EVENTO_VISAO_COMPUTACIONAL");

            migrationBuilder.RenameColumn(
                name: "COORD_Z_PATIO",
                table: "VAGAS",
                newName: "COORDENADA_Z_PATIO");

            migrationBuilder.RenameColumn(
                name: "COORD_Y_PATIO",
                table: "VAGAS",
                newName: "COORDENADA_Y_PATIO");

            migrationBuilder.RenameColumn(
                name: "COORD_X_PATIO",
                table: "VAGAS",
                newName: "COORDENADA_X_PATIO");

            migrationBuilder.RenameColumn(
                name: "DIMENSOES_PATIO_M2",
                table: "PATIOS",
                newName: "DIMENSOES_PATIO_METROS_QUADRADOS");

            migrationBuilder.RenameColumn(
                name: "UltimaLocalizacaoLongitude",
                table: "MOTOS",
                newName: "ULTIMA_LOCALIZACAO_LONGITUDE");

            migrationBuilder.RenameColumn(
                name: "UltimaLocalizacaoLatitude",
                table: "MOTOS",
                newName: "ULTIMA_LOCALIZACAO_LATITUDE");

            migrationBuilder.RenameColumn(
                name: "TS_ULTIMA_LOCALIZACAO",
                table: "MOTOS",
                newName: "TIMESTAMP_ULTIMA_LOCALIZACAO");

            migrationBuilder.RenameColumn(
                name: "TipoArea",
                table: "AREAS_PATIO",
                newName: "TIPO_AREA");

            migrationBuilder.RenameColumn(
                name: "TS_MUDANCA_STATUS",
                table: "HISTORICO_STATUS_MOTO",
                newName: "TIMESTAMP_MUDANCA_STATUS");

            migrationBuilder.RenameColumn(
                name: "ID_HIST_STATUS",
                table: "HISTORICO_STATUS_MOTO",
                newName: "ID_HISTORICO_STATUS");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_STATUS_MOTO_ID_USUARIO_RESPONSAVEL",
                table: "HISTORICO_STATUS_MOTO",
                newName: "IX_HISTORICO_STATUS_MOTO_ID_USUARIO_RESPONSAVEL");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_STATUS_MOTO_ID_STATUS_NOVO",
                table: "HISTORICO_STATUS_MOTO",
                newName: "IX_HISTORICO_STATUS_MOTO_ID_STATUS_NOVO");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_STATUS_MOTO_ID_STATUS_ANTERIOR",
                table: "HISTORICO_STATUS_MOTO",
                newName: "IX_HISTORICO_STATUS_MOTO_ID_STATUS_ANTERIOR");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_STATUS_MOTO_ID_MOTO",
                table: "HISTORICO_STATUS_MOTO",
                newName: "IX_HISTORICO_STATUS_MOTO_ID_MOTO");

            migrationBuilder.RenameColumn(
                name: "ID_HIST_LOCALIZACAO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                newName: "ID_HISTORICO_LOC");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_LOCALIZACAO_MOTO_ID_VAGA_NOVA",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                newName: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_VAGA_NOVA");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_LOCALIZACAO_MOTO_ID_VAGA_ANTERIOR",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                newName: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_VAGA_ANTERIOR");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_LOCALIZACAO_MOTO_ID_USUARIO_REGISTRO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                newName: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_USUARIO_REGISTRO");

            migrationBuilder.RenameIndex(
                name: "IX_HIST_LOCALIZACAO_MOTO_ID_MOTO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                newName: "IX_HISTORICO_LOCALIZACAO_MOTO_ID_MOTO");

            migrationBuilder.RenameColumn(
                name: "COORDS_DETECCAO_IMG",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                newName: "COORDENADAS_DETECCAO_IMG");

            migrationBuilder.RenameIndex(
                name: "IX_DADOS_EVENTOS_VC_ID_VAGA_ASSOCIADA",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                newName: "IX_DADOS_EVENTO_VISAO_COMPUTACIONAL_ID_VAGA_ASSOCIADA");

            migrationBuilder.RenameIndex(
                name: "IX_DADOS_EVENTOS_VC_ID_PATIO",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                newName: "IX_DADOS_EVENTO_VISAO_COMPUTACIONAL_ID_PATIO");

            migrationBuilder.RenameIndex(
                name: "IX_DADOS_EVENTOS_VC_ID_MOTO_ASSOCIADA",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                newName: "IX_DADOS_EVENTO_VISAO_COMPUTACIONAL_ID_MOTO_ASSOCIADA");

            migrationBuilder.AlterColumn<string>(
                name: "TIPO_VAGA",
                table: "VAGAS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "NORMAL",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS_VAGA",
                table: "VAGAS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "LIVRE",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "CODIGO_VAGA",
                table: "VAGAS",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<decimal>(
                name: "COORDENADA_Z_PATIO",
                table: "VAGAS",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "COORDENADA_Y_PATIO",
                table: "VAGAS",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "COORDENADA_X_PATIO",
                table: "VAGAS",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "ATIVO",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "SENHA_HASH_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "LOGIN_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_USUARIO",
                table: "USUARIOS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_STATUS",
                table: "STATUS_MOTO_CATALOGO",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "COR_INDICATIVA_STATUS",
                table: "STATUS_MOTO_CATALOGO",
                type: "NVARCHAR2(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<bool>(
                name: "PERMITIDO",
                table: "PERMISSOES_TIPO_USUARIO",
                type: "BOOLEAN",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "BOOLEAN");

            migrationBuilder.AlterColumn<string>(
                name: "NOME_PATIO",
                table: "PATIOS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<decimal>(
                name: "DIMENSOES_PATIO_METROS_QUADRADOS",
                table: "PATIOS",
                type: "DECIMAL(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RENAVAM_MOTO",
                table: "MOTOS",
                type: "NVARCHAR2(11)",
                maxLength: 11,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "PLACA_MOTO",
                table: "MOTOS",
                type: "NVARCHAR2(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CHASSI_MOTO",
                table: "MOTOS",
                type: "NVARCHAR2(17)",
                maxLength: 17,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<decimal>(
                name: "ULTIMA_LOCALIZACAO_LONGITUDE",
                table: "MOTOS",
                type: "DECIMAL(10,7)",
                precision: 10,
                scale: 7,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ULTIMA_LOCALIZACAO_LATITUDE",
                table: "MOTOS",
                type: "DECIMAL(10,7)",
                precision: 10,
                scale: 7,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ENDERECO_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "CNPJ_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(18)",
                maxLength: 18,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "CIDADE_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "CEP_FILIAL",
                table: "FILIAIS",
                type: "NVARCHAR2(9)",
                maxLength: 9,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "TIPO_DADO_CONFIG",
                table: "CONFIGURACOES_SISTEMA",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "TEXTO",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_CONFIG",
                table: "CONFIGURACOES_SISTEMA",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_AREA",
                table: "AREAS_PATIO",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "TIPO_AREA",
                table: "AREAS_PATIO",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(2000)");

            migrationBuilder.AlterColumn<string>(
                name: "NOME_TIPO_USUARIO",
                table: "TIPOS_USUARIO",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DESCRICAO_TIPO_USUARIO",
                table: "TIPOS_USUARIO",
                type: "NVARCHAR2(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "MARCA_MOTO",
                table: "TIPOS_MOTO",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MOTIVO_MUDANCA",
                table: "HISTORICO_STATUS_MOTO",
                type: "NVARCHAR2(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<DateTime>(
                name: "TIMESTAMP_MUDANCA_STATUS",
                table: "HISTORICO_STATUS_MOTO",
                type: "TIMESTAMP(7)",
                nullable: false,
                defaultValueSql: "SYSTIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TIMESTAMP_REGISTRO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                type: "TIMESTAMP(7)",
                nullable: false,
                defaultValueSql: "SYSTIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMP(7)");

            migrationBuilder.AlterColumn<decimal>(
                name: "LONGITUDE_REGISTRO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                type: "DECIMAL(10,7)",
                precision: 10,
                scale: 7,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "LATITUDE_REGISTRO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                type: "DECIMAL(10,7)",
                precision: 10,
                scale: 7,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "STATUS_PROCESSAMENTO",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                type: "NVARCHAR2(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "PENDENTE",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "ID_CAMERA",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                type: "NVARCHAR2(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "COORDENADAS_DETECCAO_IMG",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                type: "NVARCHAR2(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(255)",
                oldMaxLength: 255);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TIPOS_USUARIO",
                table: "TIPOS_USUARIO",
                column: "ID_TIPO_USUARIO");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TIPOS_MOTO",
                table: "TIPOS_MOTO",
                column: "ID_TIPO_MOTO");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HISTORICO_STATUS_MOTO",
                table: "HISTORICO_STATUS_MOTO",
                column: "ID_HISTORICO_STATUS");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HISTORICO_LOCALIZACAO_MOTO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                column: "ID_HISTORICO_LOC");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DADOS_EVENTO_VISAO_COMPUTACIONAL",
                table: "DADOS_EVENTO_VISAO_COMPUTACIONAL",
                column: "ID_EVENTO_VC");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_EMAIL_USUARIO",
                table: "USUARIOS",
                column: "EMAIL_USUARIO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_LOGIN_USUARIO",
                table: "USUARIOS",
                column: "LOGIN_USUARIO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_STATUS_MOTO_CATALOGO_DESCRICAO_STATUS",
                table: "STATUS_MOTO_CATALOGO",
                column: "DESCRICAO_STATUS",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MOTOS_CHASSI_MOTO",
                table: "MOTOS",
                column: "CHASSI_MOTO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MOTOS_RENAVAM_MOTO",
                table: "MOTOS",
                column: "RENAVAM_MOTO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FILIAIS_CNPJ_FILIAL",
                table: "FILIAIS",
                column: "CNPJ_FILIAL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FILIAIS_NOME_FILIAL",
                table: "FILIAIS",
                column: "NOME_FILIAL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TIPOS_USUARIO_NOME_TIPO_USUARIO",
                table: "TIPOS_USUARIO",
                column: "NOME_TIPO_USUARIO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TIPOS_MOTO_MODELO_MOTO",
                table: "TIPOS_MOTO",
                column: "MODELO_MOTO",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_LOC_MOTO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                column: "ID_MOTO",
                principalTable: "MOTOS",
                principalColumn: "ID_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_LOC_USUARIO",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                column: "ID_USUARIO_REGISTRO",
                principalTable: "USUARIOS",
                principalColumn: "ID_USUARIO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_LOC_VAGA_ANT",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                column: "ID_VAGA_ANTERIOR",
                principalTable: "VAGAS",
                principalColumn: "ID_VAGA",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_LOC_VAGA_NOVA",
                table: "HISTORICO_LOCALIZACAO_MOTO",
                column: "ID_VAGA_NOVA",
                principalTable: "VAGAS",
                principalColumn: "ID_VAGA",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_STATUS_ANT",
                table: "HISTORICO_STATUS_MOTO",
                column: "ID_STATUS_ANTERIOR",
                principalTable: "STATUS_MOTO_CATALOGO",
                principalColumn: "ID_STATUS_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_STATUS_MOTO",
                table: "HISTORICO_STATUS_MOTO",
                column: "ID_MOTO",
                principalTable: "MOTOS",
                principalColumn: "ID_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_STATUS_NOVO",
                table: "HISTORICO_STATUS_MOTO",
                column: "ID_STATUS_NOVO",
                principalTable: "STATUS_MOTO_CATALOGO",
                principalColumn: "ID_STATUS_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HIST_STATUS_USUARIO",
                table: "HISTORICO_STATUS_MOTO",
                column: "ID_USUARIO_RESPONSAVEL",
                principalTable: "USUARIOS",
                principalColumn: "ID_USUARIO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTOS_FILIAL_BASE",
                table: "MOTOS",
                column: "ID_FILIAL_BASE",
                principalTable: "FILIAIS",
                principalColumn: "ID_FILIAL",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTOS_STATUS_ATUAL",
                table: "MOTOS",
                column: "ID_STATUS_MOTO_ATUAL",
                principalTable: "STATUS_MOTO_CATALOGO",
                principalColumn: "ID_STATUS_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTOS_TIPO",
                table: "MOTOS",
                column: "ID_TIPO_MOTO",
                principalTable: "TIPOS_MOTO",
                principalColumn: "ID_TIPO_MOTO",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MOTOS_VAGA_ATUAL",
                table: "MOTOS",
                column: "ID_VAGA_ATUAL",
                principalTable: "VAGAS",
                principalColumn: "ID_VAGA",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PERM_TIPO_USUARIO_TIPO",
                table: "PERMISSOES_TIPO_USUARIO",
                column: "ID_TIPO_USUARIO",
                principalTable: "TIPOS_USUARIO",
                principalColumn: "ID_TIPO_USUARIO",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
