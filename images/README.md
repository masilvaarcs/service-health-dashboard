# 📸 Screenshots para o SHOWCASE — Service Health Dashboard

Projeto rodando em: **http://localhost:5096**

## Checklist de screenshots (tire em ordem)

| Arquivo       | O que capturar                                                              |
|---------------|-----------------------------------------------------------------------------|
| `img01.png`   | **Dashboard completo** — tela inteira com todos os cards de API visíveis   |
| `img02.png`   | **Cards de resumo** (topo) — Total, Online (verde), Degradado, Offline     |
| `img03.png`   | **Filtro ativo** — clique em "CEP" ou "Bancos" e capture só a área filtrada |
| `img04.png`   | **Detalhe de uma API** — hover/expansão mostrando sparkline de latência    |
| `img05.png`   | **Atualização em tempo real** — aguarde uma atualização automática e capture |

## Dicas

- Use **1280×720** ou maior, janela maximizada
- Tema **dark** já é o padrão do projeto — não precisa trocar
- Captura de tela: `Win + Shift + S` (recorte) ou `PrtScn` (tela cheia)
- Salve os arquivos **exatamente** com os nomes acima nesta pasta (`images/`)
- Após colocar todos os arquivos, execute: `Scripts\Generate-Showcase.ps1`

## Como rodar o projeto

```powershell
cd src/ServiceHealth.App
dotnet run --urls http://localhost:5096
# Acesse: http://localhost:5096
```
