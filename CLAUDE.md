# Lista da parede

App de uma tela só para loja de material de construção: o cliente informa a medida da parede e recebe a lista de tijolos, cimento, cal e areia. O código fica em `App/` (ASP.NET Core MVC, .NET 8).

## Tela

- Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript.
- Sem Angular, sem outro framework e sem biblioteca nova.
- O visual segue o modelo de telas do Venda ERP que já está no projeto.

## O que não mexer

- Trabalhe só dentro da pasta `lista-da-parede`.
- Não altere nada em `App/VendaERP.Core/` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Em `App/Program.cs`, não altere as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`.
- Não abra o `appsettings.Local.json`.

## Como trabalhar

- O app já roda com `dotnet watch` na porta 5210. Não inicie outro.
- Não abra navegador: a página já fica aberta na prévia ao lado.
- Mude os arquivos pela edição normal, sem script no terminal.
- Não instale pacotes nem baixe programas.

## Dados de exemplo

- Com `DADOS_DE_EXEMPLO=1`, em desenvolvimento, os dados ficam só na memória.
- Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie. Nada que o salvamento use pode depender de cookie (antiforgery, sessão, TempData), e a página não pode bloquear a exibição em iframe.
- Fora desse modo, essa exceção não vale.

## Listas guardadas

- Banco do ERP pelo `DBAccess`, na coleção própria `DtoListaParede`. O cadastro de pessoas é só leitura.
- Data gravada em UTC e mostrada no horário de Brasília.
- Clique repetido em Guardar grava uma vez só (o `Id` da lista vem da tela).
- Testes de gravação só com a tela avisando "Dados de exemplo". Sem esse aviso, o app está no banco real.

## Regras do cálculo

A conta é feita no servidor, em C# (`App/Models/ListaParede.cs`).

- Entrada: largura, altura, quantidade de portas, de janelas e o tipo do tijolo.
- Tijolo 9×19×19: 25 por m². Bloco 14×19×39: 13 por m².
- Descontar 1,6 m² por porta e 1,5 m² por janela.
- 10% de perda, só nos tijolos.
- Por m²: 3 kg de cimento, 3 kg de cal e 0,02 m³ de areia.
- Cimento em saco de 50 kg, cal em saco de 20 kg, areia em lata de 18 litros, sempre para cima.
- A tela avisa que é estimativa e que o traço quem confirma é o pedreiro.
- No desenho (escolha do Claude): porta de 0,80 × 2,00 m e janela de 1,20 × 1,25 m.
