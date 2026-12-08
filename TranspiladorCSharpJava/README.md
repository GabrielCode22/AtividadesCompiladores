# Transpilador C# → Java — protótipo 0.1

Projeto de Compiladores e Paradigmas de Programação. Implementação em C# com análise léxica por expressões regulares, análise sintática descendente recursiva, AST e geração de Java. O gerador também realiza algumas verificações de tipos e declarações.

## Dependências

- SDK .NET 8 (ou SDK compatível com o alvo `net8.0`).
- JDK (para compilar e executar o Java produzido; JDK 17 é suficiente).

Na pasta `TranspiladorCSharpJava`:

```cmd
dotnet build src
dotnet run --project src -- exemplos\entrada.cs --tokens
dotnet run --project src -- exemplos\entrada.cs --ast
dotnet run --project src -- exemplos\entrada.cs saida
javac -encoding UTF-8 saida\Programa.java
java -cp saida Programa
```

Saída Java esperada:

```text
Resultado:
30
15.5
Programa finalizado
```

Testes de rejeição (o processo deve retornar código 1):

```cmd
dotnet run --project src -- exemplos\erro_lexico.cs saida
dotnet run --project src -- exemplos\erro_sintatico.cs saida
dotnet run --project src -- exemplos\erro_semantico.cs saida
```

## Escopo implementado no código

- Um programa com uma classe e um método `static void Main()` sem parâmetros; `using System;` opcional, modificador `public` opcional.
- Tipos `int`, `double`, `bool` e `string`, com literais inteiros decimais, reais com ponto decimal, booleanos e strings comuns.
- Identificadores ASCII (letras, dígitos e `_`, sem dígito inicial); comentários `//` e `/* ... */`.
- Declaração de uma variável por comando, inicialização opcional, atribuição simples, `Console.WriteLine` com uma expressão.
- `+`, `-`, `*`, `/`, `%`, comparações, `&&`, `||`, `!` e parênteses. Concatenação de duas strings e comparação de strings por conteúdo. Precedência e associatividade preservadas.
- `if` e `else` com chaves obrigatórias, aninháveis.
- Algumas verificações de tipos, nomes e escopos; não é um verificador semântico completo.

## Gramática simplificada (EBNF)

```text
programa    = [ "using" "System" ";" ] [ "public" ] "class" id
              "{" [ "public" ] "static" "void" "Main" "(" ")" bloco "}" EOF ;
bloco       = "{" { comando } "}" ;
comando     = tipo id [ "=" expr ] ";"
            | id "=" expr ";"
            | "Console" "." "WriteLine" "(" expr ")" ";"
            | "if" "(" expr ")" bloco [ "else" bloco ] ;
tipo        = "int" | "double" | "bool" | "string" ;
expr        = ou ;
ou          = e { "||" e } ;
e           = igualdade { "&&" igualdade } ;
igualdade   = relacao { ( "==" | "!=" ) relacao } ;
relacao     = soma { ( "<" | "<=" | ">" | ">=" ) soma } ;
soma        = produto { ( "+" | "-" ) produto } ;
produto     = unario { ( "*" | "/" | "%" ) unario } ;
unario      = ( "!" | "+" | "-" ) unario | primario ;
primario    = id | inteiro | real | texto | "true" | "false" | "(" expr ")" ;
```

`[ ]` indica uma parte opcional e `{ }` indica repetição. Aspas delimitam terminais. `EOF` é o fim da entrada. O parser utiliza o token corrente para escolher as produções e não usa geradores externos.

## Conversão para Java

`string` → `String`, `bool` → `boolean`, `Main()` → `main(String[] args)`, `Console.WriteLine` → `System.out.println`. As expressões binárias são parentetizadas para conservar a precedência. A igualdade de strings usa `java.util.Objects.equals`; a impressão de booleanos mantém `True` e `False` do C#.

## Limitações da versão inicial

Ainda não suporta entrada padrão, repetição, funções adicionais, parâmetros, arrays, namespaces, interpolação, casts, literais com sufixos, concatenação entre string e número, incremento/decremento ou todo o C#. A verificação de inicialização definitiva, de todos os identificadores reservados e das diferenças numéricas/culturais entre as plataformas não é completa. O resultado de impressão de reais pode depender da cultura do C# e do formato numérico. A entrada deve pertencer ao subconjunto apresentado e ser um programa C# válido.

## Próximas etapas

Entrada padrão, laços, declaração/chamada de funções com parâmetros e testes com os exemplos da primeira unidade. O código deverá ser compilado e testado no .NET antes de apresentá-lo como demonstrado.
