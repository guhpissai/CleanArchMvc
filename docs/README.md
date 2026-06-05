Arquitetura — instruções para gerar PNG do diagrama Mermaid

Arquivos:

- `architecture.mmd` — diagrama Mermaid (MermaidJS source)

Gerar PNG localmente (recomendado):

1. Usando `npx` (sem instalação global):

```powershell
npx @mermaid-js/mermaid-cli -i docs/architecture.mmd -o docs/architecture.png
```

2. Instalando globalmente (opcional):

```powershell
npm install -g @mermaid-js/mermaid-cli
mmdc -i docs/architecture.mmd -o docs/architecture.png
```

Observações:

- Requer Node.js e npm instalados.
- No Linux/macOS, use o mesmo comando em shell/terminal (sem `powershell` specific).
- O arquivo resultante será `docs/architecture.png`.

Script PowerShell de exemplo: `scripts\render-diagram.ps1` (opcional).
