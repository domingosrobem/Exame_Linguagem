# Sistema de Gestão de Empresa de Seguros

Aplicação Windows Forms (.NET 8, C#) com base de dados **MySQL**, desenvolvida
para Visual Studio 2026.

## Estrutura do projeto

```
SistemaSeguros/
├── SistemaSeguros.csproj
├── Program.cs
├── Database/
│   └── script_criacao_bd.sql        ← Script de criação da base de dados
├── Models/                          ← Classes de domínio (POCO)
│   ├── Apolice.cs                   ← classe ABSTRACTA
│   ├── ApoliceAutomovel.cs          ← herda Apolice
│   ├── ApoliceHabitacao.cs          ← herda Apolice
│   ├── ApoliceSaude.cs              ← herda Apolice
│   ├── Segurado.cs                  ← agrega Apolice (1..*)
│   ├── Sinistro.cs                  ← associa-se a Apolice (N..1); compõe Indemnizacao
│   └── Indemnizacao.cs              ← composta por Sinistro
├── DAL/                              ← Camada de acesso a dados (MySQL)
│   ├── ConexaoBD.cs
│   ├── SeguradoDAL.cs
│   ├── ApoliceDAL.cs
│   ├── SinistroDAL.cs
│   └── IndemnizacaoDAL.cs
├── Negocio/
│   └── GestorSeguros.cs             ← Classe central de regras de negócio
├── Relatorios/
│   └── PdfExportador.cs             ← Exportação para PDF (QuestPDF)
└── Forms/                            ← Interface Windows Forms
    ├── FormPrincipal.cs/.Designer.cs
    ├── FormSegurados.cs/.Designer.cs           (inclui editar/eliminar)
    ├── FormEmitirApolice.cs/.Designer.cs
    ├── FormListaApolices.cs/.Designer.cs       (inclui editar/eliminar/cancelar/PDF)
    ├── FormEditarApolice.cs/.Designer.cs       (novo: edição polimórfica de apólices)
    ├── FormRegistarSinistro.cs/.Designer.cs
    ├── FormGerirSinistros.cs/.Designer.cs
    ├── FormRenovacoes.cs/.Designer.cs
    └── FormRelatorioSinistros.cs/.Designer.cs  (inclui exportação PDF)
```

## Modelo de domínio (UML resumido)

```
                         Apolice (abstracta)
                              ▲
              ┌───────────────┼───────────────┐
       ApoliceAutomovel  ApoliceHabitacao  ApoliceSaude

Segurado  ◇──────(1..*)──────►  Apolice          (AGREGAÇÃO)
Sinistro  ────────(N..1)──────►  Apolice          (ASSOCIAÇÃO)
Sinistro  ◆──────(1..1)──────►  Indemnizacao      (COMPOSIÇÃO)

GestorSeguros  → coordena Segurado, Apolice, Sinistro, Indemnizacao
```

- **Herança**: `ApoliceAutomovel`, `ApoliceHabitacao` e `ApoliceSaude` herdam
  de `Apolice`, que é abstracta (não pode ser instanciada directamente) e
  define os métodos `CalcularPremioBase()` (abstracto) e
  `VerificarLimiteCobertura()` / `ProcessarRenovacao()` (virtuais).
- **Agregação** (Segurado ◇→ Apolice): o `Segurado` mantém uma lista de
  apólices, mas estas têm existência e ciclo de vida próprios na base de
  dados (não são eliminadas se o segurado desaparecer da memória).
- **Associação** (Sinistro → Apolice, N..1): cada `Sinistro` refere-se a
  exactamente uma `Apolice`, mas uma `Apolice` pode ter vários sinistros.
- **Composição** (Sinistro ◆→ Indemnizacao): a `Indemnizacao` só existe
  enquanto parte de um `Sinistro` — na base de dados isto é reforçado com
  `ON DELETE CASCADE` na FK `id_sinistro`.

## Funcionalidades implementadas

| Requisito | Onde está implementado |
|---|---|
| Emitir apólice de cada tipo | `GestorSeguros.EmitirApoliceAutomovel/Habitacao/Saude()` + `FormEmitirApolice` |
| Editar / Eliminar Segurado | `GestorSeguros.AtualizarSegurado/RemoverSegurado()` + `FormSegurados` (botões "Editar Selecionado" / "Eliminar Selecionado") |
| Editar / Eliminar / Cancelar Apólice | `GestorSeguros.AtualizarApolice/RemoverApolice/CancelarApolice()` + `FormListaApolices` + `FormEditarApolice` |
| Registar sinistro | `GestorSeguros.RegistarSinistro()` + `FormRegistarSinistro` |
| Calcular indemnização | `Sinistro.CalcularIndemnizacao()` + `GestorSeguros.CalcularEPersistirIndemnizacao()` + `FormGerirSinistros` |
| Verificar limite de cobertura | `Apolice.VerificarLimiteCobertura()` + `GestorSeguros.VerificarLimiteCobertura()` |
| Processar renovação | `Apolice.ProcessarRenovacao()` + `GestorSeguros.ProcessarRenovacaoApolice/EmLote()` + `FormRenovacoes` |
| Gerar relatório de sinistros | `GestorSeguros.GerarRelatorioSinistros/GerarResumoEstatistico()` + `FormRelatorioSinistros` (usa a view `vw_relatorio_sinistros`) |
| Exportar relatório de sinistros para PDF | `Relatorios/PdfExportador.ExportarRelatorioSinistros()` (QuestPDF) + botão "Exportar PDF" em `FormRelatorioSinistros` |
| Exportar lista de apólices para PDF | `Relatorios/PdfExportador.ExportarListaApolices()` (QuestPDF) + botão "Exportar PDF" em `FormListaApolices` |

### Regras de integridade na edição/eliminação

- **Segurado**: só pode ser eliminado se não tiver nenhuma apólice associada
  (protege a agregação `Segurado 1..* Apolice`). Caso contrário, a aplicação
  mostra uma mensagem explicando que é preciso eliminar/transferir as apólices
  primeiro.
- **Apólice**: só pode ser eliminada definitivamente se não tiver sinistros
  associados (protege a associação `Sinistro N..1 Apolice`). Se tiver
  histórico de sinistros, está disponível o botão **"Cancelar Apólice"**
  (soft-delete: muda o estado para `CANCELADA` sem apagar o registo nem o
  histórico).
- A edição de Apólice é **polimórfica**: o `FormEditarApolice` deteta o
  subtipo concreto (`ApoliceAutomovel`/`ApoliceHabitacao`/`ApoliceSaude`) e
  mostra apenas os campos relevantes desse tipo.

## Como configurar no Visual Studio 2026 (Windows)

### 1. Pré-requisitos
- Visual Studio 2026 com a carga de trabalho **".NET desktop development"**
- **MySQL Server** instalado (ex.: MySQL 8.x) e o **MySQL Workbench** (opcional, mas útil)
- .NET 8 SDK (normalmente já incluído no instalador do VS)
- Ligação à Internet na primeira compilação, para o NuGet restaurar os
  pacotes **MySql.Data** e **QuestPDF** (usado para gerar os PDFs)

### 2. Criar a base de dados
1. Abra o MySQL Workbench (ou a linha de comandos `mysql`).
2. Execute o ficheiro `Database/script_criacao_bd.sql`:
   ```bash
   mysql -u root -p < script_criacao_bd.sql
   ```
   Isto cria a base de dados `db_seguros`, todas as tabelas, a view de
   relatório e insere alguns dados de exemplo.

### 3. Abrir o projeto no Visual Studio
1. Abra a pasta `SistemaSeguros` em **Visual Studio 2026** (`Ficheiro → Abrir → Pasta`,
   ou crie uma solução `.sln` e adicione o `SistemaSeguros.csproj`).
2. O Visual Studio deve restaurar automaticamente o pacote NuGet
   **MySql.Data** (definido no `.csproj`). Se não restaurar sozinho, clique
   com o botão direito no projeto → **Restaurar Pacotes NuGet**.

### 4. Configurar a ligação ao MySQL
Edite `DAL/ConexaoBD.cs` e ajuste as credenciais:
```csharp
private const string SERVER = "localhost";
private const string PORTA = "3306";
private const string BASE_DADOS = "db_seguros";
private const string UTILIZADOR = "root";
private const string PASSWORD = "SuaPasswordAqui";   // <-- altere aqui
```

### 5. Executar
Prima **F5**. O `FormPrincipal` testa a ligação à base de dados ao abrir;
se houver erro de credenciais, aparece um aviso a indicar para rever
`ConexaoBD.cs`.

## Fluxo típico de utilização
1. **Gerir Segurados** → registar um novo cliente. Para editar ou eliminar,
   selecione a linha na grelha (ou faça duplo-clique) e use os botões
   **"Editar Selecionado"** / **"Eliminar Selecionado"**. A eliminação é
   bloqueada se o segurado já tiver apólices.
2. **Emitir Apólice** → escolher o segurado, o tipo (Automóvel / Habitação /
   Saúde), preencher os dados específicos e clicar em **Calcular** para obter
   uma sugestão de prémio (ou inserir manualmente) e depois **Emitir Apólice**.
3. **Consultar Apólices** → listagem com filtro por tipo. Os botões
   **Editar**, **Eliminar** e **Cancelar Apólice** permitem gerir cada
   apólice; **Exportar PDF** gera um documento com a listagem actual
   (respeitando o filtro aplicado).
4. **Registar Sinistro** → escolher a apólice, indicar data, descrição e
   valor reclamado.
5. **Gerir Sinistros / Indemnizações** → seleccionar o sinistro, indicar a
   franquia (%) e **Calcular Indemnização** (respeita sempre o limite de
   cobertura da apólice); depois **Aprovar** ou **Rejeitar**.
6. **Processar Renovações** → lista apólices a expirar dentro de N dias;
   permite renovar uma de cada vez ou em lote.
7. **Relatório de Sinistros** → vista agregada com filtro por período,
   resumo estatístico (totais e distribuição por estado) e botão
   **Exportar PDF**, que gera um documento A4 paisagem com o resumo e a
   tabela detalhada, pronto para impressão/partilha.

## Notas técnicas
- A hierarquia `Apolice` é persistida com o padrão **Table per Hierarchy**
  (uma única tabela `apolice` com coluna discriminadora `tipo_apolice` e
  colunas específicas de cada subtipo, NULL quando não aplicável). Isto
  simplifica bastante as queries no MySQL mantendo a herança no modelo OO.
- Todas as queries usam `MySqlCommand` parametrizado (proteção contra SQL
  Injection).
- O `GestorSeguros` é a única classe que as `Forms` devem chamar — concentra
  toda a lógica de negócio e validações, mantendo a separação de camadas
  (Models / DAL / Negocio / Forms).
- A exportação para PDF usa a biblioteca **QuestPDF** (`Relatorios/PdfExportador.cs`),
  com licença *Community* (gratuita para pequenas empresas/uso não comercial —
  ver [questpdf.com/license](https://www.questpdf.com/license/) para os
  limites de faturação aplicáveis). Se a empresa ultrapassar esses limites,
  basta adquirir uma licença comercial da QuestPDF; o resto do código não muda.
