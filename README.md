# jellyfin-plugin-onepace — port para Jellyfin 10.11.6

Plugin de metadatos y carátulas para el proyecto [One Pace](https://onepace.net/).  
Port del original de [jwueller](https://github.com/jwueller/jellyfin-plugin-onepace) adaptado a la API de **Jellyfin 10.11.x**.

---

## Cambios respecto al original (compatibilidad 10.11)

| Área | Original (10.8/10.9) | Esta versión (10.11.6) |
|---|---|---|
| Paquetes NuGet | `Jellyfin.Controller ~10.8` | `Jellyfin.Controller 10.11.6` |
| Target Framework | `net6.0` | `net8.0` |
| Registro de servicios | `IServerEntryPoint` (obsoleto) | `IPluginServiceRegistrator` |
| HTTP clients | `HttpClient` manual | `IHttpClientFactory` (named clients) |
| Regex | `new Regex(...)` | `[GeneratedRegex]` source generators |
| PersonInfo.Type | `string` setter (eliminado 10.9) | No se usa (no afecta a este plugin) |
| Base de datos | Raw SQLite | EF Core (no afecta a providers) |

---

## Requisitos

- .NET 8 SDK
- Jellyfin 10.11.6 (no compatible con versiones anteriores a 10.10)

---

## Compilar

```bash
chmod +x build.sh
./build.sh
```

El DLL se genera en `dist/JWueller.Jellyfin.OnePace.dll`.

---

## Instalar

1. **Para Jellyfin.**

2. Crea la carpeta del plugin:

   **Linux nativo / macOS**
   ```bash
   mkdir -p ~/.local/share/jellyfin/plugins/OnePace_3.0.0.0
   ```

   **Docker (`jellyfin/jellyfin` o `linuxserver/jellyfin`)**
   ```bash
   mkdir -p /path/to/jellyfin/config/plugins/OnePace_3.0.0.0
   ```

   **Windows**
   ```
   %APPDATA%\Jellyfin\plugins\OnePace_3.0.0.0\
   ```

3. Copia el DLL:
   ```bash
   cp dist/JWueller.Jellyfin.OnePace.dll ~/.local/share/jellyfin/plugins/OnePace_3.0.0.0/
   ```

4. **Arranca Jellyfin.**

5. Ve a **Dashboard → Plugins** — deberías ver "One Pace" en la lista.

---

## Organizar tu biblioteca

Para que el plugin reconozca los archivos, deben seguir la convención de nombres de One Pace:

```
One Pace/
├── [One Pace][1-3] Romance Dawn [1080p][HASH]/      ← carpeta de arco
│   ├── [One Pace][1] Romance Dawn 01 [1080p][HASH].mkv
│   ├── [One Pace][1] Romance Dawn 02 [1080p][HASH].mkv
│   └── [One Pace][1] Romance Dawn 03 [1080p][HASH].mkv
├── [One Pace][4-7] Orange Town [1080p][HASH]/
│   └── ...
```

En Jellyfin:
- Crea una biblioteca de tipo **Series**.
- Activa el proveedor de metadatos **One Pace** (y desactiva TheTVDB/TheMovieDB para esta biblioteca para evitar conflictos).

---

## Créditos

- Plugin original: [jwueller/jellyfin-plugin-onepace](https://github.com/jwueller/jellyfin-plugin-onepace) — GPL-3.0
- Datos y carátulas: [onepace.net](https://onepace.net/)
