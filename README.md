# Cadastro PetShop

Aplicativo desktop em C# com Windows Forms para cadastrar donos e pets de um pet shop, com os dados salvos em um banco MySQL local.

## O que ele faz

- Login com usuário e senha, conferindo a senha pelo hash BCrypt guardado no banco.
- Cadastro, alteração e exclusão de donos (nome, CPF, telefone, e-mail e CEP), com conferência do CEP na API do ViaCEP antes de salvar.
- Cadastro, alteração e exclusão de pets ligados ao dono (nome, idade, porte, sexo, espécie, cor, raça, vacina contra raiva, castração e doenças), com busca pelo nome do pet ou do dono e escolha de foto só para pré-visualização na tela (a foto não é salva).
- Relatórios de pets por dono e de quantidade de pets por espécie.

## Tecnologias

- C# e Windows Forms (.NET 10)
- MySQL, acessado com o pacote MySql.Data
- BCrypt.Net-Next para o hash da senha de login
- API do ViaCEP para conferir o CEP

## Como rodar

É um programa para Windows. Você precisa do Visual Studio com a carga de trabalho de desenvolvimento desktop do .NET (ou do SDK do .NET 10) e de um MySQL rodando na sua máquina.

O banco e as tabelas (`usuarios`, `donos` e `pets`) precisam já existir no MySQL, porque o repositório não traz o script de criação. Também é preciso ter um usuário cadastrado na tabela `usuarios`, com a senha salva como hash BCrypt, para conseguir entrar.

Antes de rodar, ajuste as conexões com o MySQL no código (elas estão em mais de um arquivo) para o seu ambiente e não publique credenciais reais. Depois abra `CadastroPetShop.sln` no Visual Studio e execute o projeto `CadastroPetShop`, ou rode pelo terminal:

```powershell
dotnet run --project CadastroPetShop\CadastroPetShop.csproj
```
