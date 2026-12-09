# Sistema de Gestão de Distribuidora
Sistema desenvolvido em C# utilizando técnicas de Programação Orientada a Objetos para simular e resolver um problema de Gestão de Distribuidora.

O projeto foi desenvolvido como um exercício prático de aplicação dos conceitos de POO, modelagem UML, organização de responsabilidades e utilização das coleções do .NET.

## 1. Sobre o Projeto

Uma pequena distribuidora comercial enfrenta dificuldades para administrar suas operações devido ao controle manual de clientes, produtos, estoque e pedidos. Esse processo pode ocasionar informações duplicadas, erros nas movimentações de estoque e dificuldades na consulta e administração dos pedidos.

Diante desse cenário, foi proposto o desenvolvimento de um sistema que centralizasse essas operações, permitindo que os funcionários realizassem cadastros, consultas, movimentações de estoque e gerenciamento de pedidos por meio de um menu interativo no console.

### Objetivo

Desenvolver uma aplicação funcional que atenda às necessidades operacionais de uma distribuidora, aplicando os princípios da Programação Orientada a Objetos e utilizando estruturas de dados do .NET para organizar e manipular as informações.

## 2. Levantamento de Requisitos

O desenvolvimento começou pela análise do problema apresentado no desafio, identificando as necessidades da empresa, as funcionalidades esperadas e as regras que deveriam ser respeitadas pelo sistema.

Para organizar essas informações, foram utilizadas as seguintes etapas:

- **Análise do cenário:** identificação dos problemas enfrentados pela distribuidora e das necessidades que o sistema deveria atender.
- **Identificação das funcionalidades:** definição das operações necessárias para o gerenciamento de clientes, produtos, estoque e pedidos.
- **Documentação dos requisitos:** organização das funcionalidades em requisitos funcionais, utilizando identificadores para facilitar sua consulta.
- **Modelagem do sistema:** identificação das principais entidades, seus relacionamentos e as responsabilidades de cada parte da aplicação.

### Requisitos Funcionais

| ID | Descrição |
|---|---|
| RF01 | O sistema deve permitir o cadastro de clientes, produtos e pedidos. |
| RF02 | O sistema deve registrar e administrar pedidos, incluindo seus respectivos produtos e quantidades. |
| RF03 | O usuário deve poder controlar o estoque dos produtos, adicionando ou retirando quantidades quando necessário. |
| RF04 | O controle de estoque deve ser realizado após a consulta dos produtos pelo usuário. |
| RF05 | Os produtos devem ser organizados por categorias. |
| RF06 | O usuário deve poder consultar produtos, pedidos e seus respectivos itens. |
| RF07 | O sistema deve permitir a consulta dos itens de um pedido por meio de seu ID. |
| RF08 | O usuário deve poder cancelar um pedido. |
| RF09 | O sistema não deve aceitar informações duplicadas. |
| RF10 | Cada cliente, produto e pedido deve possuir um ID incremental, gerado pelo próprio sistema. |
| RF11 | O sistema deve apresentar um menu interativo com opções de cadastro, consulta, cancelamento de pedidos e encerramento da aplicação. |

## 3. Modelagem UML

Após o levantamento dos requisitos, foi realizada a modelagem do sistema utilizando diagramas UML (Unified Modeling Language), com o objetivo de representar visualmente suas funcionalidades e sua estrutura.

Foram utilizados dois diagramas principais:

### 3.1 Diagrama de Casos de Uso

Representa as funcionalidades disponíveis para o usuário e sua interação com o sistema.

<p align="center">
  <img src="Diagramas UML/UseCase_Distribuidora.png" width="600"/>
</p>

### 3.2 Diagrama de Classes

Representa a estrutura lógica da aplicação, destacando as entidades, os serviços e os relacionamentos entre os principais componentes.

<p align="center">
  <img src="Diagramas UML/Diagrama_Classes_Distribuidora.png" width="600"/>
</p>

*Os diagramas representam a organização lógica do projeto. Os nomes apresentados podem ser ajustados para corresponder exatamente aos nomes das classes e métodos da implementação.*

## 4. Implementação e Arquitetura

O sistema foi desenvolvido exclusivamente com **C#**, utilizando uma aplicação de console e armazenamento de dados em memória durante a execução.

A organização do código foi baseada na separação entre **Entidades** e **Serviços**, buscando manter cada classe responsável por suas próprias funções.

### 4.1 Entidades

As entidades representam os principais elementos do domínio da distribuidora.

Cada entidade possui seus próprios atributos e comportamentos, sendo responsável por manter as informações e as regras diretamente relacionadas ao seu objeto.

Principais entidades:

- **Cliente:** representa os clientes cadastrados no sistema.
- **Produto:** representa os produtos comercializados, incluindo suas categorias e informações de estoque.
- **Pedido:** representa os pedidos realizados pelos clientes.
- **ItemPedido:** representa os produtos e suas respectivas quantidades dentro de um pedido.

### 4.2 Serviços

Os serviços concentram as operações responsáveis pelo gerenciamento das entidades e pela execução das regras de negócio.

Essa separação evita concentrar todas as responsabilidades em uma única classe, facilitando a organização e a manutenção do código.

As responsabilidades dos serviços incluem:

- Realizar cadastros e consultas.
- Validar informações antes de efetuar operações.
- Gerenciar pedidos e seus respectivos itens.
- Controlar as movimentações de estoque.
- Realizar o cancelamento de pedidos.
- Impedir operações que violem as regras estabelecidas pelo sistema.

### 4.3 Programação Orientada a Objetos

Durante o desenvolvimento, foram aplicados os seguintes conceitos:

- **Classes e Objetos:** utilizados para representar os elementos do domínio e criar suas respectivas instâncias.
- **Encapsulamento:** utilizado para proteger os dados dos objetos e controlar o acesso às suas informações e operações.
- **Abstração:** aplicada na representação dos elementos essenciais do negócio, evitando expor detalhes desnecessários.
- **Separação de Responsabilidades:** organização das classes em Entidades e Serviços, mantendo os dados e comportamentos do domínio separados das operações de gerenciamento.
- **Tratamento de Exceções:** utilizado para lidar com situações inesperadas e impedir que erros comprometam o fluxo de execução da aplicação.

**Herança e Polimorfismo:** esses conceitos não foram aplicados porque não houve necessidade de estabelecer hierarquias entre as entidades ou comportamentos polimórficos para atender aos requisitos do projeto. A implementação priorizou uma estrutura simples e adequada às necessidades identificadas.

## 5. Coleções do .NET

O projeto utiliza três estruturas de dados obrigatórias do .NET para armazenar e manipular as informações em memória.

| Coleção | Finalidade |
|---|---|
| `HashSet<T>` | Armazenar elementos únicos, auxiliando no controle de duplicidades. |
| `Dictionary<TKey, TValue>` | Organizar informações por meio de pares de chave e valor, facilitando o acesso aos elementos por identificadores. |
| `List<T>` | Armazenar sequências de elementos, permitindo organizar e percorrer os dados, como os itens de um pedido. |

### 5.1 Equals() e GetHashCode()

Também foram implementados os métodos `Equals()` e `GetHashCode()` nas entidades utilizadas nas coleções que dependem de comparação e identificação de objetos.

Esses métodos permitem definir como os objetos devem ser comparados, garantindo que as coleções reconheçam corretamente a igualdade entre instâncias e evitando problemas na identificação de elementos duplicados.

Essa implementação foi especialmente importante para compreender o funcionamento de coleções baseadas em hash, como `HashSet<T>`, e a relação entre igualdade e códigos hash no .NET.

## 6. Tecnologias e Recursos Utilizados

- **Linguagem:** C#
- **Plataforma:** .NET
- **Paradigma:** Programação Orientada a Objetos
- **Interface:** Aplicação de console
- **Armazenamento:** Memória durante a execução
- **Coleções:** `HashSet<T>`, `Dictionary<TKey, TValue>` e `List<T>`
- **Modelagem:** Diagramas UML de Casos de Uso e Classes

## 7. Restrições do Projeto

Para manter o foco nos conceitos de C# e Programação Orientada a Objetos, foram estabelecidas as seguintes restrições:

- Não utiliza banco de dados.
- Não utiliza APIs ou serviços externos.
- Não possui interface gráfica.
- Não utiliza frameworks de desenvolvimento web.
- Todos os dados são armazenados em memória e permanecem disponíveis somente durante a execução da aplicação.

Consequentemente, as informações cadastradas são perdidas quando o programa é encerrado.

## 8. Como Executar

### Pré-requisitos

- Ter o SDK do .NET instalado.
- Ter o repositório clonado em sua máquina.

### Executando a aplicação

1. Clone o repositório:

```bash
git clone URL_DO_REPOSITORIO
```

2. Entre na pasta do projeto:

```bash
cd NOME_DA_PASTA
```

3. Execute a aplicação:

```bash
dotnet run
```

A aplicação será iniciada no console, apresentando o menu de opções para interação com o sistema.

## 9. Aprendizados e Objetivos de Desenvolvimento

Este projeto teve como principal objetivo consolidar os conhecimentos de C# e Programação Orientada a Objetos por meio da construção de uma aplicação que simula necessidades de um cenário comercial.

Durante o desenvolvimento, foram trabalhados conhecimentos importantes para a construção de sistemas, como:

- Análise e documentação de requisitos.
- Modelagem de sistemas utilizando UML.
- Identificação de entidades e definição de responsabilidades.
- Organização de classes em Entidades e Serviços.
- Aplicação de encapsulamento e abstração.
- Manipulação de coleções do .NET.
- Implementação de igualdade personalizada com `Equals()` e `GetHashCode()`.
- Tratamento de exceções e validação de regras de negócio.
- Desenvolvimento de aplicações interativas com C#.

O projeto representa uma aplicação prática dos conceitos estudados, demonstrando a capacidade de analisar um problema, estruturar uma solução e implementá-la utilizando os recursos da linguagem C#.

---

**Projeto desenvolvido para fins de estudo e prática de Programação Orientada a Objetos em C#.**
