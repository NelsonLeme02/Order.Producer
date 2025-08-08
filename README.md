# BoilerPlate - Arquitetura Hexagonal (.NET 10)

Este projeto é um modelo de arquitetura hexagonal (Ports & Adapters) utilizando .NET 10.0, pronto para ser utilizado como base para aplicações modernas, desacopladas e testáveis.

## Estrutura do Projeto

- **src/**: Código-fonte principal, dividido em camadas:
  - `BoilerPlate.Domain`: Entidades e interfaces do domínio.
  - `BoilerPlate.Application`: Regras de negócio e casos de uso.
  - `BoilerPlate.Adapters`: Adaptadores de entrada/saída (Controllers, Workers).
  - `BoilerPlate.Infrastructure`: Implementações técnicas (banco, mensageria, etc).
  - `BoilerPlate.Web`: API Web (ASP.NET).
- **test/**: Projetos de testes unitários e de integração.
- **devops/**: Arquivos de infraestrutura (Dockerfile, docker-compose).
- **.env**: Variáveis de ambiente para configuração local e em containers.

## Arquitetura Hexagonal

A arquitetura hexagonal promove o desacoplamento entre o núcleo da aplicação (domínio e regras de negócio) e as implementações técnicas (banco de dados, APIs, mensageria). Isso facilita testes, manutenção e evolução do sistema.

- **Domínio**: Modelos e contratos.
- **Application**: Casos de uso.
- **Adapters**: Interfaces externas (Web, Workers, etc).
- **Infrastructure**: Implementações técnicas.

## Executando com Docker Compose

O projeto já está pronto para ser executado em containers, incluindo dependências como SQL Server e RabbitMQ.

1. **Crie o arquivo `.env` na raiz do projeto** (ou copie de `.env.example`):

   ```sh
   cp .env.example .env