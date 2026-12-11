> Actualización del 12 de noviembre de 2026. El cenote de la escena principal fue sustituido por el FBX. Lee primero [Cambio_FBX_20261112.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Cambio_FBX_20261112.md). El contenido siguiente conserva la revisión histórica del 11 de noviembre.

# Mapa de escenas y conexiones guardadas

Inspección de archivos en disco: 11 de noviembre de 2026. No representa una sesión nueva de Play. Los estados activo/inactivo son `activeSelf` guardados; un padre inactivo puede ocultar un hijo marcado activo. `MenuCenote.Awake` cambia las visibilidades al comenzar. Los objetos creados durante Play, como peces individuales, no aparecen aquí. Las instancias externas de FBX/prefabs se señalan como referencias sin expandir: sus hijos definidos en el asset no se cuentan como bloques GameObject de esta escena. Este mapa no sustituye el árbol expandido del Editor.

## CenoteVivo_Peces

Archivo: [CenoteVivo_Peces.unity](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Scenes/CenoteVivo_Peces.unity)

343 bloques GameObject explícitos y 15 bloques PrefabInstance en el archivo; no es el conteo total expandido del Editor.

### Árbol serializado, con instancias externas sin expandir

Cada línea indica nombre, estado propio y componentes.

```text
CanvasPrincipal [activo] — Image, CanvasRenderer, MenuCenote, GraphicRaycaster, CanvasScaler, Canvas
  FondoMenu [activo] — Image, CanvasRenderer, AspectRatioFitter
    VeloOscuro [activo] — Image, CanvasRenderer
    ProfundidadAgua [inactivo] — Image, CanvasRenderer
    LineaSuperior [activo] — Image, CanvasRenderer
  ZonaSeguraMenu [activo] — 
    PantallaInicio [activo] — ScrollRect, CenoteUIScreenFade, CanvasGroup
      Viewport [activo] — Mask, Image, CanvasRenderer
        Contenido [activo] — ContentSizeFitter, VerticalLayoutGroup
          Identidad [activo] — VerticalLayoutGroup
            Lema [activo] — LayoutElement, TextMeshProUGUI, CanvasRenderer
            Titulo [activo] — LayoutElement, TextMeshProUGUI, CanvasRenderer
            Subtitulo [activo] — LayoutElement, TextMeshProUGUI, CanvasRenderer
            TarjetaLogoUniversidad [activo] — Image, CanvasRenderer, LayoutElement
              LogoUniversidad [activo] — CanvasRenderer, Image
              EspacioParaLogo [inactivo] — TextMeshProUGUI, CanvasRenderer
            Universidad [activo] — LayoutElement, TextMeshProUGUI, CanvasRenderer
          SombraTarjeta [activo] — Image, CanvasRenderer
          Navegacion [activo] — VerticalLayoutGroup, Image, CanvasRenderer
            BordeSutil [activo] — Image, CanvasRenderer
            AccederAlCenote [activo] — Button, Image, CanvasRenderer, LayoutElement, CenoteUIButton
              BordeSutil [activo] — Image, CanvasRenderer
              Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
              Indicador [inactivo] — TextMeshProUGUI, CanvasRenderer
              Icono [activo] — Image, CanvasRenderer
              Flecha [activo] — Image, CanvasRenderer
            ObjetivoDelProyecto [activo] — Button, Image, CanvasRenderer, LayoutElement, CenoteUIButton
              BordeSutil [activo] — Image, CanvasRenderer
              Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
              Indicador [inactivo] — TextMeshProUGUI, CanvasRenderer
              Icono [activo] — Image, CanvasRenderer
              Flecha [activo] — Image, CanvasRenderer
            Creditos [activo] — Button, Image, CanvasRenderer, LayoutElement, CenoteUIButton
              BordeSutil [activo] — Image, CanvasRenderer
              Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
              Indicador [inactivo] — TextMeshProUGUI, CanvasRenderer
              Icono [activo] — Image, CanvasRenderer
              Flecha [activo] — Image, CanvasRenderer
            Invitacion [activo] — TextMeshProUGUI, CanvasRenderer
            Ayuda [activo] — TextMeshProUGUI, CanvasRenderer
            NotaConservacion [activo] — TextMeshProUGUI, CanvasRenderer
            HojaConservacion [activo] — Image, CanvasRenderer
    PantallaObjetivo [inactivo] — ScrollRect, CenoteUIScreenFade, CanvasGroup
      FondoLectura [activo] — Image, CanvasRenderer
      Viewport [activo] — Mask, Image, CanvasRenderer
        Contenido [activo] — ContentSizeFitter, VerticalLayoutGroup
          Titulo [activo] — LayoutElement, TextMeshProUGUI, CanvasRenderer
          Introduccion [activo] — TextMeshProUGUI, CanvasRenderer
          Objetivo [activo] — TextMeshProUGUI, CanvasRenderer
          Nota [activo] — TextMeshProUGUI, CanvasRenderer
      VolverInicio [activo] — Button, Image, CanvasRenderer, LayoutElement, CenoteUIButton
        BordeSutil [activo] — Image, CanvasRenderer
        Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
        Icono [activo] — Image, CanvasRenderer
      ImagenDelCenote [activo] — Mask, Image, CanvasRenderer
        FotografiaReal [activo] — Image, CanvasRenderer
        Velo [activo] — Image, CanvasRenderer
      FraseConservacion [activo] — TextMeshProUGUI, CanvasRenderer
      LineaConservacion [activo] — Image, CanvasRenderer
      IndicacionDesplazamiento [activo] — TextMeshProUGUI, CanvasRenderer
    PantallaCreditos [inactivo] — ScrollRect, CenoteUIScreenFade, CanvasGroup
      Viewport [activo] — Mask, Image, CanvasRenderer
        TarjetaCreditos [activo] — Image, CanvasRenderer
          BordeSutil [activo] — Image, CanvasRenderer
        Contenido [activo] — ContentSizeFitter, VerticalLayoutGroup
          TarjetaLogoUniversidad [activo] — Image, CanvasRenderer, LayoutElement
            FondoInstitucional [activo] — Image, CanvasRenderer
            LogoUniversidad [activo] — CanvasRenderer, Image
            EspacioParaLogo [inactivo] — TextMeshProUGUI, CanvasRenderer
          Autor [activo] — TextMeshProUGUI, CanvasRenderer, LayoutElement
            IconoFila [activo] — Image, CanvasRenderer
          Separador [activo] — Image, CanvasRenderer, LayoutElement
          Escuela [activo] — TextMeshProUGUI, CanvasRenderer, LayoutElement
            IconoFila [activo] — Image, CanvasRenderer
          Separador [activo] — Image, CanvasRenderer, LayoutElement
          Semestre [activo] — TextMeshProUGUI, CanvasRenderer, LayoutElement
            IconoFila [activo] — Image, CanvasRenderer
          Separador [activo] — Image, CanvasRenderer, LayoutElement
          Asignatura [activo] — TextMeshProUGUI, CanvasRenderer, LayoutElement
            IconoFila [activo] — Image, CanvasRenderer
          Separador [activo] — Image, CanvasRenderer, LayoutElement
          Profesor [activo] — TextMeshProUGUI, CanvasRenderer, LayoutElement
            IconoFila [activo] — Image, CanvasRenderer
          Separador [activo] — Image, CanvasRenderer, LayoutElement
      VolverInicio [activo] — Button, Image, CanvasRenderer, LayoutElement, CenoteUIButton
        BordeSutil [activo] — Image, CanvasRenderer
        Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
        Icono [activo] — Image, CanvasRenderer
      Titulo [activo] — LayoutElement, TextMeshProUGUI, CanvasRenderer
      AcentoTitulo [activo] — Image, CanvasRenderer
    VolverAlMenu [inactivo] — Button, Image, CanvasRenderer, CenoteUIButton
      BordeSutil [activo] — Image, CanvasRenderer
      Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
      Icono [activo] — Image, CanvasRenderer
CenoteVivoRoot [activo] — 
  Cenote [activo] — 
    Water [inactivo] — MeshCollider, MeshRenderer, MeshFilter
    [instancia/referencia externa sin expandir: Assets/Prefabs/Cenote2.fbx]
    Estalacticas [activo] — 
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
      [instancia/referencia externa sin expandir: Assets/Prefabs/Estalactita.fbx]
    Illumination [activo] — 
      Reflection Probe [activo] — ReflectionProbe
      LightRays [activo] — 
      Directional Light [activo] — Light, UniversalAdditionalLightData
      [instancia/referencia externa sin expandir: Assets/Prefabs/GodRaysFinal.fbx]
  VidaCenote [activo] — 
    VolumenPeces [activo] — CardumenCenote
    VegetacionSuperior_Puntos [activo] — 
      Raices_01 [activo] — 
      Raices_02 [activo] — 
      Raices_03 [activo] — 
      Raices_04 [activo] — 
      Raices_05 [activo] — 
      Raices_06 [activo] — 
      Raices_07 [activo] — 
      Raices_08 [activo] — 
  RayosSubacuaticos [inactivo] — MeshRenderer, MeshFilter
  Estalactitas_Densidad [activo] — 
    Racimo_01 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_02 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_03 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
        Estalactita_07 [activo] — MeshRenderer, MeshFilter
        Estalactita_08 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_04 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
        Estalactita_07 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_05 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
        Estalactita_07 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_06 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_07 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_08 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_09 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
        Estalactita_07 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_10 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_11 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
        Estalactita_06 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
    Racimo_12 [activo] — LODGroup
      Fuentes_Editables [inactivo] — 
        Estalactita_01 [activo] — MeshRenderer, MeshFilter
        Estalactita_02 [activo] — MeshRenderer, MeshFilter
        Estalactita_03 [activo] — MeshRenderer, MeshFilter
        Estalactita_04 [activo] — MeshRenderer, MeshFilter
        Estalactita_05 [activo] — MeshRenderer, MeshFilter
      Render [activo] — MeshRenderer, MeshFilter
  Cenote_Remodelado [activo] — AmbienteCenote
    CavidadCaliza [activo] — MeshRenderer, MeshFilter
    BordeTerreno [activo] — MeshRenderer, MeshFilter
    ExteriorCaliza [activo] — MeshRenderer, MeshFilter
    Tunel_01 [activo] — MeshRenderer, MeshFilter
    EntradaTunel_1 [activo] — 
    Tunel_02 [activo] — MeshRenderer, MeshFilter
    EntradaTunel_2 [activo] — 
    Tunel_03 [activo] — MeshRenderer, MeshFilter
    EntradaTunel_3 [activo] — 
    AguaRemodelada [activo] — MeshRenderer, MeshFilter
    VegetacionBorde_0 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_1 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_2 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_3 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_4 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_5 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_6 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    VegetacionBorde_7 [activo] — MeshRenderer, MeshFilter
      AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    LianasYDoselVisible [activo] — 
      LianasDosel_0 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_1 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_2 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_3 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_4 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_5 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_6 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
      LianasDosel_7 [activo] — MeshRenderer, MeshFilter
        AnclajesVegetales [activo] — MeshFilter, MeshRenderer
    EscombrosEstadoDanado [inactivo] — 
      EscombrosSector_0 [activo] — MeshRenderer, MeshFilter
      EscombrosSector_1 [activo] — MeshRenderer, MeshFilter
      EscombrosSector_2 [activo] — MeshRenderer, MeshFilter
      EscombrosSector_3 [activo] — MeshRenderer, MeshFilter
  IluminacionDiaNoche [activo] — 
    FarolColgante_1 [activo] — 
      Estructura [activo] — 
        MarcoFarol_0 [activo] — MeshRenderer, MeshFilter
      CableColgante [activo] — MeshRenderer, MeshFilter
      DifusorCalido [activo] — MeshFilter, MeshRenderer
      LuzCalida [activo] — Light
      SujecionAlBorde [activo] — MeshRenderer, MeshFilter
    FarolColgante_2 [activo] — 
      Estructura [activo] — 
        MarcoFarol_1 [activo] — MeshRenderer, MeshFilter
      CableColgante [activo] — MeshRenderer, MeshFilter
      DifusorCalido [activo] — MeshFilter, MeshRenderer
      LuzCalida [activo] — Light, UniversalAdditionalLightData
      SujecionAlBorde [activo] — MeshRenderer, MeshFilter
    FarolColgante_3 [activo] — 
      Estructura [activo] — 
        MarcoFarol_2 [activo] — MeshRenderer, MeshFilter
      CableColgante [activo] — MeshRenderer, MeshFilter
      DifusorCalido [activo] — MeshFilter, MeshRenderer
      LuzCalida [activo] — Light, UniversalAdditionalLightData
      SujecionAlBorde [activo] — MeshRenderer, MeshFilter
    FarolColgante_4 [activo] — 
      Estructura [activo] — 
        MarcoFarol_3 [activo] — MeshRenderer, MeshFilter
      CableColgante [activo] — MeshRenderer, MeshFilter
      DifusorCalido [activo] — MeshFilter, MeshRenderer
      LuzCalida [activo] — Light, UniversalAdditionalLightData
      SujecionAlBorde [activo] — MeshRenderer, MeshFilter
    TerrenoExteriorExtendido [activo] — MeshRenderer, MeshFilter
    AtmosferaFaroles [activo] — Volume
ControlesCenote [inactivo] — ControlesCenote, GraphicRaycaster, CanvasScaler, Canvas, VistasProfilerCenote, CicloDiaNocheCenote, CenoteUIScreenFade, CanvasGroup, CenoteHUDController
  ZonaSegura [activo] — 
    PanelEstados [activo] — Image, CanvasRenderer
      BordeSutil [activo] — Image, CanvasRenderer
      EstadoActual [activo] — CanvasRenderer, TextMeshProUGUI
      Botones [activo] — HorizontalLayoutGroup
        Normal [activo] — Image, CanvasRenderer, Button, CenoteUIButton
          BordeSutil [activo] — Image, CanvasRenderer
          Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
          Icono [activo] — Image, CanvasRenderer
        Dañado [activo] — Image, CanvasRenderer, Button, CenoteUIButton
          BordeSutil [activo] — Image, CanvasRenderer
          Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
          Icono [activo] — Image, CanvasRenderer
        Contaminado [activo] — Button, Image, CanvasRenderer, CenoteUIButton
          BordeSutil [activo] — Image, CanvasRenderer
          Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
          Icono [activo] — Image, CanvasRenderer
      NotaEducativa [activo] — TextMeshProUGUI, CanvasRenderer
    CambiarDiaNoche [activo] — Image, CanvasRenderer, Button, CenoteUIButton
      BordeSutil [activo] — Image, CanvasRenderer
      Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
      Icono [activo] — Image, CanvasRenderer
    SelectorCamaras [activo] — HorizontalLayoutGroup
      Vista actual [activo] — CenoteUIButton, Button, Image, CanvasRenderer
        BordeSutil [activo] — Image, CanvasRenderer
        Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
        Icono [activo] — Image, CanvasRenderer
      Alejada [activo] — CenoteUIButton, Button, Image, CanvasRenderer
        BordeSutil [activo] — Image, CanvasRenderer
        Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
        Icono [activo] — Image, CanvasRenderer
      Lejana [activo] — CenoteUIButton, Button, Image, CanvasRenderer
        BordeSutil [activo] — Image, CanvasRenderer
        Etiqueta [activo] — TextMeshProUGUI, CanvasRenderer
        Icono [activo] — Image, CanvasRenderer
EventSystem [activo] — InputSystemUIInputModule, EventSystem
Main Camera [activo] — AudioListener, Camera, UniversalAdditionalCameraData
```

### Componentes propios: referencias y valores

#### CenoteUIButton en `CanvasPrincipal/ZonaSeguraMenu/PantallaObjetivo/VolverInicio`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "CanvasPrincipal/ZonaSeguraMenu/PantallaObjetivo/VolverInicio/Etiqueta [MonoBehaviour]",
  "icon": "CanvasPrincipal/ZonaSeguraMenu/PantallaObjetivo/VolverInicio/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `CanvasPrincipal/ZonaSeguraMenu/VolverAlMenu`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "CanvasPrincipal/ZonaSeguraMenu/VolverAlMenu/Etiqueta [MonoBehaviour]",
  "icon": "CanvasPrincipal/ZonaSeguraMenu/VolverAlMenu/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/CambiarDiaNoche`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "ControlesCenote/ZonaSegura/CambiarDiaNoche/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/CambiarDiaNoche/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/PanelEstados/Botones/Normal`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Normal/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Normal/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/AccederAlCenote`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/AccederAlCenote/Etiqueta [MonoBehaviour]",
  "icon": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/AccederAlCenote/Icono [MonoBehaviour]",
  "secondaryIcon": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/AccederAlCenote/Flecha [MonoBehaviour]",
  "primaryAction": 1
}
```

#### CenoteUIButton en `CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos/VolverInicio`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos/VolverInicio/Etiqueta [MonoBehaviour]",
  "icon": "CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos/VolverInicio/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIScreenFade en `CanvasPrincipal/ZonaSeguraMenu/PantallaObjetivo`

Código: [CenoteUIScreenFade.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs)

```json
{
  "duration": 0.22
}
```

#### CenoteUIScreenFade en `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio`

Código: [CenoteUIScreenFade.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs)

```json
{
  "duration": 0.22
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/SelectorCamaras/Vista actual`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 1,
  "label": "ControlesCenote/ZonaSegura/SelectorCamaras/Vista actual/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/SelectorCamaras/Vista actual/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/Creditos`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/Creditos/Etiqueta [MonoBehaviour]",
  "icon": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/Creditos/Icono [MonoBehaviour]",
  "secondaryIcon": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/Creditos/Flecha [MonoBehaviour]",
  "primaryAction": 0
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/PanelEstados/Botones/Dañado`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 1,
  "selected": 0,
  "label": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Dañado/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Dañado/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/SelectorCamaras/Lejana`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "ControlesCenote/ZonaSegura/SelectorCamaras/Lejana/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/SelectorCamaras/Lejana/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIScreenFade en `CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos`

Código: [CenoteUIScreenFade.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs)

```json
{
  "duration": 0.22
}
```

#### MenuCenote en `CanvasPrincipal`

Código: [MenuCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs)

```json
{
  "inicio": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio",
  "objetivo": "CanvasPrincipal/ZonaSeguraMenu/PantallaObjetivo",
  "creditos": "CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos",
  "fondo": "CanvasPrincipal/FondoMenu",
  "botonVolver": "CanvasPrincipal/ZonaSeguraMenu/VolverAlMenu",
  "contenidoCenote": "CenoteVivoRoot",
  "controlesCenote": "ControlesCenote",
  "zonaSegura": "CanvasPrincipal/ZonaSeguraMenu [RectTransform]",
  "logoUniversidad": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Resources/UI/Marista.png",
  "espaciosLogo": [
    "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Identidad/TarjetaLogoUniversidad/LogoUniversidad [MonoBehaviour]",
    "CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos/Viewport/Contenido/TarjetaLogoUniversidad/LogoUniversidad [MonoBehaviour]"
  ],
  "etiquetasLogo": [
    "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Identidad/TarjetaLogoUniversidad/EspacioParaLogo",
    "CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos/Viewport/Contenido/TarjetaLogoUniversidad/EspacioParaLogo"
  ]
}
```

#### AmbienteCenote en `CenoteVivoRoot/Cenote_Remodelado`

Código: [AmbienteCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs)

```json
{
  "cardumen": "CenoteVivoRoot/VidaCenote/VolumenPeces [MonoBehaviour]",
  "cicloDiaNoche": "ControlesCenote [MonoBehaviour]",
  "agua": "CenoteVivoRoot/Cenote_Remodelado/AguaRemodelada [MeshRenderer]",
  "materialesAgua": [
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Ambiente/Agua_Normal.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Ambiente/Agua_Danado.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Ambiente/Agua_Contaminado.mat"
  ],
  "vegetacion": [
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_0 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_1 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_2 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_3 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_4 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_5 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_6 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_7 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_0 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_1 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_2 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_3 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_4 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_5 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_6 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_7 [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_0/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_1/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_2/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_3/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_4/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_5/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_6/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/VegetacionBorde_7/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_0/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_1/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_2/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_3/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_4/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_5/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_6/AnclajesVegetales [MeshRenderer]",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_7/AnclajesVegetales [MeshRenderer]"
  ],
  "materialesVegetacion": [
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Ambiente/Vegetacion_Normal.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Ambiente/Vegetacion_Danado.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Ambiente/Vegetacion_Contaminado.mat"
  ],
  "escombros": "CenoteVivoRoot/Cenote_Remodelado/EscombrosEstadoDanado",
  "vegetacionReducible": [
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_1",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_3",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_5",
    "CenoteVivoRoot/Cenote_Remodelado/LianasYDoselVisible/LianasDosel_7"
  ],
  "colorNormal": {
    "r": 0.48504806,
    "g": 0.9127316,
    "b": 0.9433962,
    "a": 1
  },
  "colorDanado": {
    "r": 0.58,
    "g": 0.61,
    "b": 0.58,
    "a": 1
  },
  "colorContaminado": {
    "r": 0.25,
    "g": 0.18,
    "b": 0.09,
    "a": 1
  },
  "densidadNormal": 0.024,
  "densidadDanado": 0.045,
  "densidadContaminado": 0.085
}
```

#### CardumenCenote en `CenoteVivoRoot/VidaCenote/VolumenPeces`

Código: [CardumenCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs)

```json
{
  "prefabPez": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Prefabs/PezCenote.prefab",
  "materialesVariantes": [
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Plata.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Oliva.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Arena.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Azulado.mat"
  ],
  "cantidadMaxima": 56,
  "extension": {
    "x": 13,
    "y": 4.5,
    "z": 13
  },
  "velocidad": {
    "x": 0.3,
    "y": 0.65
  },
  "longitud": {
    "x": 0.28,
    "y": 0.42
  },
  "estado": 0
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/PanelEstados/Botones/Contaminado`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 2,
  "selected": 0,
  "label": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Contaminado/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Contaminado/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### CenoteUIButton en `ControlesCenote/ZonaSegura/SelectorCamaras/Alejada`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "ControlesCenote/ZonaSegura/SelectorCamaras/Alejada/Etiqueta [MonoBehaviour]",
  "icon": "ControlesCenote/ZonaSegura/SelectorCamaras/Alejada/Icono [MonoBehaviour]",
  "secondaryIcon": null,
  "primaryAction": 0
}
```

#### ControlesCenote en `ControlesCenote`

Código: [ControlesCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs)

```json
{
  "cardumen": "CenoteVivoRoot/VidaCenote/VolumenPeces [MonoBehaviour]",
  "estado": "ControlesCenote/ZonaSegura/PanelEstados/EstadoActual [MonoBehaviour]",
  "zonaSegura": "ControlesCenote/ZonaSegura [RectTransform]",
  "normal": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Normal [MonoBehaviour]",
  "danado": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Dañado [MonoBehaviour]",
  "contaminado": "ControlesCenote/ZonaSegura/PanelEstados/Botones/Contaminado [MonoBehaviour]"
}
```

#### VistasProfilerCenote en `ControlesCenote`

Código: [VistasProfilerCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs)

```json
{
  "camara": "Main Camera [Camera]",
  "cenote": "CenoteVivoRoot [Transform]",
  "zonaSegura": "ControlesCenote/ZonaSegura [RectTransform]",
  "distanciaAlejada": 30,
  "distanciaLejana": 70,
  "botones": [
    "ControlesCenote/ZonaSegura/SelectorCamaras/Vista actual [MonoBehaviour]",
    "ControlesCenote/ZonaSegura/SelectorCamaras/Alejada [MonoBehaviour]",
    "ControlesCenote/ZonaSegura/SelectorCamaras/Lejana [MonoBehaviour]"
  ]
}
```

#### CicloDiaNocheCenote en `ControlesCenote`

Código: [CicloDiaNocheCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs)

```json
{
  "sol": "CenoteVivoRoot/Cenote/Illumination/Directional Light [Light]",
  "faroles": [
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_1/LuzCalida [Light]",
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_2/LuzCalida [Light]",
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_3/LuzCalida [Light]",
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_4/LuzCalida [Light]"
  ],
  "bombillas": [
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_1/DifusorCalido [MeshRenderer]",
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_2/DifusorCalido [MeshRenderer]",
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_3/DifusorCalido [MeshRenderer]",
    "CenoteVivoRoot/IluminacionDiaNoche/FarolColgante_4/DifusorCalido [MeshRenderer]"
  ],
  "cieloPlantilla": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/DiaNoche/CieloDiaNoche.mat",
  "emisionPlantilla": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/DiaNoche/FarolCalido.mat",
  "ambiente": "CenoteVivoRoot/Cenote_Remodelado [MonoBehaviour]",
  "boton": "ControlesCenote/ZonaSegura/CambiarDiaNoche [MonoBehaviour]",
  "etiqueta": "ControlesCenote/ZonaSegura/CambiarDiaNoche/Etiqueta [MonoBehaviour]",
  "duracionCiclo": 5,
  "direccionSolar": 67.2,
  "intensidadFaroles": 9
}
```

#### CenoteUIScreenFade en `ControlesCenote`

Código: [CenoteUIScreenFade.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs)

```json
{
  "duration": 0.22
}
```

#### CenoteHUDController en `ControlesCenote`

Código: [CenoteHUDController.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs)

```json
{
  "ciclo": "ControlesCenote [MonoBehaviour]",
  "iconoDiaNoche": "ControlesCenote/ZonaSegura/CambiarDiaNoche/Icono [MonoBehaviour]",
  "sol": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Sprites/IconoSol.png",
  "luna": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Sprites/IconoLuna.png"
}
```

#### CenoteUIButton en `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/ObjetivoDelProyecto`

Código: [CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

```json
{
  "theme": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/TemaCenote.asset",
  "accent": 0,
  "selected": 0,
  "label": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/ObjetivoDelProyecto/Etiqueta [MonoBehaviour]",
  "icon": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/ObjetivoDelProyecto/Icono [MonoBehaviour]",
  "secondaryIcon": "CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/ObjetivoDelProyecto/Flecha [MonoBehaviour]",
  "primaryAction": 0
}
```

### OnClick persistentes

| Objeto | Método | Destino |
|---|---|---|
| `CanvasPrincipal/ZonaSeguraMenu/PantallaObjetivo/VolverInicio` | `MostrarInicio` | `CanvasPrincipal [MonoBehaviour]` |
| `CanvasPrincipal/ZonaSeguraMenu/VolverAlMenu` | `MostrarInicio` | `CanvasPrincipal [MonoBehaviour]` |
| `ControlesCenote/ZonaSegura/PanelEstados/Botones/Normal` | `Normal` | `ControlesCenote [MonoBehaviour]` |
| `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/AccederAlCenote` | `AccederAlCenote` | `CanvasPrincipal [MonoBehaviour]` |
| `CanvasPrincipal/ZonaSeguraMenu/PantallaCreditos/VolverInicio` | `MostrarInicio` | `CanvasPrincipal [MonoBehaviour]` |
| `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/Creditos` | `MostrarCreditos` | `CanvasPrincipal [MonoBehaviour]` |
| `ControlesCenote/ZonaSegura/PanelEstados/Botones/Dañado` | `Danado` | `ControlesCenote [MonoBehaviour]` |
| `ControlesCenote/ZonaSegura/PanelEstados/Botones/Contaminado` | `Contaminado` | `ControlesCenote [MonoBehaviour]` |
| `CanvasPrincipal/ZonaSeguraMenu/PantallaInicio/Viewport/Contenido/Navegacion/ObjetivoDelProyecto` | `MostrarObjetivo` | `CanvasPrincipal [MonoBehaviour]` |

Los botones de cámaras se conectan en `VistasProfilerCenote.Start`; día/noche se conecta en `CicloDiaNocheCenote.Awake`. Sus listas persistentes vacías no significan que estén desconectados.

## CenoteVivo_AltaCalidad

Archivo: [CenoteVivo_AltaCalidad.unity](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/Scenes/CenoteVivo_AltaCalidad.unity)

74 bloques GameObject explícitos y 0 bloques PrefabInstance en el archivo; no es el conteo total expandido del Editor.

### Árbol serializado, con instancias externas sin expandir

Cada línea indica nombre, estado propio y componentes.

```text
Cenote_AltaCalidad [activo] — 
  CavidadCaliza_HD [activo] — MeshRenderer, MeshFilter
  BordeTerreno_HD [activo] — MeshRenderer, MeshFilter
  ExteriorCaliza_HD [activo] — MeshRenderer, MeshFilter
  Tunel_01_HD [activo] — MeshRenderer, MeshFilter
  Tunel_02_HD [activo] — MeshRenderer, MeshFilter
  Tunel_03_HD [activo] — MeshRenderer, MeshFilter
  FormacionesCalcareas [activo] — 
    Minerales_0 [activo] — MeshRenderer, MeshFilter
    Minerales_1 [activo] — MeshRenderer, MeshFilter
    Minerales_2 [activo] — MeshRenderer, MeshFilter
    Minerales_3 [activo] — MeshRenderer, MeshFilter
    Minerales_4 [activo] — MeshRenderer, MeshFilter
    Minerales_5 [activo] — MeshRenderer, MeshFilter
    Minerales_6 [activo] — MeshRenderer, MeshFilter
    Minerales_7 [activo] — MeshRenderer, MeshFilter
    Minerales_8 [activo] — MeshRenderer, MeshFilter
    Minerales_9 [activo] — MeshRenderer, MeshFilter
    Minerales_10 [activo] — MeshRenderer, MeshFilter
    Minerales_11 [activo] — MeshRenderer, MeshFilter
    Minerales_12 [activo] — MeshRenderer, MeshFilter
    Minerales_13 [activo] — MeshRenderer, MeshFilter
    Minerales_14 [activo] — MeshRenderer, MeshFilter
    Minerales_15 [activo] — MeshRenderer, MeshFilter
    Minerales_16 [activo] — MeshRenderer, MeshFilter
    Minerales_17 [activo] — MeshRenderer, MeshFilter
    Minerales_18 [activo] — MeshRenderer, MeshFilter
    Minerales_19 [activo] — MeshRenderer, MeshFilter
    Minerales_20 [activo] — MeshRenderer, MeshFilter
    Minerales_21 [activo] — MeshRenderer, MeshFilter
    Minerales_22 [activo] — MeshRenderer, MeshFilter
    Minerales_23 [activo] — MeshRenderer, MeshFilter
  VegetacionDensa [activo] — 
    TroncosRaices_0 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_0 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_1 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_1 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_2 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_2 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_3 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_3 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_4 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_4 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_5 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_5 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_6 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_6 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_7 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_7 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_8 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_8 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_9 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_9 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_10 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_10 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_11 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_11 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_12 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_12 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_13 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_13 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_14 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_14 [activo] — MeshRenderer, MeshFilter
    TroncosRaices_15 [activo] — MeshRenderer, MeshFilter
    HojasHelechos_15 [activo] — MeshRenderer, MeshFilter
  EspejoAgua_HD [activo] — MeshRenderer, MeshFilter
  VidaAcuatica_HD [activo] — CardumenCenote
LuzIndirectaAgua [activo] — Light, UniversalAdditionalLightData
LuzSuaveDelCielo [activo] — Light, UniversalAdditionalLightData
Main Camera [activo] — UniversalAdditionalCameraData, AudioListener, Camera
PerfilGraficoSoloEstaEscena [activo] — PerfilGraficoHD
ReflejosDelCenote [activo] — ReflectionProbe
SolEntreElDosel [activo] — Light, UniversalAdditionalLightData
TratamientoCinematico [activo] — Volume
```

### Componentes propios: referencias y valores

#### CardumenCenote en `Cenote_AltaCalidad/VidaAcuatica_HD`

Código: [CardumenCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs)

```json
{
  "prefabPez": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Prefabs/PezCenote.prefab",
  "materialesVariantes": [
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Plata.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Oliva.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Arena.mat",
    "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Materials/Pez_Var_Azulado.mat"
  ],
  "cantidadMaxima": 60,
  "extension": {
    "x": 9,
    "y": 2.2,
    "z": 9
  },
  "velocidad": {
    "x": 0.25,
    "y": 0.6
  },
  "longitud": {
    "x": 0.24,
    "y": 0.45
  },
  "estado": 0
}
```

#### PerfilGraficoHD en `PerfilGraficoSoloEstaEscena`

Código: [PerfilGraficoHD.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/PerfilGraficoHD.cs)

```json
{
  "perfil": "/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/Cenote_AltaCalidad_RP.asset"
}
```

### OnClick persistentes

| Objeto | Método | Destino |
|---|---|---|

Esta escena no contiene el sistema de navegación/HUD de la principal.

