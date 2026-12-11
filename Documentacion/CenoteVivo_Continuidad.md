> Actualización del 12 de noviembre de 2026. El cenote de la escena principal fue sustituido por el FBX. Lee primero [Cambio_FBX_20261112.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Cambio_FBX_20261112.md). El contenido siguiente conserva la revisión histórica del 11 de noviembre.

# Cenote Vivo — documentación y continuidad del proyecto

**Revisión: 11 de noviembre de 2026.** Este documento permite aprender el proyecto y continuarlo desde otro chat o con otra IA. Describe los archivos **actualmente guardados en disco**, sus rutas y cómo se conectan. Las pruebas de Unity citadas proceden de informes anteriores, con fecha; durante esta revisión documental no se ejecutó Play ni se generó un APK.

## 1. Entender el proyecto en cinco minutos

**Cenote Vivo** es una experiencia educativa de exploración de un cenote de Yucatán. Su objetivo es mostrar el valor del ecosistema y los efectos visuales del daño y la contaminación. Está dirigido a presentaciones académicas y, como objetivo de distribución, teléfonos Android económicos.

La aplicación tiene cuatro pantallas: **Inicio, Objetivo, Créditos y Explorador**. Todas viven en una misma escena. El menú activa y desactiva objetos; no carga una escena diferente al entrar al cenote.

La escena que debes abrir para continuar el trabajo habitual es:

[Assets/Scenes/CenoteVivo_Peces.unity](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Scenes/CenoteVivo_Peces.unity)

En el explorador puedes seleccionar tres estados ambientales, tres perspectivas de una sola cámara y un recorrido de luz diurna a nocturna. Los peces se animan proceduralmente. Al llegar la noche se encienden cuatro faroles cálidos.

También existe una **escena HD independiente**, con geometría e iluminación más costosas. Su permiso de calidad no se extiende al proyecto móvil. La escena HD no tiene integrado el menú ni los controles ambientales de la principal.

Los estados son **representaciones educativas ilustrativas**, sin porcentajes científicos de daño. La intención inicial de realidad aumentada no equivale a una implementación AR completa: el manifiesto actual no declara AR Foundation ni ARCore XR Plugin. El anclaje de plantas y faroles descrito aquí es geométrico; no es un sistema de anclajes AR.

### Orden recomendado para aprenderlo

1. Abre la escena principal y reconoce `CanvasPrincipal`, `ControlesCenote` y `CenoteVivoRoot`.
2. Lee `MenuCenote.cs`: explica cómo se entra y se sale del explorador.
3. Lee `CardumenCenote.cs` y `AmbienteCenote.cs`: explican los estados del ecosistema.
4. Lee `CicloDiaNocheCenote.cs` y `VistasProfilerCenote.cs`: explican luz y vistas.
5. Consulta UI, shaders y herramientas del Editor cuando necesites modificar esas áreas.

### Documentos que acompañan esta guía

| Documento | Para qué sirve |
|---|---|
| [Inicio_Nuevo_Chat.txt](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Inicio_Nuevo_Chat.txt) | Texto breve para pegar en otro chat; contiene las rutas y restricciones importantes. |
| [Funciones_y_Scripts.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Funciones_y_Scripts.md) | Catálogo de **181 métodos y constructores de los 23 scripts propios**, con firma, explicación y enlace a la línea de código. |
| [Mapa_Escenas.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Mapa_Escenas.md) | Árbol serializado de principal y HD, referencias externas sin expandir, componentes propios, valores y destinos de botones. |
| [Inventario_Assets.csv](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Inventario_Assets.csv) | **373 archivos** de Assets, sin duplicar `.meta`: ruta absoluta/relativa, grupo, tipo, tamaño, GUID, referencias directas y SHA-256. Incluye también los recursos históricos y TMP. |
| [Datos_Revision.json](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Datos_Revision.json) | Versiones, dependencias y conteos de la revisión; útil para una IA o comparación posterior. |

Los enlaces usan rutas absolutas de esta computadora. Si trasladas el proyecto, cambia el prefijo de ruta. Los nombres relativos que aparecen como etiquetas de archivo siguen indicando su ubicación dentro del proyecto.

## 2. Direcciones principales

| Qué buscas | Dirección absoluta |
|---|---|
| Proyecto Unity | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout` |
| Esta documentación | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion` |
| Recursos propios de Cenote Vivo | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo` |
| Escenas | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Scenes` |
| Configuración del proyecto | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProjectSettings` |
| Dependencias | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Packages/manifest.json` y `packages-lock.json` |
| Guías, capturas y respaldos del chat anterior | `/home/coque/Documents/Codex/2026-10-22/new-chat/outputs` |
| Documento de continuidad anterior, del 27 de octubre | `/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/CenoteVivo_Continuidad_NuevoChat.md` |
| Modelos originales | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Prefabs` |
| Texturas originales | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Textures` |
| Perfiles gráficos generales | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Settings` |
| Capturas guardadas dentro del proyecto | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Screenshots` |
| Respaldos adicionales dentro del proyecto | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Respaldos` |
| Carpeta reservada para capturas del Profiler | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProfilerCaptures` — sin archivos encontrados en esta revisión. |
| Carpeta de resultados de build | `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/build` — solo se encontró `outputs/logs/unity---stop-build.log`; no un APK. |

### Cómo leer las carpetas de CenoteVivo

| Carpeta dentro de `Assets/CenoteVivo` | Función |
|---|---|
| `Scripts` | Seis controladores principales de ejecución. |
| `UI/Scripts` | Tema visual, estilo de botón, aparición de pantallas e icono día/noche. |
| `UI/Sprites` | Iconos blancos, fondos redondeados, bordes, gradiente y captura real del cenote. |
| `UI/Prefabs` | Plantillas reutilizables de botón secundario y tarjeta. |
| `UI/TemaCenote.asset` | Paleta, fuente y sprites compartidos del diseño. |
| `UI/IconosCenote.spriteatlas` | Atlas de iconos y fondos pequeños. |
| `Resources/UI` | Logo Marista y recurso redondeado de una versión anterior de la UI. |
| `Prefabs` | Prefab del pez con sus LOD. |
| `Meshes` | Mallas normalizadas de peces y un recurso histórico de rayos. |
| `Materials` | Variantes de peces y materiales iniciales/históricos. |
| `Shaders` | Shaders móviles de roca, vegetación, peces y agua. |
| `Remodelado` | Cavidad, túneles, borde, agua y vegetación base del cenote actual. |
| `Estalactitas` | Malla normalizada, material y doce racimos combinados. |
| `Ambiente` | Materiales de los tres estados, dosel/lianas y escombros. |
| `DiaNoche` | Cielo procedural, Shader Graph emisivo, materiales de faroles, terreno exterior y perfil de volumen. |
| `Anclajes` | Dieciséis meshes estáticas que conectan plantas con roca o tallos. |
| `AltaCalidad` | Recursos exclusivos, shaders, perfil gráfico y controlador de la escena HD. |
| `Editor` | Doce herramientas de edición, generación y QA; se excluyen del jugador. |

Fuera de esa carpeta, `Assets/Materials` contiene Shader Graphs y materiales de prácticas/orígenes del proyecto; `Assets/TextMesh Pro` contiene recursos de fuente y shaders del paquete. `Library`, `Temp`, `Logs`, `.csproj` y `.slnx` son cachés, registros y archivos de trabajo del Editor/IDE; no son el código fuente de la experiencia. Para transportar el proyecto conserva **Assets con sus `.meta`, Packages y ProjectSettings**. Esta documentación y un ZIP solo de documentación no sustituyen un respaldo completo del proyecto.

## 3. Entorno y configuración guardada

Fuente: [ProjectVersion.txt](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProjectSettings/ProjectVersion.txt), [manifest.json](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Packages/manifest.json), [ProjectSettings.asset](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProjectSettings/ProjectSettings.asset), [GraphicsSettings.asset](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProjectSettings/GraphicsSettings.asset) y [QualitySettings.asset](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProjectSettings/QualitySettings.asset).

| Elemento | Valor actual |
|---|---|
| Unity | **6000.6.3f1**, revisión `45d8eee7de74`. |
| URP | **17.6.0**. |
| uGUI / TextMeshPro | `com.unity.ugui` **2.6.0**; interfaz Canvas con TMP. |
| Input System | **1.20.0**, sistema de entrada nuevo activo. |
| Pipeline para automatización | `com.unity.pipeline` **0.9.0-exp.1**. |
| Otros paquetes declarados | AI Navigation 2.0.14, Test Framework 1.8.0, Timeline 6.6.0, Visual Scripting 1.9.12, entre otros. Estar instalado no implica que la escena lo utilice. |
| Color | Linear. |
| Orientación | Landscape Left; las otras orientaciones automáticas están deshabilitadas. |
| Player actual | Product Name `blockout`, Company `DefaultCompany`, versión `0.1.0`. Estos datos aún no representan una ficha de distribución final. |
| Android | Min SDK **26**, Target SDK guardado **0** (selección automática). La configuración no demuestra un build probado. |
| Calidad actual guardada | Índice 1, **PC**. |
| Calidad predeterminada de Android | Índice 0, **Mobile**. |
| Pipeline general / PC | `Assets/Settings/PC_RPAsset.asset`. |

### Comparación de los perfiles URP

| Ajuste | Mobile_RPAsset | PC_RPAsset | Cenote_AltaCalidad_RP |
|---|---:|---:|---:|
| Render Scale | 0,8 | 1 | 1,15 |
| MSAA | 1: sin MSAA | 1: sin MSAA | 4× |
| HDR | Sí | Sí | Sí |
| Sombras de luz principal | Sí | Sí | Sí |
| Resolución principal | 1024 | 2048 | 4096 |
| Cascadas | 1 | 4 | 4 |
| Distancia de sombras | 50 | 50 | 75 |
| Sombras suaves soportadas | No | Sí | Sí |
| Luces adicionales por objeto | 4 | 4 | 4 |
| Sombras adicionales soportadas | No | Sí | Sí |

Los cuatro faroles tienen las sombras desactivadas en sus propios componentes, aunque el perfil PC pueda soportarlas. El perfil del Editor no permite inferir el coste del perfil Android.

Git existe dentro del proyecto: rama observada `main`, último commit `486189f` del 3 de noviembre de 2026. **Hay modificaciones y archivos sin seguimiento anteriores a esta documentación**, incluidos el ciclo solar y los anclajes del 5 de noviembre. No descartar ni restaurar esos cambios automáticamente al continuar. La documentación creada en esta revisión está en `Documentacion/`; no se modificaron escenas, scripts ni materiales para elaborarla.

## 4. Escenas: cuál usar y cuáles son históricas

La lista guardada en [EditorBuildSettings.asset](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/ProjectSettings/EditorBuildSettings.asset) contiene `SampleScene` deshabilitada y **CenoteVivo_Peces habilitada**. HD no está agregada al build.

| Escena en `Assets/Scenes` | Uso |
|---|---|
| `CenoteVivo_Peces.unity` | Principal: menú, explorador, estados, peces, cámaras, ciclo solar y anclajes. |
| `CenoteVivo_AltaCalidad.unity` | Presentación HD independiente. |
| `CenoteVivo_AntesAnclajes_20261105.unity` | Respaldo anterior al ajuste geométrico de anclajes. |
| `CenoteVivo_AntesUIInmersiva.unity` | Respaldo anterior al rediseño de UI. |
| `CenoteVivo_AntesDiaNoche.unity` | Respaldo anterior a instalar cielo/faroles/ciclo. |
| `CenoteVivo_AntesVistasProfiler.unity` | Respaldo anterior a las tres perspectivas. |
| `CenoteVivo_AntesEstadosAmbiente.unity` | Respaldo anterior a los estados visuales completos. |
| `CenoteVivo_AntesRemodelado.unity` | Geometría anterior a cavidad y túneles actuales. |
| `CenoteVivo_AntesHorizontal.unity` | UI antes de adaptar a horizontal. |
| `CenoteVivo_AntesMenu.unity` | Respaldo anterior al menú. |
| `CenoteVivo_AntesEstalactitas.unity` | Respaldo anterior a densificar estalactitas. |
| `CenoteVivo_AntesAjustes.unity` | Respaldo de ajustes tempranos. |
| `Cenote_AntesDePeces.unity` | Estado anterior al cardumen. |
| `CenoteIluminado.unity` | Escena anterior del proyecto; inspeccionar si se retoma esa etapa. |
| `LOD.unity` | Escena de práctica/recurso histórico por su nombre; no es la entrada actual del build. |
| `ShaderPractice.unity`, `SHADER3.unity`, `SHADER4.unity` | Escenas históricas de prácticas de shaders; no se probaron al preparar esta guía. |
| `SampleScene.unity` | Escena inicial/histórica, deshabilitada en el build. Usa el recurso adicional `Assets/UI/LogoCenoteVivo.png`. |

`Assets/_Recovery/0.unity` y `0 (1).unity` son archivos de recuperación, no puntos de entrada del producto. El inventario enumera sus direcciones.

**Un respaldo de escena comparte scripts y assets con la escena actual.** Abrir una escena antigua no recupera automáticamente la versión antigua del código o de un material compartido.

## 5. Jerarquía principal que necesitas conocer

Este esquema muestra los grupos importantes; [Mapa_Escenas.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Mapa_Escenas.md) enumera **343 bloques GameObject explícitos** de la principal y **74** de HD. Las instancias de FBX/prefabs quedan indicadas sin expandir sus hijos; esas cifras no son el total de objetos del Editor.

```text
Main Camera
EventSystem
CanvasPrincipal                          [MenuCenote]
  FondoMenu
    VeloOscuro
  ZonaSeguraMenu
    PantallaInicio
      Viewport/Contenido
        Identidad                         título, lema, logo
        Navegacion                        tres acciones principales
    PantallaObjetivo                     ScrollRect
    PantallaCreditos                     ScrollRect
    VolverAlMenu                         Inicio desde explorador
ControlesCenote                           Canvas HUD
  [ControlesCenote, VistasProfilerCenote,
   CicloDiaNocheCenote, CenoteHUDController]
  ZonaSegura
    CambiarDiaNoche
    SelectorCamaras
      Vista actual / Alejada / Lejana
    PanelEstados
      EstadoActual
      Botones/Normal, Dañado, Contaminado
      NotaEducativa
CenoteVivoRoot                            posición (-2, 0, -3)
  Cenote                                 originales conservados
    Estalacticas                         originales; nombre literal con errata
    Illumination/Directional Light       sol compartido
  VidaCenote
    VolumenPeces                         CardumenCenote
    VegetacionSuperior_Puntos            marcadores históricos
  Estalactitas_Densidad
    Racimo_01 ... Racimo_12
      Fuentes_Editables                  inactivo, transformaciones originales
      Render                             mesh combinada visible
  Cenote_Remodelado                      AmbienteCenote
    CavidadCaliza / BordeTerreno / ExteriorCaliza
    Tunel_01 ... Tunel_03
    AguaRemodelada
    VegetacionBorde_0 ... VegetacionBorde_7
      AnclajesVegetales
    LianasYDoselVisible
      LianasDosel_0 ... LianasDosel_7
        AnclajesVegetales
    EscombrosEstadoDanado
  IluminacionDiaNoche
    FarolColgante_1 ... FarolColgante_4
      Estructura/MarcoFarol_0 ... 3
      CableColgante
      SujecionAlBorde
      DifusorCalido
      LuzCalida
    TerrenoExteriorExtendido
    AtmosferaFaroles
```

En disco `CenoteVivoRoot` aparece activo y el HUD inactivo. Al comenzar Play, `MenuCenote.Awake()` llama a `MostrarInicio()` y ajusta todo al inicio. La visibilidad guardada en el Inspector no es necesariamente la que verás al arrancar.

## 6. Cómo viaja una interacción

```mermaid
flowchart TD
    Inicio[Botones del inicio] --> Menu[MenuCenote]
    Menu --> Pantallas[Activa pantalla, contenido 3D y HUD]
    Ambiental[Botones ambientales] --> Controles[ControlesCenote]
    Controles --> Cardumen[CardumenCenote: estado central]
    Cardumen --> Peces[Población y actividad de peces]
    Cardumen -->|EstadoCambiado| Ambiente[AmbienteCenote: materiales, escombros y vegetación]
    Cardumen -->|EstadoCambiado| Controles
    DiaNoche[Botón día y noche] --> Ciclo[CicloDiaNocheCenote]
    Ciclo --> Luz[Directional Light, cielo, faroles y emisión]
    Ambiente --> Niebla[Niebla según estado y oscuridad]
    Ciclo --> Niebla
    Ciclo -->|ModoCambiado| Icono[CenoteHUDController: icono de acción]
    Camaras[Selector de cámaras] --> Vistas[VistasProfilerCenote]
    Vistas --> Camara[Una Main Camera, tres posiciones]
    Tema[CenoteUITheme] --> Estilo[CenoteUIButton]
```

`CardumenCenote` contiene el estado ambiental autoritativo. Para cambiar el ecosistema desde otro sistema usa `CambiarEstado` o los métodos `Poner...`; cambiar solo un material no actualiza peces ni HUD. El enum mantiene este orden: **0 Normal, 1 Danado, 2 Contaminado**. Los arrays de materiales dependen de ese orden.

## 7. Controladores y sus funciones

El catálogo enlazado contiene todas las firmas y líneas. Aquí está la responsabilidad de cada archivo y lo que debes modificar en él.

### 7.1 Navegación: MenuCenote

Código: [MenuCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs). Componente en **CanvasPrincipal**; tiene `[ExecuteAlways]`.

| Función | Resultado |
|---|---|
| `MostrarInicio()` | Muestra inicio, oculta el contenido 3D/HUD y el regreso del explorador. |
| `MostrarObjetivo()` | Abre objetivo y devuelve su scroll al principio. |
| `MostrarCreditos()` | Abre créditos y devuelve su scroll al principio. |
| `AccederAlCenote()` | Oculta páginas/fondo y activa contenido 3D, HUD y botón Inicio. |
| `Mostrar(...)` | Implementación común de esas activaciones. |
| `ActualizarLogo()` | Asigna el mismo sprite a inicio y créditos, conserva proporción y oculta placeholders. |
| `ActualizarZona()` | Aplica `Screen.safeArea` a los anchors del menú. |

`Update()` compara resolución, área segura y logo; solo recalcula cuando cambian. No hay carga asíncrona de escenas ni un `UIScreenManager` paralelo. Para cambiar una página normalmente se trabaja en sus objetos UI y en estas referencias.

### 7.2 Peces y estado central: CardumenCenote

Código: [CardumenCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs). Componente en **CenoteVivoRoot/VidaCenote/VolumenPeces**.

- `Start()` instancia una vez el número máximo de peces y reparte variantes de material compartido, tamaño y trayectoria.
- `Update()` mueve los peces visibles; cada uno recorre una curva Bézier cúbica y se orienta por su tangente.
- `Punto()` y `Contener()` limitan los puntos de control al elipsoide local. Los puntos usan márgenes de 0,92 y 0,96 respecto a la extensión.
- `PonerNormal()`, `PonerDanado()` y `PonerContaminado()` llaman a `CambiarEstado(EstadoCenote)`.
- `AplicarEstado()` emite `EstadoCambiado`, calcula población/actividad y activa o desactiva los peces existentes.
- `OnDrawGizmosSelected()` permite ver el volumen al seleccionar el componente.

Propiedades útiles: `Estado` y `PecesVisibles`. Evento: `Action<EstadoCenote> EstadoCambiado`. El evento se emite **antes** de actualizar `PecesVisibles`; un listener que lea esa propiedad en el mismo callback puede encontrar el conteo anterior. El HUD actual no depende de ese conteo.

| Dato | Valor serializado actual de la escena principal |
|---|---|
| `cantidadMaxima` | **56**, aunque el valor inicial escrito en el script es 24. |
| `extension` | **(13, 4.5, 13)**: semiejes locales, no dimensiones completas. |
| `velocidad` | (0.3, 0.65). |
| `longitud` | (0.28, 0.42), escala aleatoria de cada pez. |
| Estado inicial | Normal. |
| Prefab | `Assets/CenoteVivo/Prefabs/PezCenote.prefab`. |

Las guías antiguas indicaban una extensión (8.2, 2.8, 8.2), que también continúa como valor predeterminado del script. **La escena actual sobrescribe ese valor con (13, 4.5, 13)**. El sistema no realiza detección de obstáculos ni raycasts por pez; al ampliar o mover el volumen hay que comprobar que no atraviese paredes ni salga del agua. Esta revisión documenta el valor actual, sin cambiarlo ni certificar esa comprobación visual.

El prefab tiene LOD0/LOD1 compartidos en `Meshes/Pez_LOD0.asset` y `Pez_LOD1.asset`. La guía previa registra 416 y 204 vértices respectivamente. Cuatro materiales `Materials/Pez_Var_*.mat` reparten Plata, Oliva, Arena y Azulado. `_ColorVariation` actual es 0,7; la máscara del shader mantiene los ojos oscuros. La cola se anima en el vertex shader; no hay un Animator ni físicas por pez.

### 7.3 Cambios visuales del ecosistema: AmbienteCenote

Código: [AmbienteCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs). Componente en **CenoteVivoRoot/Cenote_Remodelado**.

Se suscribe a `EstadoCambiado` en `OnEnable` y se desuscribe en `OnDisable`. `Aplicar(estado)` asigna `sharedMaterial` al agua y a la vegetación registrada, activa escombros solo en Dañado y oculta los cuatro sectores reducibles en Contaminado. No tiene `Update()`.

| Estado | Peces de 56 / actividad | Entorno | Densidad base de niebla |
|---|---|---|---:|
| Normal | 56 / 1 | Materiales normales, vegetación completa, sin escombros. | 0,024 |
| Dañado | 28 / 0,75 | Agua/vegetación alteradas y escombros visibles. | 0,045 |
| Contaminado | 8 / 0,4 | Agua/vegetación contaminadas y cuatro sectores de dosel ocultos. | 0,085 |

Los conteos se calculan con `RoundToInt` de proporciones 1 / 0,5 / 0,15. Son decisiones visuales del proyecto.

Hay **32 renderizadores vegetales registrados**: 16 de vegetación original y 16 anclajes añadidos. Los anclajes son hijos de sus sectores, de modo que desaparecen junto con los sectores contaminados. Para una planta nueva debes registrar su Renderer si quieres que reciba los materiales ambientales.

Materiales: `Assets/CenoteVivo/Ambiente/Agua_Normal.mat`, `Agua_Danado.mat`, `Agua_Contaminado.mat` y los tres `Vegetacion_*.mat`. Los arrays están ordenados como el enum. El color normal de niebla guardado en escena es aproximadamente **(0.485, 0.913, 0.943)**, distinto al color inicial del código.

La niebla **sigue implementada**: `Aplicar` la activa y el ciclo la ajusta. La sugerencia antigua de eliminarla no se convirtió en una eliminación general. Desactivar solo el checkbox de fog no es un cambio persistente ante un cambio de estado, porque el controlador la vuelve a activar.

### 7.4 Presentación del estado: ControlesCenote

Código: [ControlesCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs). Componente en **ControlesCenote**, el Canvas HUD.

`Normal()`, `Danado()` y `Contaminado()` delegan al cardumen. `Refrescar()` actualiza encabezado y selección; se ejecuta también cuando el estado cambia desde otro sistema. `Pintar()` usa `CenoteUIButton.SetSelected()`.

Textos dinámicos actuales:

- `NORMAL · Agua clara y vida activa`
- `DAÑADO · Ecosistema alterado`
- `CONTAMINADO · Agua y entorno afectados`

`Update()` comprueba si cambian resolución/área segura; no recalcula el ambiente cada frame. `ActualizarZona()` ajusta el RectTransform seguro del HUD.

### 7.5 Tres vistas para Profiler: VistasProfilerCenote

Código: [VistasProfilerCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs). También está en **ControlesCenote**.

El sistema usa **una sola Main Camera**, no tres cámaras simultáneas. En `Start()` captura la posición/rotación inicial y conecta los tres botones serializados. `CambiarVista(int)` admite:

| Índice | Botón | Comportamiento |
|---:|---|---|
| 0 | Vista actual | Restablece exactamente posición y rotación capturadas al arrancar el controlador. |
| 1 | Alejada | Se coloca a distancia **30** del foco, con elevación. |
| 2 | Lejana | Se coloca a distancia **70** del foco, con elevación. |

El foco es `cenote.position + Vector3.up * 1.8`. La dirección horizontal parte del encuadre original, se suma una elevación de 0,65 y se normaliza; la cámara mira al foco. No es un zoom por FOV ni una órbita continua. Al desactivar el HUD se restaura la vista 0.

Main Camera guardada: posición **(-3.014, -2.907, -15.84)**, Euler **(-2.9, 0, 0)** y FOV **55**. La selección actualiza los botones. `CrearBotones()` es un respaldo usado solo si faltan las tres referencias; la escena actual ya tiene el selector integrado.

Las posiciones cambian instantáneamente por diseño: esta función se pidió sencilla para comparar rendimiento. No hay captura automática del Profiler ni una tabla de FPS por vista.

### 7.6 Sol, sombras y faroles: CicloDiaNocheCenote

Código: [CicloDiaNocheCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs). Componente en **ControlesCenote**, conectado al Directional Light y a cuatro faroles existentes.

**Comportamiento actual solicitado:** pulsar el botón recorre **12 horas simuladas, de 06:00 a 18:00, en unos 5 segundos reales**. El sol rota, las sombras cambian y la escena oscurece en el tramo final. Al pulsar para volver al día se recorre el camino inverso. No hay reloj real, avance automático permanente ni ciclo astronómico de 24 horas.

| API / dato | Significado |
|---|---|
| `Alternar()` | Cambia el destino día/noche. |
| `PonerNoche(bool)` | Actualiza texto y evento, sustituye la transición en curso. |
| `Transicion(destino)` | Interpola `progresoSolar` usando `Time.unscaledDeltaTime`. Un recorrido parcial dura proporcionalmente menos. |
| `Aplicar(progreso)` | Rota el sol y sincroniza cielo, ambiente, emisión, luces y niebla. |
| `ActualizarNiebla()` | Combina el estado ambiental y la oscuridad. |
| `duracionCiclo` | **5** segundos en la escena actual. Reemplaza el antiguo `duracionTransicion`. |
| `direccionSolar` | **67,2°**, dirección horizontal del recorrido. |
| `intensidadFaroles` | **9** al completar el encendido. |
| `HoraSolar` | Interpolación informativa 6–18 desde el progreso. |
| `Noche` | Factor continuo 0–1 de oscuridad actual. |
| `EsNoche` | **Destino** solicitado, no confirmación de que haya terminado de oscurecer. |
| `EnTransicion` | Si hay una corrutina activa. |
| `ModoCambiado(bool)` | Evento al solicitar el modo; el HUD lo usa para su icono. |

El eje X del sol pasa de **15° a 170°**, con Y = `direccionSolar`. La oscuridad comienza mediante un SmoothStep entre progresos **0,68 y 0,98**. La intensidad solar va desde la intensidad diurna capturada (**5 en la escena guardada**) hasta 0,16, con transición cálida/azulada. Es una representación artística.

Los faroles se encienden progresivamente a medida que aumenta `Noche`. Cada luz es Point, rango **17**, sin sombras. La emisión `_LuzCalida` del Shader Graph cambia en paralelo. El Graph hace visible el brillo del difusor; **las Point Lights son las que iluminan los objetos**. No se ha configurado una solución de iluminación global dinámica por emisión.

`Awake()` clona un material de cielo y un material emisivo compartido por todas las bombillas. `OnDisable()` detiene la corrutina, restaura cielo/luz ambiente/sol y apaga faroles. `OnDestroy()` libera esos materiales y el listener del botón. El progreso permanece en memoria al salir y volver al explorador; una transición interrumpida no continúa automáticamente al reabrirlo. No se persiste entre ejecuciones.

Shaders de roca y vegetación tienen variantes de sombras y ShadowCaster para que la rotación sea visible. Agua y peces usan iluminación simplificada; no conviene esperar en ellos el mismo comportamiento PBR de la roca.

### 7.7 Componentes visuales de UI

| Archivo | Responsabilidad |
|---|---|
| [CenoteUITheme.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUITheme.cs) | ScriptableObject con paleta y referencias de fuente/sprites. No tiene métodos de ejecución propios. |
| [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs) | Aplica estado seleccionado/acción principal, acento y contraste; anima escala 0,97 al pulsar y restaura en 0,12 s. |
| [CenoteUIScreenFade.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs) | Aparición por alpha de CanvasGroup durante 0,22 s, mediante corrutina. |
| [CenoteHUDController.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs) | Escucha `ModoCambiado`; muestra luna para ir a noche y sol para ir a día. |

Ninguno de estos cuatro scripts usa `Update()`. El estado deshabilitado/interactividad base lo proporciona el componente `Button`; el estilo propio complementa selección y pulsación.

### 7.8 Perfil exclusivo HD

Código: [PerfilGraficoHD.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/PerfilGraficoHD.cs). `OnEnable()` guarda `QualitySettings.renderPipeline` y aplica el asset HD. `OnDisable()` restaura el anterior. No cambia por sí solo los assets Mobile/PC.

## 8. Botones: dónde se conectan

| Acción | Conexión |
|---|---|
| Acceder al cenote | `Button.onClick` persistente → `CanvasPrincipal/MenuCenote.AccederAlCenote`. |
| Objetivo del proyecto | Persistente → `MenuCenote.MostrarObjetivo`. |
| Créditos | Persistente → `MenuCenote.MostrarCreditos`. |
| Volver al inicio / Inicio | Persistente → `MenuCenote.MostrarInicio`. |
| Normal / Dañado / Contaminado | Persistente → métodos de `ControlesCenote` → `CardumenCenote`. |
| Vista actual / Alejada / Lejana | Listener agregado en `VistasProfilerCenote.Start`, índices 0/1/2. |
| Cambiar a noche / Cambiar a día | Listener agregado en `CicloDiaNocheCenote.Awake` → `Alternar`. |

Por eso un botón de cámara o día/noche puede mostrar vacía la lista **On Click** del Inspector fuera de Play y funcionar durante la ejecución. No añadir otro listener sin revisar este enlace por código: podría ejecutar dos veces una acción.

El EventSystem usa `InputSystemUIInputModule`. Los dos Canvas son Screen Space Overlay con GraphicRaycaster. Un gráfico decorativo con Raycast Target activado puede bloquear un botón; la mayoría de iconos/textos de este diseño lo tienen desactivado.

## 9. Diseño UI y mantenimiento

La portada usa una captura **real del modelo móvil**, `UI/Sprites/CenoteReal.png`, con velo oscuro. Las páginas informativas tienen desplazamiento. El HUD deja libre el centro, con Inicio y día/noche arriba a la izquierda, cámaras arriba a la derecha y estados abajo.

Fuente: Liberation Sans SDF existente, en `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset`. No se instaló Inter. Los iconos del rediseño son sprites originales creados para el proyecto, sin biblioteca externa; son blancos con transparencia para teñirlos desde Image.

Paleta del tema: primary `#35D6B1`, pressed `#22BFA0`, background `#061D26`, secondary `#0B2D37`, surface `#123A43`, glass `#0B2633` con alpha 225/255, text `#F2FAF8`, secondaryText `#B4C9C9`, muted `#829FA0`, damage `#F0B76A`, pollution `#D77E6C`, glow `#4BE3C5`.

Ambos CanvasScaler usan **Scale With Screen Size, 1920×1080, Match 0,5**. El área segura se calcula en los controladores existentes. Los sprites redondeados usan 9-slicing; no es un blur real.

| Quiero cambiar… | Dónde hacerlo |
|---|---|
| Colores de selección/pulsación | `UI/TemaCenote.asset`; `CenoteUIButton` los aplica al activarse o cambiar selección. |
| Fondo, panel o texto estático | Image/TMP del objeto de la escena. El tema no enlaza automáticamente todos los gráficos estáticos. Revisar etiquetas rich text de colores. |
| Texto del inicio | `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Identidad` y `Navegacion`. |
| Objetivo | `PantallaObjetivo/Viewport/Contenido/Objetivo`; mantener ScrollRect, viewport y ajuste de altura. |
| Créditos | `PantallaCreditos/Viewport/Contenido`; editar las filas y textos. |
| Texto ambiental | `ControlesCenote.Refrescar()`, porque se escribe dinámicamente. |
| Texto día/noche | `CicloDiaNocheCenote.OnEnable` y `PonerNoche`, porque se escribe dinámicamente. |
| Logo institucional | Campo `MenuCenote.logoUniversidad` del CanvasPrincipal. Original actual: `Assets/CenoteVivo/Resources/UI/Marista.png`; se usa en inicio/créditos sin deformarlo. |
| Iconos | Sprite del hijo `Icono`. Para sol/luna, también campos de `CenoteHUDController`. Añadir nuevos sprites a los Packables del atlas cuando corresponda. |
| Posiciones | RectTransforms bajo `ZonaSeguraMenu` o `ControlesCenote/ZonaSegura`; no mover el modelo 3D para ajustar un botón. |
| Otro botón | Instanciar `UI/Prefabs/BotonSecundario.prefab`, editar `Etiqueta`/`Icono` y conectar la acción. Esa plantilla **no trae OnClick de escena**. |
| Otra tarjeta | Usar `UI/Prefabs/Tarjeta.prefab`; configurar contenido y RectTransform. |

El asset adicional `Assets/UI/LogoCenoteVivo.png` está referenciado por **SampleScene**, no es el logo institucional utilizado por el menú principal. No confundirlo con `Marista.png`.

Créditos actuales: **Jorge Carlos Trujeque Díaz**, **Universidad Marista de Mérida**, **Semestre 5**, **Gráficos por computadora**, profesor **Luis de Jesús López Hernández**.

## 10. Geometría, plantas y anclajes

### Cavidad y agua

`Cenote_Remodelado` contiene las piezas vigentes. `Remodelado/*.asset` guarda sus meshes; `Roca_Caliza.mat` controla la roca. El generador define una cavidad ensanchada bajo el agua, un borde abierto, exterior y tres galerías con huecos reales en la pared. Las guías previas registran fondo alrededor de Y −8,4, borde alrededor de 6,6 y agua en **Y 1,8**.

`Tunel_01` a `03` son galerías terminadas; no existe una red completa de cuevas transitables ni navegación automática. Los marcadores `EntradaTunel_*` pueden usarse como referencia futura. Se conservan piezas antiguas desactivadas, como el modelo original, agua anterior y ciertos rayos; no activarlas todas al mismo tiempo.

El terreno exterior `DiaNoche/SueloExterior.asset` prolonga el suelo como anillo, con radio aproximado 22–220 y hueco central. No debe tapar la boca del cenote.

### Estalactitas

El grupo original se llama literalmente **Estalacticas**; varias herramientas buscan ese nombre. Hay 12 originales y 74 fuentes de densidad distribuidas en 12 racimos, según la revisión anterior.

Cada racimo tiene `Fuentes_Editables` inactivo y `Render` con la mesh combinada. Activar las fuentes sin ocultar el Render duplica visualmente la geometría. Si cambias una fuente, debes reconstruir la mesh visible y después guardar la escena. `DensidadEstalactitas.Reconstruir()` guarda los assets y marca la escena modificada, pero no llama explícitamente a SaveScene. Los LODGroup de esos racimos tienen un nivel que se oculta a distancia; no hay una segunda mesh simplificada de cada racimo.

### Plantas y faroles anclados, 5 de noviembre

El ajuste realizado agregó:

- **65** conexiones de raíces, lianas y ramas a la roca.
- **954** conexiones finas de hojas a tallos.
- **16 meshes vegetales** agrupadas, bajo `AnclajesVegetales`, para esos 1.019 tramos.
- **Cuatro sujeciones** desde los cables de faroles al borde, objetos `SujecionAlBorde`.
- Recolocación de **83 estalactitas** y reconstrucción de los racimos afectados.

Los puentes vegetales se guardan en `Assets/CenoteVivo/Anclajes`. Son **estáticos**, sin Update ni colliders añadidos. Si cambias la roca o las plantas de origen, no se recolocan solos.

La verificación histórica midió extremos de faroles a 0,054–0,070 unidades de la superficie y máxima distancia final de conexiones vegetales de 0,070. Las fuentes de densidad quedaron con distancia superior máxima de 0,06 y las originales hasta 0,10. Son comprobaciones de puntos cercanos; no certifican intersección perfecta de todos los triángulos. El método llamado `Verificar` escribe “dentro de roca”, pero su distancia calculada es **no firmada**: por sí sola no distingue dentro/fuera.

El añadido supone 16 renderizadores vegetales, cuatro soportes y aproximadamente **10.190 triángulos vegetales**. Falta medir el coste en teléfono real. La guía histórica y captura son [Guia_Anclajes_Cenote.md](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Guia_Anclajes_Cenote.md) y [Cenote_Anclajes.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Cenote_Anclajes.png).

## 11. Materiales, shaders y recursos originales

### Shaders utilizados por los sistemas actuales

| Archivo | Función / parámetros relevantes |
|---|---|
| [RocaCenote.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Shaders/RocaCenote.shader) | Shader `CenoteVivo/RocaNatural`: textura triplanar, color de vértices, `_BaseMap`, `_Scale`, `_Tint`, luz principal/adicional y fog. Recibe sombras principales y dispone de ShadowCaster. |
| [VegetacionCenote.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Shaders/VegetacionCenote.shader) | `CenoteVivo/VegetacionNatural`: doble cara, colores de vértices, `_Tint`, luz principal/adicional y fog; soporte de sombras principales. |
| [PezVertex.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Shaders/PezVertex.shader) | Colores de vértices, cuerpo por variante y cola procedural; `_BodyColor`, `_ColorVariation`, `_TailAmplitude`, `_TailSpeed`. Iluminación nocturna simplificada y luces adicionales. |
| [AguaNatural.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Shaders/AguaNatural.shader) | Agua transparente doble cara: profundidad, ondas y Fresnel; `_RippleMap`, `_Shallow`, `_Deep`, `_WaveStrength`, `_Opacity`, `_UnderOpacity`. Requiere depth texture; no es el shader HD de refracción. |
| [CieloCenote.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/DiaNoche/CieloCenote.shader) | Cielo procedural con gradiente, nubes, sol, luna y estrellas. `_Noche` y dirección global del sol. |
| [FarolEmision.shadergraph](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/DiaNoche/FarolEmision.shadergraph) | Graph URP Lit con propiedad HDR `_LuzCalida` conectada a Emission. El ciclo modifica el material compartido de los difusores. |
| [MaterialHD.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/MaterialHD.shader) | `CenoteVivo/HD/MaterialNatural`: material HD con triplanar, normal map, musgo, humedad, PBR, detalle de follaje y caústicas artísticas. |
| [AguaHD.shader](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/AguaHD.shader) | `CenoteVivo/HD/AguaCristalina`: refracción de pantalla, absorción y Reflection Probe; `_Refraction`, `_WaveStrength`, colores somero/profundo. |

Variables globales coordinadas por el ciclo: **`_CenoteNoche`** y **`_CenoteSolDireccion`**. No cambiarlas desde otro controlador sin coordinar ambos sistemas. El cielo no usa una imagen externa importada; es procedural.

`DiaNoche/AtmosferaFaroles.asset` contiene Bloom suave y tonemapping Neutral; se creó antes del rediseño de UI. La UI no añade postprocesado propio. El perfil histórico de faroles define Bloom intensidad 0,24, threshold 1,1, scatter 0,55 y máximo cuatro iteraciones.

### Recursos anteriores o de práctica

- `Shaders/AguaLigera.shader`, `Shaders/AguaDosCaras.shadergraph` y sus materiales pertenecen a etapas anteriores; comprobar referencias antes de reutilizar o quitar.
- `Assets/Materials/SHADERS/EMISION.shadergraph` fue referencia/origen del Graph de faroles; también existen `TEST`, `ColorANimado`, `WaterShader`, `Shader_FakeRays` y `Peces/Peces.shadergraph`.
- `Assets/Prefabs` guarda FBX de Cenote2, Peces, Estalactita, LOD de Estalactita y varias versiones de GodRays. Son modelos de origen, aunque la escena actual use meshes generadas.
- `Assets/Textures` contiene mapas de marble_cliff, mossy_rock, rocky_terrain y roof_planks, principalmente 1K. HD reutiliza/copía parte de ellos.
- La documentación histórica no acredita una licencia externa específica para esas texturas/FBX originales; si preparas una distribución pública, revisar su procedencia disponible en el proyecto. No se ha incorporado una biblioteca externa de iconos en el rediseño.

El CSV indica si una escena referencia directamente un GUID. **No es una prueba de uso total ni de que un recurso se pueda borrar**: puede depender de otro material/prefab, estar en Resources o cargarse desde código. `.meta` conserva los GUID que mantienen esas conexiones.

## 12. Escena de alta calidad

Abrir [CenoteVivo_AltaCalidad.unity](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Scenes/CenoteVivo_AltaCalidad.unity). El grupo principal es `Cenote_AltaCalidad`. `VegetacionDensa` agrupa ramas/hojas por sectores y `FormacionesCalcareas` las formaciones minerales. `PerfilGraficoSoloEstaEscena` aloja el cambio de URP mediante `PerfilGraficoHD`.

La guía del 23 de octubre registra aproximadamente **1,21 millones de triángulos estáticos**, 654 formaciones, 16 árboles, 112 raíces/lianas, 18.268 hojas y un cardumen de 60 peces. Son cifras históricas del generador y su revisión, no un nuevo perfilado realizado el 11 de noviembre.

Agua con refracción, Reflection Probe, roca con normal map y musgo, perfil de acabado `ColorCinematico_HD.asset`, ACES, Bloom y viñeta. No se integraron allí el menú móvil, selector de ambiente o ciclo solar de los faroles. Los recursos propios están en `Assets/CenoteVivo/AltaCalidad`, pero el script de cardumen, prefab y materiales de peces se comparten: cambiar esos recursos sí puede afectar ambas escenas.

No activar el perfil HD en la escena móvil como una supuesta corrección de rendimiento. Para trabajar en HD abrir su escena y conservar la separación de recursos gráficos.

## 13. Herramientas del Editor: qué hace cada una

Están en `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor`. Son herramientas que **ya se utilizaron para construir la escena**, no pasos necesarios cada vez que se abre el proyecto. Varias guardan escenas y assets y dependen de nombres exactos de objetos.

| Archivo | Entrada principal | Función y consideración al continuar |
|---|---|---|
| `PrepararPeces.cs` | `Crear()` | Normaliza FBX, crea prefab/LOD, cardumen y escena. Generador inicial; no usar para “refrescar” peces existentes. |
| `MejorarCenote.cs` | `CrearUI()`, `AjustarEscena()` | HUD y ajustes tempranos de agua, rayos y volumen. `AjustarEscena` todavía escribe el volumen antiguo (8.2,2.8,8.2). |
| `DensidadEstalactitas.cs` | `Crear()`, `Reconstruir()` | Crea densidad y combina fuentes. Reconstruir es útil tras editar fuentes, pero confirmar que Render/bounds se actualicen. |
| `CrearMenuCenote.cs` | `Crear()` | Generador original, con referencia vertical 1080×1920; está superado por la UI horizontal. |
| `RemodelarCenote.cs` | `Crear()` | Genera cavidad, terreno, agua, túneles y plantas, desactiva piezas antiguas y reajusta estalactitas. No repetir para cambiar una planta. |
| `PrepararAmbienteCenote.cs` | `Crear()` | Materiales por estado, dosel/lianas, escombros y referencias de AmbienteCenote. |
| `CrearCenoteAltaCalidad.cs` | `Crear()`, `RepararFollaje()` | Construye la escena HD; RepararFollaje regenera meshes de ramas/hojas y puede sobrescribir ediciones manuales. |
| `PrepararDiaNocheCenote.cs` | `Crear()` | Genera faroles/cielo/terreno/volumen y conecta el ciclo. Su mensaje final antiguo dice “6 segundos”; el script/runtime y la escena actuales usan **5**. |
| `MejorarMenuCenote.cs` | `Apply()` | Diseño Marista anterior. Ejecutarlo puede sobrescribir el rediseño posterior. |
| `RedisenarUICenote.cs` | `Aplicar()`, `AjustarLectura()` | Construye el diseño inmersivo y ajustes de lectura. Detecta `SombraTarjeta` para evitar repetir el rediseño completo. |
| `VerificarUICenote.cs` | `Resolucion`, `Restaurar`, `Click`, `Inspeccionar` | QA de Game View mediante reflexión. No es una suite automática ni forma parte del jugador. |
| `AnclajesCenote.cs` | `Auditar`, `Aplicar`, `Verificar`, `CompletarHojasLejanas` | Auditoría y generación de soportes/puentes. Los anclajes ya existen. CompletarHojasLejanas ya se ejecutó y no evita duplicar al repetir. |

### Entradas visibles del menú Cenote Vivo

- `Geometría > Ajustar anclajes` → `AnclajesCenote.Aplicar`.
- `Estalactitas > Reconstruir grupos editados` → `DensidadEstalactitas.Reconstruir`.
- `Iluminación > Preparar día y noche` → generador de faroles/cielo.
- `Interfaz > Aplicar diseño de inicio y logo Marista` → **diseño anterior**.
- `Interfaz > Aplicar rediseño inmersivo` → rediseño actual, con guardas.

`MejorarMenuCenote` tiene `[InitializeOnLoad]`, pero solo aplica el diseño anterior si existe **`Assets/CenoteVivo/Editor/MenuVisualPendiente.txt`**. Ese marcador **no existe** en la revisión actual; no crearlo para refrescar la UI actual.

Las herramientas `AnclajesCenote.Auditar/Verificar` escriben informes en una ruta absoluta de `outputs` del chat anterior. Al mover el proyecto a otra máquina hay que ajustar esa ruta antes de usarlas. Otras herramientas también contienen rutas/nombres fijos; revisar su código antes de ejecutarlas.

El catálogo [Funciones_y_Scripts.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Funciones_y_Scripts.md) explica también todos los auxiliares de geometría, layout, materiales, reflexión y reconstrucción de estos doce archivos.

## 14. Pruebas documentadas y límites

### Lo revisado el 11 de noviembre para esta documentación

Lectura de manifiesto/configuración, los 23 scripts propios, shaders y recursos relacionados, escenas guardadas y guías previas. Se extrajeron las referencias propias y eventos persistentes de las dos escenas, se listaron 373 archivos de Assets y se generaron sus hashes. Esto es **inspección de archivos**, sin una nueva ejecución del juego, compilación o medición de FPS.

### Pruebas históricas registradas

| Fecha / informe | Qué consta |
|---|---|
| 23 de octubre, guías de ambiente y HD | Ejecución de estados/cardumen y escena HD; restauración del perfil PC al salir de HD. |
| 28 de octubre, [Guia_UI_CenoteVivo.md](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/Guia_UI_CenoteVivo.md) | Navegación y raycasts de botones, cambios de estado externos, cámaras, día/noche, scroll y pulsación. Compilación/consola final sin errores nuevos en esa sesión. |
| 28 de octubre, mismo informe | Game View: **1920×1080, 1600×900, 1280×720, 960×540, 2340×1080, 2400×1080 y 2160×1080**. Revisión de límites, superposiciones y overflow sin problemas detectados entonces. |
| 28 de octubre, mismo informe | Safe area simulada de 7% lateral y 4% vertical a 1280×720; no equivale a un notch físico. Botones de unos 50–53 px a 960×540, sin convertir esa cifra en dp físicos. |
| 28 de octubre, [Medicion_Editor.txt](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/Medicion_Editor.txt) | ProfilerRecorder en Editor: 30 frames de calentamiento, 120 muestras; Canvas.RenderOverlays ≈ **0,131 ms** con Canvas y 0 sin ellos; Canvas.BuildBatch 0 en reposo. GC observado igual: 8.947 bytes/frame. No mide GPU ni compara contra la UI anterior. |
| 5 de noviembre, [CicloSolar_Verificacion.txt](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/CicloSolar_Verificacion.txt) | Progreso del sol entre mañana/mediodía/tarde/18:00, sombras y encendido gradual. El informe alcanza faroles intensidad 9 al final. |
| 5 de noviembre, [Guia_Anclajes_Cenote.md](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Guia_Anclajes_Cenote.md) | Medidas de anclajes, estados Normal/Dañado/Contaminado y transición a noche en Play; sin errores nuevos en esa revisión. |

Los tamaños de Game View y sus perfiles temporales se restauraron al acabar el QA. El verificador usa APIs internas del Editor; puede necesitar ajustes al cambiar de versión de Unity.

### Pendientes reales

- Generar y probar un APK Android en dispositivos concretos; medir CPU, GPU, FPS, memoria, temperatura y consumo de noche con cuatro luces.
- Validar tacto, desplazamiento, notch físico, contraste y tamaño en dp en teléfono real.
- Volver a comprobar que el **volumen actual de peces (13,4.5,13)** no sale del agua ni de la cavidad.
- Medir el coste de sombras y nuevos anclajes con el perfil Mobile, además del perfil PC.
- Implementar/validar AR si continúa siendo parte del alcance; no hay evidencia de tracking o colocación AR completos.
- Preparar metadatos definitivos, iconos/configuración de publicación y procedencia de assets antes de distribuir.

## 15. Evidencia visual y respaldos

### Capturas recomendadas para un chat nuevo

Todas están fuera de Assets, en `/home/coque/Documents/Codex/2026-10-22/new-chat/outputs`:

| Imagen | Qué muestra / antigüedad |
|---|---|
| [Rediseño_UI/01_Inicio.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/01_Inicio.png) | Inicio rediseñado, 28 de octubre. |
| [Rediseño_UI/02_Objetivo.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/02_Objetivo.png) | Pantalla educativa. |
| [Rediseño_UI/03_Creditos.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/03_Creditos.png) | Identidad institucional y filas académicas. |
| [Rediseño_UI/04_Explorador_Dia.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/04_Explorador_Dia.png) | HUD de día. |
| [Rediseño_UI/05_Explorador_Noche.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/05_Explorador_Noche.png) | HUD de noche, antes de simplificar el ciclo solar del 5 de noviembre. |
| [Rediseño_UI/06_Danado.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/06_Danado.png) | Estado dañado. |
| [Rediseño_UI/07_Contaminado.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/07_Contaminado.png) | Estado contaminado. |
| [Rediseño_UI/08_Objetivo_desplazado.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Rediseño_UI/08_Objetivo_desplazado.png) | Final del texto del objetivo. |
| [Sombras_Manana.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Sombras_Manana.png), [Sombras_Tarde.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Sombras_Tarde.png) | Recorrido del sol actualizado, 5 de noviembre. |
| [Cenote_Anclajes.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Cenote_Anclajes.png) | Vista posterior al ajuste de plantas/faroles/estalactitas, 5 de noviembre. |
| [CenoteAltaCalidad.png](/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/CenoteAltaCalidad.png) | Presentación HD, 23 de octubre. |

Las capturas conceptuales suministradas por el usuario son una dirección artística; las imágenes anteriores son evidencia del proyecto en las fechas indicadas. Ninguna sustituye comprobar el estado actual del Editor.

### Respaldos disponibles

| Ruta en outputs | Alcance |
|---|---|
| `Respaldo_AntesDiaNoche_20261028_000529.zip` | Assets/CenoteVivo, Assets/Settings y una escena previos a la iluminación; sin ProjectSettings. |
| `Respaldo_AntesUI_20261028_184032.zip` | Assets/CenoteVivo, Assets/Settings y una escena anteriores al rediseño; sin ProjectSettings. |
| `Respaldo_AntesAnclajes_20261105.zip` | Assets/CenoteVivo y una escena previos al ajuste de anclajes; sin Assets/Settings ni ProjectSettings. |
| `Respaldo_CicloSolar_20261105` | Copias de scripts/shaders anteriores a simplificar el ciclo. |
| `Respaldo_Menu_2026-10-27` | Copias relacionadas con la etapa anterior del menú. |

Existe además `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Respaldos/Menu_20261027_200232/CenoteVivo_Peces.unity`. Los ZIP anteriores no contienen un clon completo con Library ni reemplazan una copia integral de Assets/Packages/ProjectSettings. Para restaurar algo concreto, revisar primero su contenido y el estado de Git; no descomprimir sobre el proyecto actual sin comparar.

Las guías antiguas siguen en outputs y sirven como historia. Si difieren de los archivos actuales —por ejemplo duración de 6 segundos, volumen de peces o diseño previo— prevalece esta inspección del código y la escena actuales, salvo cambios posteriores del usuario.

## 16. Continuar con otra IA de forma práctica

1. Entregar **esta guía** y, si puede leer archivos, indicar el proyecto y `Inicio_Nuevo_Chat.txt`.
2. Pedir que lea cualquier `AGENTS.md` aplicable al entorno nuevo y confirme versiones, escena abierta, modo Play y cambios pendientes. No hay un paso obligatorio de regeneración.
3. Inspeccionar los componentes existentes del área que va a modificar. Reutilizar sus referencias y eventos.
4. Si se modifica escena/materiales, trabajar con el Editor/API de Unity y conservar GUID; una modificación textual ciega de YAML puede perder conexiones. Para scripts usar los archivos del proyecto y dejar que Unity compile.
5. Guardar y comprobar la funcionalidad afectada, incluida la vuelta al menú. Conservar cambios previos del usuario. No declarar una función, resolución o teléfono como probado si no se ejecutó.

En sesiones anteriores se utilizó **Unity CLI y Pipeline** con el Editor abierto. Si esa capacidad está disponible, consultar la skill `unity:unity-cli` instalada en el entorno. Los comandos, puertos y conexiones pueden variar; no asumir que el puerto histórico 7800 sigue vigente. Para los `unity command` que use esa skill, respetar sus parámetros de procedencia (`--caller plugin --skill unity-cli`). Si no hay conexión, se pueden revisar scripts/documentación en disco y conservar la escena hasta poder validarla.

### Diagnóstico rápido

| Síntoma | Primera revisión |
|---|---|
| Falta el menú/HUD o hay otra apariencia | Confirmar que se abrió CenoteVivo_Peces, no HD ni un respaldo; revisar MenuCenote y sus páginas. |
| OnClick de cámara/día-noche parece vacío | Revisar listeners de Start/Awake y las referencias serializadas antes de agregar otro. |
| Cambio un texto y se restablece en Play | Lo escribe un controlador; editar Refrescar o PonerNoche según corresponda. |
| Cambio el tema y un panel no cambia | Los gráficos estáticos guardan colores en Image/TMP; no todos se enlazan al tema en vivo. |
| Plantas nuevas no cambian de ambiente | Registrar Renderer en AmbienteCenote.vegetacion y decidir si pertenecen a un sector reducible. |
| Una hoja/farol vuelve a flotar tras editar roca | Los anclajes son estáticos: revisar el puente/soporte y geometría de origen. |
| Muevo una estalactita y no cambia la visible | Se editó Fuentes_Editables; reconstruir el Render combinado y sus bounds. |
| Se vuelve a activar fog | AmbienteCenote la fuerza al cambiar estado; coordinarlo con el ciclo. |
| No se mueven las sombras | Revisar luz principal, material receptor/caster y pipeline/calidad utilizados; agua y peces son simplificados. |
| Farol brilla pero no ilumina | Revisar Point Light, modo nocturno, rango y luces adicionales URP; emisión sola no es luz dinámica. |
| Peces atraviesan una pared | El elipsoide no evita obstáculos; revisar transform y semiejes actuales, sin añadir físicas indiscriminadamente. |
| Al entrar a HD cambia el aspecto general | PerfilGraficoHD sustituye temporalmente el pipeline; comprobar restauración al salir/desactivar. |

### Mantener esta documentación

Después de cambiar scripts, referencias o assets, actualizar los apartados afectados y el inventario/catálogo. Las firmas, líneas, hashes y valores son una fotografía del 11 de noviembre de 2026. Mantener las fechas reales de QA y añadir las pruebas nuevas con su alcance; no actualizar una fecha para sugerir una prueba que no se repitió.

### Decisiones que conviene conservar

Orientación horizontal; UI legible y táctil; logo Marista original sin deformar; escenario 3D protagonista; tres estados educativos sin promesas científicas; móvil económico como prioridad; escena HD separada; tres vistas sencillas para Profiler; ciclo solar de **5 segundos**; faroles cálidos progresivos; plantas y formaciones conectadas a la estructura. No reconstruir el proyecto ni sustituir sistemas funcionales para hacer un cambio localizado.
