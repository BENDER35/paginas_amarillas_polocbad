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

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Qué incluye (cuando aplica)
- `*-lowres-linux-x86_64.zip` / `.tar.gz`: paquete portable para Linux (incluye scripts `.py`/`.sh`, `.jar` Java si existe, y datos). Funciona en PCs antiguos con Linux 32/64-bit y pocos recursos.
- `*_lowres_amd64.deb`: paquete Debian/Ubuntu (amd64) que instala el contenido en `/opt/<app>/` y un lanzador en `/usr/local/bin/`.
- Para repos con Java: se incluye JAR ejecutable (`java -jar ...`) compatible con JRE 8+ (apto para equipos antiguos).
- Para repos con Python: script ejecutable con Python 3 (sin dependencias pesadas).
- Para repos con .NET: se incluye código fuente y se recomienda la build framework-dependent para bajo consumo; binarios self-contained solo en arquitecturas soportadas.

### Recomendaciones para equipos antiguos / bajos recursos
- Linux: usar el `.deb` o el `.tar.gz` portable. Preferir el JAR/script (mínimo consumo de RAM).
- Windows antiguo: usar el `.jar` con JRE 8+ o el `.exe` si se incluye.
- Evitar ejecutar varias búsquedas en paralelo; usar `--help` para opciones de límite.
- No requiere GPU ni servicios en segundo plano.
