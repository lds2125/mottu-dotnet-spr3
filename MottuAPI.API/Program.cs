using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using MottuAPI.Infrastructure;
using Swashbuckle.AspNetCore.Annotations;

namespace MottuAPI.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddInfrastructure(builder.Configuration);


            const string DevCors = "DevCors";
            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy(DevCors, p =>
                    p.AllowAnyOrigin()   
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                );
            });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Mottu API - Sistema de Aluguel de Motos",
                    Version = "v1",
                    Description = """
                    ## API RESTful para Sistema de Aluguel de Motos

                    Esta API fornece endpoints para gerenciar:

                    - **Motos:** Cadastro, consulta, atualização e remoção de motos da frota
                    - **Usuários:** Gerenciamento de usuários do sistema (clientes e funcionários)
                    - **Aluguéis:** Controle completo do processo de aluguel de motos

                    ### Características da API
                    - ✅ **Paginação:** Todos os endpoints de listagem suportam paginação
                    - ✅ **HATEOAS:** Links de navegação incluídos nas respostas
                    - ✅ **Status Codes:** Códigos HTTP apropriados para cada operação
                    - ✅ **Validação:** Validação completa de dados de entrada
                    - ✅ **Documentação:** Documentação detalhada com exemplos

                    ### Domínio de Negócio
                    O sistema foi projetado para uma empresa de aluguel de motos, permitindo:

                    - Controle de frota de motos com informações detalhadas
                    - Gestão de usuários com diferentes tipos e permissões
                    - Processo completo de aluguel com cálculo automático de valores e multas
                    """,
                    Contact = new OpenApiContact
                    {
                        Name = "Equipe de Desenvolvimento",
                        Email = "desenvolvimento@mottu.com.br",
                        Url = new Uri("https://mottu.com.br")
                    },
                    License = new OpenApiLicense
                    {
                        Name = "MIT License",
                        Url = new Uri("https://opensource.org/licenses/MIT")
                    }
                });

                c.EnableAnnotations();
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath);

                c.SchemaFilter<ExampleSchemaFilter>();
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mottu API v1");
                    c.DocumentTitle = "Mottu API - Documentação";
                    c.RoutePrefix = "swagger";
                    c.DefaultModelsExpandDepth(2);
                    c.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Example);
                    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
                    c.EnableDeepLinking();
                    c.DisplayOperationId();
                    c.DisplayRequestDuration();
                });
            }


            app.UseCors(DevCors);

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }

    public class ExampleSchemaFilter : Swashbuckle.AspNetCore.SwaggerGen.ISchemaFilter
    {
        public void Apply(Microsoft.OpenApi.Models.OpenApiSchema schema, Swashbuckle.AspNetCore.SwaggerGen.SchemaFilterContext context)
        {
            if (context.Type == typeof(MottuAPI.API.DTOs.CreateMotoDto))
            {
                schema.Example = new Microsoft.OpenApi.Any.OpenApiObject
                {
                    ["placaMoto"] = new Microsoft.OpenApi.Any.OpenApiString("ABC1234"),
                    ["idTipoMoto"] = new Microsoft.OpenApi.Any.OpenApiInteger(1),
                    ["chassiMoto"] = new Microsoft.OpenApi.Any.OpenApiString("9BWZZZ377VT004251"),
                    ["renavamMoto"] = new Microsoft.OpenApi.Any.OpenApiString("12345678901"),
                    ["anoFabricacaoMoto"] = new Microsoft.OpenApi.Any.OpenApiInteger(2023),
                    ["anoModeloMoto"] = new Microsoft.OpenApi.Any.OpenApiInteger(2024),
                    ["corMoto"] = new Microsoft.OpenApi.Any.OpenApiString("Vermelha"),
                    ["idFilialBase"] = new Microsoft.OpenApi.Any.OpenApiInteger(1),
                    ["idStatusMotoAtual"] = new Microsoft.OpenApi.Any.OpenApiInteger(1),
                    ["observacoesMoto"] = new Microsoft.OpenApi.Any.OpenApiString("Moto em excelente estado")
                };
            }
            else if (context.Type == typeof(MottuAPI.API.DTOs.CreateUsuarioDto))
            {
                schema.Example = new Microsoft.OpenApi.Any.OpenApiObject
                {
                    ["nomeCompletoUsuario"] = new Microsoft.OpenApi.Any.OpenApiString("João Silva Santos"),
                    ["loginUsuario"] = new Microsoft.OpenApi.Any.OpenApiString("joao.silva"),
                    ["senhaUsuario"] = new Microsoft.OpenApi.Any.OpenApiString("MinhaSenh@123"),
                    ["emailUsuario"] = new Microsoft.OpenApi.Any.OpenApiString("joao.silva@email.com"),
                    ["telefoneUsuario"] = new Microsoft.OpenApi.Any.OpenApiString("(11) 99999-9999"),
                    ["idTipoUsuario"] = new Microsoft.OpenApi.Any.OpenApiInteger(2),
                    ["idFilialAssociada"] = new Microsoft.OpenApi.Any.OpenApiInteger(1)
                };
            }
            else if (context.Type == typeof(MottuAPI.API.DTOs.CreateAluguelDto))
            {
                schema.Example = new Microsoft.OpenApi.Any.OpenApiObject
                {
                    ["idMoto"] = new Microsoft.OpenApi.Any.OpenApiInteger(1),
                    ["idUsuario"] = new Microsoft.OpenApi.Any.OpenApiInteger(1),
                    ["dataInicioAluguel"] = new Microsoft.OpenApi.Any.OpenApiString("2024-01-15T08:00:00Z"),
                    ["dataFimAluguel"] = new Microsoft.OpenApi.Any.OpenApiString("2024-01-22T18:00:00Z"),
                    ["valorDiaria"] = new Microsoft.OpenApi.Any.OpenApiDouble(50.00),
                    ["observacoesAluguel"] = new Microsoft.OpenApi.Any.OpenApiString("Aluguel para viagem de trabalho")
                };
            }
        }
    }
}
