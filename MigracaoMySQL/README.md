# Migração Banco de Dados Tecnocril (Paradox 7 -> MySQL 8.0)

Este diretório reúne a **modelagem MySQL 8.0**, os **scripts DDL** e o **Migrador em C# (.NET Framework 4.8)** para converter integralmente os dados das pastas `BANCOS` e `Arquivo` do sistema Delphi 7 para o MySQL.

## Estrutura de Arquivos

- `docs/MODELAGEM_MYSQL_TECNOCRIL.md` — Decisões de modelagem, análise da pasta `Arquivo`, unificação via `origem_arquivo` e tabelas descartadas.
- `table_mapping.json` — Fonte única de verdade mapeando todas as 82 tabelas Paradox (e 20 merges de `Arquivo`) para as tabelas/colunas MySQL.
- `sql/01_schema_tecnocril.sql` — DDL completo do banco `tecnocril` (84 tabelas `InnoDB`, `utf8mb4_unicode_ci`, PKs, índices e comentários de rastreabilidade).
- `sql/02_foreign_keys_tecnocril.sql` — Consultas de diagnóstico de registros órfãos + comandos `ALTER TABLE ... ADD CONSTRAINT FOREIGN KEY`.
- `TecnocrilMigrador/` — Aplicativo console C# (.NET Framework 4.8) com leitor binário nativo de Paradox 7 (`.DB` + `.MB`, **sem necessidade de BDE ou ODBC 32-bit**).

---

## Como Executar a Migração

### 1. Configurar a conexão MySQL
Edite o arquivo `TecnocrilMigrador\appsettings.json` (ou `bin\Release\net48\appsettings.json`) e ajuste `Server`, `Port`, `Uid` e `Pwd` do seu MySQL Server 8.0:

```json
{
  "ConnectionString": "Server=localhost;Port=3306;Database=tecnocril;Uid=root;Pwd=SUA_SENHA;CharSet=utf8mb4;SslMode=Preferred;",
  "BancosDir": "c:\\Alessandro\\Tecnocril\\tecnocril_fontes_Delphi\\BANCOS",
  "ArquivoDir": "c:\\Alessandro\\Tecnocril\\tecnocril_fontes_Delphi\\Arquivo",
  "MappingPath": "c:\\Alessandro\\Tecnocril\\MigracaoMySQL\\table_mapping.json",
  "SchemaSqlPath": "c:\\Alessandro\\Tecnocril\\MigracaoMySQL\\sql\\01_schema_tecnocril.sql",
  "BatchSize": 500
}
```

### 2. Validação Dry-Run (sem alterar o MySQL)
Testa a leitura de 100% dos arquivos `.DB` e `.MB` de `BANCOS` + `Arquivo`, valida tipos/datas/PKs e gera `relatorio_migracao.txt`:
```powershell
.\TecnocrilMigrador\bin\Release\net48\TecnocrilMigrador.exe --dry-run
```

### 3. Criar o Schema e Migrar Todos os Dados para o MySQL
Cria o banco `tecnocril` + todas as 84 tabelas e importa `BANCOS` (`origem_arquivo = 0`) + registros históricos exclusivos de `Arquivo` (`origem_arquivo = 1`), consolidando `tabcodigos.DB` + `codigos.DB` em `sys_sequenciadores` e ajustando o `AUTO_INCREMENT` de todas as tabelas:
```powershell
.\TecnocrilMigrador\bin\Release\net48\TecnocrilMigrador.exe --init-schema --truncate
```

### 4. Opções Adicionais
- **Migrar apenas uma tabela:**
  ```powershell
  .\TecnocrilMigrador\bin\Release\net48\TecnocrilMigrador.exe --only com_pedidos --truncate
  ```
- **Exportar scripts `.sql` (sem conectar ao MySQL):**
  ```powershell
  .\TecnocrilMigrador\bin\Release\net48\TecnocrilMigrador.exe --export-sql .\dump_sql
  ```
- **Sobrescrever a connection string pela linha de comando:**
  ```powershell
  .\TecnocrilMigrador\bin\Release\net48\TecnocrilMigrador.exe --init-schema --truncate --conn "Server=localhost;Database=tecnocril;Uid=root;Pwd=1234;"
  ```

### 5. Diagnóstico de Órfãos e Foreign Keys
Após a carga completa, rode a **Parte 1** de `sql/02_foreign_keys_tecnocril.sql` no MySQL Workbench / HeidiSQL para verificar eventuais registros órfãos herdados do Paradox, e então aplique as `FOREIGN KEY`s da **Parte 2**.
