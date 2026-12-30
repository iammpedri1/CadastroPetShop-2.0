# Cadastro PetShop

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Programa para organizar o cadastro de donos e pets de um pet shop.

Status: projeto de estudo, para uso local.

## Funcionalidades

- Login com usuário e senha.
- Cadastro de donos, com conferência do CEP antes de salvar.
- Cadastro de pets ligados ao dono, com busca pelo nome do pet ou do dono.
- Foto do pet só para pré-visualização na tela, sem ficar salva.
- Relatórios de pets por dono e por espécie.

## Pré-requisitos

- Windows.
- .NET 10 SDK.
- MySQL local, com a estrutura de tabelas e um usuário de login já criados. O repositório não traz essa criação pronta.
- Os dados de acesso no código podem precisar de ajuste para a sua máquina. Não publique senhas reais.

## Como executar

```bash
git clone https://github.com/iammpedri1/CadastroPetShop-2.0.git
cd CadastroPetShop-2.0
dotnet run --project CadastroPetShop/CadastroPetShop.csproj
```

## Uso

Entre com seu usuário e senha. Cadastre um dono fictício, por exemplo "Maria Exemplo", e depois o pet "Rex" ligado a ela. Para encontrar o cadastro depois, busque pelo nome do pet ou do dono.

## Contribuição

Sugestões e relatos de problema são bem-vindos nas issues.

## Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.
