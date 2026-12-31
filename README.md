# Cadastro PetShop

[![Licença: MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue.svg)](LICENSE)

Programa para organizar o cadastro de donos e pets de um pet shop.

## Funcionalidades

- Login com usuário e senha.
- Cadastro de donos, com conferência do CEP.
- Cadastro de pets ligados ao dono, com busca por nome do pet ou do dono.
- Foto do pet só para pré-visualização, sem ficar salva.
- Relatórios de pets por dono e por espécie.

## Como executar

Precisa de Windows, .NET 10 SDK e MySQL local, com a estrutura de tabelas e um usuário de login já criados (o repositório não traz essa criação); os dados de acesso ficam em `CadastroPetShop/Properties/Conexao.cs`.

```bash
git clone https://github.com/iammpedri1/CadastroPetShop-2.0.git
cd CadastroPetShop-2.0
dotnet run --project CadastroPetShop/CadastroPetShop.csproj
```

## Uso

Maria Silva é a dona do Rex: a busca por "Rex" mostra o pet junto do cadastro dela.

## Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE).
