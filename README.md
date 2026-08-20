# Catálogo de Produtos API

API RESTful desenvolvida em .NET 8 para gerenciar um catálogo de produtos e categorias.

## Tecnologias

- .NET 8 / ASP.NET Core
- Entity Framework Core + InMemory
- FluentValidation
- Swagger
- xUnit + Moq

## Estrutura

O projeto utiliza uma arquitetura em camadas:

Controllers -> Services -> Repository -> Entity Framework Core

Os DTOs, Validators e Middleware de tratamento de exceções ficam separados por responsabilidade.

**Funcionalidades**

**Produtos**
- Criar, listar, consultar, atualizar e remover produtos
- Consultar categorias de um produto

**Categorias**
- Criar, listar e consultar categorias
- Consultar produtos de uma categoria
- Remover categorias, movendo os produtos para Sem Categoria

**Regras principais**
- Validação de nome, preço e estoque
- Produtos e categorias não podem possuir nomes duplicados
- Produtos precisam estar vinculados a uma categoria existente
- Estoque mínimo de 5 unidades, com exceção através de parâmetro específico
- Produtos com estoque não podem ser removidos

**Executando o projeto**
Pré-requisito: .NET 8 SDK.
dotnet run

A documentação da API estará disponível pelo Swagger.

**Testes**

Os testes unitários utilizam xUnit e Moq.

dotnet test ..\CatalogoProdutos.Api.Tests\CatalogoProdutos.Api.Tests.csproj

Atualmente existem 17 testes unitários cobrindo as principais regras de negócio.