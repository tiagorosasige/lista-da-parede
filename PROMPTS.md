# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 19:13:16

Leia a pasta lista-da-parede. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para loja de material de construção: uma tela só, em que o cliente dá a medida da parede e sai com a lista de tijolos, cimento, cal e areia. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 19:14:39

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 19:15:29

Agora a página. Deixe só uma, abrindo direto no início, com o título Lista da Parede. Troque a barra cinza do modelo por um topo próprio, com o total de tijolos bem grande, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 19:17:43

Desenhe a tela. Uma parede de tijolos em SVG, na proporção da medida, com as fiadas desencontradas, a argamassa entre elas, a cota da largura embaixo e a cota da altura do lado. Uma porta e uma janela aparecem como vão. Do lado, a lista do material, cada item com um desenho pequeno: tijolo, saco de cimento, saco de cal e lata de areia. Cores: fundo branco, tijolo em terracota, texto em cinza bem escuro. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes.

## Pedido 5, 19/12/2026 às 19:21:28

Agora a conta, no servidor, em C#. Os campos são largura, altura, portas, janelas e o tipo do tijolo: 9 por 19 por 19, com 25 por metro quadrado, ou bloco 14 por 19 por 39, com 13. Tire 1,6 metro quadrado por porta e 1,5 por janela. Some 10% de perda nos tijolos. Por metro quadrado, use 3 quilos de cimento, 3 de cal e 0,02 metro cúbico de areia. Cimento em saco de 50 quilos, cal em saco de 20, areia em lata de 18 litros, sempre para cima. Escreva que é estimativa, e que o traço quem confirma é o pedreiro.

## Pedido 6, 19/12/2026 às 19:23:15

Grave no banco do ERP, em uma coleção própria, usando o DBAccess. Um botão Guardar salva a lista com a data, o cliente, as medidas e os materiais. O cliente vem do cadastro do ERP, só para leitura. Mostre as últimas listas embaixo, e o clique abre de novo. Um botão Imprimir deixa a lista em uma folha só. Clique repetido em Guardar conta uma vez só. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 19:26:03

Por último, crie um projeto Testes, pequeno e sem banco de dados: parede sem vão, parede com porta e janela, perda de 10%, sacos para cima e vão maior que a parede. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
