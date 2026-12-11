# Cenote Vivo — sustitución del modelo del 12 de noviembre de 2026

> Ajuste posterior del mismo día. La cámara, los escombros y la optimización del cardumen se actualizaron en [Camara_Peces_LOD_20261112.md](Camara_Peces_LOD_20261112.md). Ese documento contiene los valores actuales de esos sistemas.

La escena de entrada es `Assets/Scenes/CenoteVivo_Peces.unity`. Se editó y guardó mediante el Editor Unity 6000.6.3f1 con Pipeline. El proyecto está en el único worktree de la rama `main`, en `/home/coque/Documents/ITD/semestre5/graficos/unity/blockout`.

## Modelo utilizado

`Assets/Prefabs/CenoteVivoFinal/Cenote.fbx` coincide byte por byte con `/home/coque/Downloads/Cenote.fbx`.

SHA-256 `269922f139e6ac966dbbb1b6f87889d9003472745da570e3da9d4ff3ff2f75ea`.

La instancia `CenoteVivoRoot/Cenote_FBX` conserva el enlace de prefab al FBX. Utiliza escala local `(1, 1, 1)` y desplazamiento local `(0.22, 0, -1.75)` para centrar la cavidad sobre el origen de la experiencia. Contiene 24 renderers distribuidos en cuatro sectores y dos túneles.

## Jerarquía actual del entorno

```text
CenoteVivoRoot
  Cenote_FBX
    Sector Este / Norte / Oeste / Sur
    Tunel Norte / Sur
  VidaCenote
    VolumenPeces
  AmbienteCenote                       componente AmbienteCenote existente
    AguaCenote
    EscombrosEstadoDanado
  IluminacionDiaNoche
    Sol                               Directional Light existente
    FarolColgante_1 ... FarolColgante_4
    AtmosferaFaroles
```

Se retiraron de esta escena el cenote anterior, la cavidad y los túneles procedurales anteriores, los racimos de estalactitas, los grupos antiguos de vegetación, sus anclajes generados, los peces originales inactivos y los rayos inactivos. El terreno exterior procede ahora del FBX.

## Integración

- `AmbienteCenote` conserva la lógica ambiental. Sus cuatro referencias de vegetación apuntan a `Plantas Este`, `Plantas Norte`, `Plantas Oeste` y `Plantas Sur` del FBX. Las plantas Norte y Sur se reducen al activar contaminación.
- Los tres materiales de hojas se encuentran en `Assets/Prefabs/CenoteVivoFinal/Materials`. Son `Hojas_Normal.mat`, `Hojas_Danado.mat` y `Hojas_Contaminado.mat`. Utilizan URP/Lit con ambas caras visibles. Los colores y materiales restantes provienen del FBX.
- El agua reutiliza la malla y los tres materiales ambientales existentes, con escala horizontal 0.92. Los escombros utilizan escala horizontal 0.65.
- El cardumen conserva 56, 28 y 8 peces según el estado. Su elipsoide local es `(7.5, 3.8, 7.5)`.
- La cámara interior se sitúa en `(-2, -2.5, -10.5)` y rotación `(-2, 0, 0)`. Las vistas Alejada y Lejana conservan el controlador y las distancias de 30 y 70.
- El sol se trasladó a `IluminacionDiaNoche/Sol`, conservando el objeto y sus referencias serializadas.
- Las cuatro lámparas se sujetaron a puntos calculados sobre triángulos reales de roca o terreno del FBX. Se ajustaron sus cables y sujeciones existentes.

## Validación ejecutada

Se entró al explorador a través de `MenuCenote.AccederAlCenote`. El contador pasó de 6126 a 8283 fotogramas y el tiempo de 15.81 a 23.68 segundos durante las primeras comprobaciones. Se confirmó que el jugador avanzaba.

Se invocaron los eventos OnClick de los botones existentes y se verificó lo siguiente.

| Acción | Resultado observado |
|---|---|
| Normal | 56 peces |
| Dañado | 28 peces y cambio ambiental |
| Contaminado | 8 peces y cambio ambiental |
| Vista actual | Cámara interior restaurada |
| Alejada | Índice 1, posición `(-2, 18.15, -28.15)` |
| Lejana | Índice 2, posición `(-2, 39.95, -61.69)` |
| Cambiar a noche | Transición activa al pulsar y terminada después, Noche=1 |
| Faroles nocturnos | Cuatro luces encendidas, intensidad 9 |
| Regresar al día | Botón ejecutó el recorrido inverso |
| Inicio y regreso al explorador | Navegación operativa |
| Referencias de escena | Cero referencias rotas y cero scripts perdidos |
| Consola final | Cero errores, cero advertencias, compilación finalizada |

Se guardaron capturas Normal, Dañado, Contaminado, Noche, Alejada y Lejana. Las pruebas corresponden al Editor. El cambio no se verificó mediante una instalación Android ni una nueva medición del Profiler.

Durante la captura se corrigió un intento de guardar fuera de la ruta admitida por Pipeline. Se usó una carpeta temporal y luego se retiró de Assets. Ese error de herramienta se leyó y limpió antes de la comprobación final de consola.

El escaneo estático global también enumera 13 GUID que Unity no resuelve como rutas de assets en configuraciones antiguas de URP, TMP y un material original. Esos archivos no fueron modificados en este trabajo. Todos los materiales cargados tienen shader válido. La comprobación de objetos de la escena principal no encontró referencias rotas. El detalle se conserva en `Validacion_referencias.json` del archivo externo.

## Limpieza y archivo externo

Se retiraron 14 escenas de respaldo o prueba, cinco herramientas de generación de la geometría anterior, 45 mallas antiguas sin referencias de las escenas o prefabs conservados, y 13 materiales o shaders sin uso por esos puntos de entrada. También se retiraron las capturas temporales de Assets.

La escena HD y las escenas de prácticas independientes se conservan. Las seis mallas fuente que necesita el generador HD siguen en `Assets/CenoteVivo/Remodelado`. Las dependencias de las escenas conservadas se comprobaron antes de retirar recursos.

El archivo externo se encuentra en `/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Cenote_FBX_20261112`.

- `Antes_del_cambio.zip` contiene los archivos modificados o sin seguimiento que ya existían al comenzar.
- `cambios_previos.patch` y `estado_inicial.txt` registran el estado previo de Git.
- `Archivo_retirado` conserva los recursos retirados con sus rutas relativas y metadatos disponibles.
- `Archivos_retirados.txt` enumera las rutas retiradas.
- `Limpieza_Auditoria.json` y `Materiales_sin_uso.txt` registran la auditoría de limpieza.
- `Validacion_referencias.json` registra la comprobación de la escena guardada.

Los scripts de ejecución e inspección de este cambio son temporales, ubicados en `/tmp`. La integración final funciona mediante referencias serializadas y controladores existentes.

## Estado de Git

Los cambios están sin commit. El estado previo ya incluía modificaciones en iluminación, shaders, mallas de anclaje, la escena principal y documentación sin seguimiento. Se conservaron los cambios previos que siguen en uso. Las versiones de recursos retirados se copiaron al archivo externo antes de eliminarlas del proyecto.

Las modificaciones previas conservadas incluyen `CieloCenote.shader`, `RayosSuaves.mat`, `CicloDiaNocheCenote.cs` y `VegetacionCenote.shader`. Las incorporaciones de este cambio son el FBX ya importado con sus metadatos, los tres materiales de hojas y esta actualización de documentación. La escena principal y las retiradas de recursos representan la sustitución del modelo.

Unity serializa espacios después de campos YAML vacíos. `git diff --check` informa de esos espacios en la escena generada por el Editor. La escena fue validada y permanece guardada sin cambios pendientes dentro de Unity.

Las guías, catálogo de funciones, mapa e inventario del 11 de noviembre describen el estado anterior. Usa este documento primero para continuar con la escena del FBX.
