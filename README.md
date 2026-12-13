<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`dotnet/dotnet.csproj`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-polocbad.cmd` / `windows/paginas-amarillas-polocbad.ps1`, o el proyecto .NET: `dotnet/dotnet.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-polocbad.ps1 --list` · `windows\paginas-amarillas-polocbad.cmd` |
| Android (APK) | `android/paginas-amarillas-polocbad.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-polocbad.sh` | `bash termux/paginas-amarillas-polocbad.sh --install` · `bash termux/paginas-amarillas-polocbad.sh --list` · `bash termux/paginas-amarillas-polocbad.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas_amarillas_polocbad · GitLab: https://gitlab.com/BENDER_5000/paginas_amarillas_polocbad
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
