# Atlas Comex — Backend

API ASP.NET Core com SQL Server e Entity Framework Core em abordagem **Database First**. O esquema do banco é mantido pelos scripts SQL; os modelos em `AtlasComex.Infrastructure/Models` e o contexto são gerados a partir do banco.

## Estrutura

- `Controllers/`: endpoints de processos, importadores, documentos e rascunhos DUIMP.
- `Dtos/`: formatos de entrada e saída da API, separados por funcionalidade.
- `Services/Integracoes/`: consulta de CNPJ na BrasilAPI, com fallback para ReceitaWS.
- `AtlasComex.Infrastructure/`: entidades geradas e `AtlasComexContext`.
- `Scripts do SQL Server1/`: scripts numerados do banco, incluídos na solução SQL do SSMS.
- `storage/`: arquivos enviados em desenvolvimento; a pasta é local e ignorada pelo Git.

## Preparar e executar

Execute na raiz do repositório, no PowerShell:

```powershell
dotnet restore .\atlas-back-end.slnx
dotnet build .\atlas-back-end.csproj
dotnet user-secrets set "ConnectionStrings:AtlasComex" 'Server=MARCUS\SQLEXPRESS;Database=AtlasComex;Trusted_Connection=True;TrustServerCertificate=True;' --project .\atlas-back-end.csproj
dotnet run --project .\atlas-back-end.csproj
```

O Swagger fica em `http://localhost:5034/swagger` quando a API usa a porta local 5034. Em outro ambiente, configure `ConnectionStrings__AtlasComex` como variável de ambiente. Não coloque credenciais em `appsettings*.json` nem as envie ao Git.
O projeto da API compila também `AtlasComex.Infrastructure` pela referência entre projetos. Pare a API com `Ctrl+C` antes de compilar se o Windows informar que uma DLL está em uso.

## Banco Database First

Para uma base nova, execute uma única vez os scripts `001` a `010`, em ordem, pela solução `Scripts do SQL Server1.slnx`. O `001` cria o banco usando os caminhos padrão da instância. O `009` corrige os status antigos dos documentos e pode ser reaplicado. O `010` remove `NomeFantasia`; se houver valores preenchidos, ele interrompe a execução para evitar perda silenciosa de dados. Não execute novamente os scripts de criação em um banco existente; use apenas a atualização correspondente.

Depois de alterar o esquema no SSMS, gere novamente entidades e contexto com `dotnet ef dbcontext scaffold`, revise o diff e compile. Não edite manualmente os arquivos gerados para mudanças de esquema; ajuste o banco e faça novo scaffold.

## Escopo atual

Estão implementados os endpoints de processos e importadores, consulta de CNPJ, upload/listagem/download e revisão de documentos, além da leitura e gravação do rascunho DUIMP com carga e itens. O envio ao Portal Único, consultas Mercante/MANTRA, extração por IA, cálculo tributário, autenticação/permissões e armazenamento em nuvem ainda dependem de integração e configuração próprias; a API atual não deve ser tratada como pronta para produção nesses pontos.
