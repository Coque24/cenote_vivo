> Actualización del 12 de noviembre de 2026. El cenote de la escena principal fue sustituido por el FBX. Lee primero [Cambio_FBX_20261112.md](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Documentacion/Cambio_FBX_20261112.md). El contenido siguiente conserva la revisión histórica del 11 de noviembre.

# Funciones de los scripts C#

Catálogo del código propio encontrado el 11 de noviembre de 2026. Incluye métodos públicos, privados y constructores; las firmas y líneas corresponden a esta revisión. Las lambdas internas no se presentan como API independiente. Las propiedades y eventos principales se explican en la guía de continuidad.

Los métodos de `Editor/` son herramientas de generación/edición: no se deben invocar como inicialización del juego. Los métodos Awake, Start, OnEnable, OnDisable y Update son mensajes que Unity llama automáticamente.

## PerfilGraficoHD

Archivo: [Assets/CenoteVivo/AltaCalidad/PerfilGraficoHD.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/PerfilGraficoHD.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void OnEnable()` | Guarda QualitySettings.renderPipeline y aplica el perfil HD. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/PerfilGraficoHD.cs:10) |
| `void OnDisable()` | Restaura el pipeline anterior. | [L11](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/AltaCalidad/PerfilGraficoHD.cs:11) |

## AnclajesCenote

Archivo: [Assets/CenoteVivo/Editor/AnclajesCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static Vector3 Closest(Vector3 p,Vector3 a,Vector3 b,Vector3 c)` | Punto más cercano sobre un triángulo. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:10) |
| `public Surface(MeshFilter f)` | Constructor de la superficie auxiliar a partir de MeshFilter. | [L22](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:22) |
| `public Vector3 Nearest(Vector3 p)` | Obtiene el punto superficial más cercano. | [L23](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:23) |
| `static Transform Find(string name)` | Busca un objeto de la escena o un hijo por nombre; lanza excepción si falta. | [L25](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:25) |
| `static Surface[] Surfaces()` | Recoge los triángulos mundiales de CavidadCaliza y BordeTerreno. | [L26](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:26) |
| `static Vector3 Nearest(Surface[] ss,Vector3 p)` | Obtiene el punto superficial más cercano. | [L27](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:27) |
| `static List<List<int>> Components(Mesh m)` | Separa componentes conectados de una Mesh con union-find. | [L28](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:28) |
| `static Vector3 RootOf(MeshFilter f,List<int> component)` | Promedia los cinco primeros vértices del tubo para estimar su origen. | [L34](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:34) |
| `public static string Auditar()` | Mide bases originales y escribe Auditoria_Anclajes.txt en una ruta absoluta del chat anterior. | [L35](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:35) |
| `static void Tube(List<Vector3> vs,List<int> ts,List<Color> cs,Transform parent,Vector3 a,Vector3 b,float radius,Color color)` | Genera un tubo poligonal siguiendo puntos o entre dos extremos. | [L43](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:43) |
| `static void Rebuild(Transform group)` | Reconstruye la Mesh combinada de un racimo desde Fuentes_Editables. | [L49](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:49) |
| `public static string Aplicar()` | Crea soportes/puentes vegetales, mueve estalactitas, reconstruye y guarda la escena; evita repetir si ya hay AnclajesVegetales. | [L56](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:56) |
| `public static string Verificar()` | Mide extremos de anclajes existentes y escribe Anclajes_Verificacion.txt. | [L82](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:82) |
| `public static string CompletarHojasLejanas()` | Añade conexiones de hojas excluidas por distancia; ejecutado ya, repetirlo puede duplicarlas. | [L94](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/AnclajesCenote.cs:94) |

## CrearCenoteAltaCalidad

Archivo: [Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `public int Add(Vector3 p,Color col,Vector2 q=default)` | Añade vértice a la geometría, o crea/recupera un hijo UI según el archivo. | [L16](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:16) |
| `public void Tri(int a,int b,int d,Vector3 n)` | Añade un triángulo con orientación controlada. | [L17](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:17) |
| `public Mesh Mesh(string name)` | Construye Mesh desde listas de vértices/índices/colores. | [L18](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:18) |
| `static float Noise(Vector3 p)` | Ruido procedural para refinar la roca HD. | [L20](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:20) |
| `static Mesh Refine(Mesh src,int levels)` | Subdivide/refina la malla de origen. | [L21](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:21) |
| `static GameObject Render(string name,Mesh mesh,Material material,Transform parent,bool shadows=true)` | Crea objeto renderizable y guarda/asigna su Mesh y material. | [L33](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:33) |
| `static Material Mat(string name,Texture baseTex,Texture normal,Texture moss,Color tint,float vegetation=0)` | Crea o recupera/configura un material. | [L37](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:37) |
| `static void Tube(Geo g,List<Vector3> path,float radius,Color col,int sides=10)` | Genera un tubo poligonal siguiendo puntos o entre dos extremos. | [L41](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:41) |
| `static void Leaf(Geo g,Vector3 origin,Vector3 dir,float len,float width,Color color)` | Genera geometría de hoja. | [L47](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:47) |
| `static void Formation(Geo g,Vector3 basePos,float length,float width,float seed,bool hanging=true)` | Genera formación calcárea colgante o ascendente. | [L53](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:53) |
| `public static string Crear()` | Crea la escena HD independiente, sus meshes, vegetación, agua y perfil gráfico. | [L59](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:59) |
| `static void ActualizarMesh(string name,Mesh mesh)` | Actualiza los datos de un Mesh HD existente y sus bounds. | [L133](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:133) |
| `public static string RepararFollaje()` | Regenera las meshes HD de ramas y hojas con otra distribución; reemplaza ediciones manuales. | [L134](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearCenoteAltaCalidad.cs:134) |

## CrearMenuCenote

Archivo: [Assets/CenoteVivo/Editor/CrearMenuCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static RectTransform Rect(string n,Transform p)` | Crea un objeto UI con RectTransform y lo asigna al padre. | [L13](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:13) |
| `static void Fill(RectTransform r)` | Extiende el RectTransform al área de su padre. | [L14](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:14) |
| `static void Height(RectTransform r,float h)` | Configura la altura preferida/mínima mediante LayoutElement. | [L15](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:15) |
| `static TMPro.TextMeshProUGUI Text(string n,Transform p,string value,int size,float h=0,bool center=false)` | Crea o configura un texto TMP. | [L16](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:16) |
| `static UnityEngine.UI.Button Button(string n,Transform p,string label,UnityEngine.Events.UnityAction action,bool primary=false)` | Crea un botón y enlaza su acción persistente. | [L22](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:22) |
| `static Transform Page(string name,Transform safe,out GameObject page)` | Crea una pantalla con ScrollRect, viewport y contenido. | [L31](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:31) |
| `static void Logo(Transform parent)` | Crea el espacio del logo y su texto provisional. | [L43](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:43) |
| `static void Credit(Transform p,string label,string value)` | Añade una fila académica al contenido. | [L50](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:50) |
| `public static string Crear()` | Generador del menú inicial, con layout originalmente vertical; ya superado por el rediseño. | [L55](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/CrearMenuCenote.cs:55) |

## DensidadEstalactitas

Archivo: [Assets/CenoteVivo/Editor/DensidadEstalactitas.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/DensidadEstalactitas.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `public static string Crear()` | Generador inicial de estalactitas, fuentes editables y racimos combinados. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/DensidadEstalactitas.cs:10) |
| `static void Combinar(GameObject group,Material material)` | Combina las fuentes de un racimo y configura su LOD de ocultación. | [L74](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/DensidadEstalactitas.cs:74) |
| `public static void Reconstruir()` | Reconstruye los grupos desde fuentes; guarda assets y marca la escena modificada, sin SaveScene explícito. | [L88](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/DensidadEstalactitas.cs:88) |

## MejorarCenote

Archivo: [Assets/CenoteVivo/Editor/MejorarCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static RectTransform Rect(string nombre,Transform padre)` | Crea un objeto UI con RectTransform y lo asigna al padre. | [L8](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarCenote.cs:8) |
| `static TMPro.TextMeshProUGUI Texto(string nombre,Transform padre,string contenido,int size)` | Crea texto TMP usando la fuente existente. | [L12](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarCenote.cs:12) |
| `static UnityEngine.UI.Button Boton(string nombre,Transform padre,UnityEngine.Events.UnityAction accion)` | Crea un botón y enlaza su acción persistente. | [L18](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarCenote.cs:18) |
| `public static string CrearUI()` | Generador antiguo del HUD de tres estados. | [L27](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarCenote.cs:27) |
| `public static string AjustarEscena()` | Ajuste histórico de volumen, agua, rayos y puntos vegetales; puede reemplazar valores actuales. | [L51](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarCenote.cs:51) |

## MejorarMenuCenote

Archivo: [Assets/CenoteVivo/Editor/MejorarMenuCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static MejorarMenuCenote()` | Constructor estático: registra TryPending en EditorApplication.delayCall. | [L16](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:16) |
| `static void TryPending()` | Ejecuta Apply solo si existe MenuVisualPendiente.txt; reintenta durante compilación/actualización. | [L17](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:17) |
| `static Color Hex(string h)` | Convierte un hexadecimal a Color. | [L25](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:25) |
| `static RectTransform R(Transform t)` | Convierte un Transform a RectTransform. | [L26](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:26) |
| `static void Box(Transform t,float x,float y,float w,float h)` | Configura un rectángulo UI o genera un bloque geométrico, según archivo. | [L27](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:27) |
| `static Transform Child(Transform p,string n)` | Obtiene un hijo esperado por nombre. | [L32](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:32) |
| `static Transform New(Transform p,string n)` | Crea o recupera un hijo UI. | [L33](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:33) |
| `static UnityEngine.UI.Image Image(Transform t,Color c,bool rounded=false)` | Configura un componente Image. | [L38](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:38) |
| `static TMPro.TextMeshProUGUI Label(Transform t,string value,float size,Color color,bool bold=false)` | Configura texto TMP. | [L45](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:45) |
| `static void FreeLayout(Transform p)` | Retira componentes automáticos de layout para colocar manualmente. | [L54](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:54) |
| `static void PrepareSprites()` | Configura los sprites del diseño anterior. | [L59](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:59) |
| `public static void Apply()` | Aplica el diseño anterior Marista; puede sobrescribir el diseño inmersivo. | [L80](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:80) |
| `static void CapturePreview()` | Captura una previsualización del menú usando APIs del Editor. | [L127](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:127) |
| `static void StyleButton(Transform t,string label,Color bg,Color fg,float x,float y,float w,float h,float size)` | Aplica el estilo del menú anterior. | [L146](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/MejorarMenuCenote.cs:146) |

## PrepararAmbienteCenote

Archivo: [Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `public int Add(Vector3 p,Color col)` | Añade vértice a la geometría, o crea/recupera un hijo UI según el archivo. | [L14](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:14) |
| `public void Tri(int a,int b,int d,Vector3 n)` | Añade un triángulo con orientación controlada. | [L15](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:15) |
| `public void Quad(Vector3 a,Vector3 b,Vector3 d,Vector3 e,Color col)` | Añade una cara de cuatro vértices. | [L16](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:16) |
| `public Mesh Mesh(string name)` | Construye Mesh desde listas de vértices/índices/colores. | [L17](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:17) |
| `static void Leaf(Geo g,Vector3 p,Vector3 dir,float len,float width,Color col)` | Genera geometría de hoja. | [L19](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:19) |
| `static void Tube(Geo g,List<Vector3> path,float radius,Color col,int sides=5)` | Genera un tubo poligonal siguiendo puntos o entre dos extremos. | [L25](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:25) |
| `static void Box(Geo g,Vector3 center,Vector3 size,Quaternion rotation,Color col)` | Configura un rectángulo UI o genera un bloque geométrico, según archivo. | [L31](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:31) |
| `static GameObject Render(string name,Geo geo,Material mat,Transform parent)` | Crea objeto renderizable y guarda/asigna su Mesh y material. | [L37](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:37) |
| `public static string Crear()` | Genera materiales por estado, lianas/dosel y escombros; asigna AmbienteCenote. | [L41](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararAmbienteCenote.cs:41) |

## PrepararDiaNocheCenote

Archivo: [Assets/CenoteVivo/Editor/PrepararDiaNocheCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararDiaNocheCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static Material Mat(string name, Shader shader, Color color)` | Crea o recupera/configura un material. | [L12](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararDiaNocheCenote.cs:12) |
| `static GameObject Part(PrimitiveType type,string name,Transform parent,Vector3 position,Vector3 scale,Material material)` | Crea una primitiva con material y elimina su Collider. | [L21](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararDiaNocheCenote.cs:21) |
| `static void Combine(Transform root,Material material,string name)` | Combina la estructura de un farol en una sola Mesh. | [L26](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararDiaNocheCenote.cs:26) |
| `public static string Crear()` | Genera faroles, cielo, terreno, volumen y referencias de iluminación; no es necesario repetirlo. | [L35](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararDiaNocheCenote.cs:35) |

## PrepararPeces

Archivo: [Assets/CenoteVivo/Editor/PrepararPeces.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararPeces.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `public static string Crear()` | Generador inicial: normaliza FBX, crea LOD/prefab y VolumenPeces; guarda la escena principal. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/PrepararPeces.cs:10) |

## RedisenarUICenote

Archivo: [Assets/CenoteVivo/Editor/RedisenarUICenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static RectTransform R(Transform t)` | Convierte un Transform a RectTransform. | [L15](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:15) |
| `static Transform Find(Transform p,string name)` | Busca un objeto de la escena o un hijo por nombre; lanza excepción si falta. | [L16](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:16) |
| `static Transform Add(Transform p,string name)` | Añade vértice a la geometría, o crea/recupera un hijo UI según el archivo. | [L17](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:17) |
| `static void Box(Transform t,float x0,float y0,float x1,float y1)` | Configura un rectángulo UI o genera un bloque geométrico, según archivo. | [L22](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:22) |
| `static void TopLeft(Transform t,float x,float y,float w,float h)` | Posiciona RectTransform desde esquina superior izquierda. | [L26](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:26) |
| `static UnityEngine.UI.Image Img(Transform t,Color color,Sprite sprite=null,bool sliced=false)` | Configura Image, sprite, tipo y raycastTarget. | [L30](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:30) |
| `static TMPro.TextMeshProUGUI Text(Transform t,string value,float size,Color color,bool bold=false,TMPro.TextAlignmentOptions align=TMPro.TextAlignmentOptions.MidlineLeft)` | Crea o configura un texto TMP. | [L35](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:35) |
| `static void Height(Transform t,float h)` | Configura la altura preferida/mínima mediante LayoutElement. | [L41](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:41) |
| `static Sprite Sprite(string name)` | Carga un Sprite de la carpeta de UI. | [L45](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:45) |
| `static void Fade(Transform t)` | Añade CanvasGroup y CenoteUIScreenFade. | [L46](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:46) |
| `static void Outline(Transform parent)` | Añade borde gráfico sutil. | [L51](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:51) |
| `static UnityEngine.UI.Image Icon(Transform parent,string id,float x0,float y0,float x1,float y1)` | Crea/configura el icono hijo. | [L56](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:56) |
| `static CenoteUIButton Style(UnityEngine.UI.Button button,string icon,string title,bool primary=false,CenoteUIButton.Accent accent=CenoteUIButton.Accent.Primary,bool arrows=false)` | Configura Button, TMP, iconos, colores y CenoteUIButton. | [L60](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:60) |
| `static void MakeTexture(string path,bool border,bool gradient=false)` | Genera textura de superficie, borde o gradiente. | [L75](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:75) |
| `static void PrepareAssets()` | Prepara tema, sprites y atlas usados por el rediseño. | [L93](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:93) |
| `static void Back(Transform t,Transform page)` | Reubica y estiliza el botón de regreso. | [L122](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:122) |
| `static void LayoutMenu(MenuCenote m)` | Organiza inicio: identidad, logo y navegación. | [L128](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:128) |
| `static void LayoutObjective(MenuCenote m)` | Organiza objetivo y captura real. | [L157](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:157) |
| `static void LayoutCredits(MenuCenote m)` | Organiza logo y filas de créditos. | [L175](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:175) |
| `static void LayoutHUD(MenuCenote m,ControlesCenote c)` | Organiza estados, cámaras y día/noche, conservando sus controladores. | [L200](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:200) |
| `static void MakePrefabs(MenuCenote m)` | Guarda las plantillas de botón y tarjeta. | [L225](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:225) |
| `public static string AjustarLectura()` | Refuerza fondo del objetivo, aviso de desplazamiento y overflow de textos; guarda escena. | [L236](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:236) |
| `public static string Aplicar()` | Genera el rediseño inmersivo si no existe; exige escena principal guardada y fuera de Play. | [L250](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RedisenarUICenote.cs:250) |

## RemodelarCenote

Archivo: [Assets/CenoteVivo/Editor/RemodelarCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `public int Add(Vector3 p,Color color)` | Añade vértice a la geometría, o crea/recupera un hijo UI según el archivo. | [L18](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:18) |
| `public void Tri(int a,int b,int d,Vector3 facing)` | Añade un triángulo con orientación controlada. | [L19](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:19) |
| `public void Quad(Vector3 a,Vector3 b,Vector3 d,Vector3 e,Vector3 facing,Color color)` | Añade una cara de cuatro vértices. | [L20](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:20) |
| `public Mesh Mesh(string name)` | Construye Mesh desde listas de vértices/índices/colores. | [L21](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:21) |
| `public Portal(int c,int l,int h)` | Constructor de los índices/alturas de un hueco de túnel. | [L23](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:23) |
| `static float Radius(float a,int j)` | Calcula el radio irregular de un anillo de la cavidad. | [L25](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:25) |
| `static Vector3 Point(int j,int i)` | Calcula un punto de la cavidad a partir de anillo/sector. | [L26](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:26) |
| `static Color RockColor(float y)` | Obtiene el color de roca según altura. | [L32](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:32) |
| `static GameObject Render(string name,Mesh mesh,Material mat,Transform parent)` | Crea objeto renderizable y guarda/asigna su Mesh y material. | [L33](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:33) |
| `static Material Material(string shader,string name)` | Crea y guarda un material con el shader indicado. | [L37](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:37) |
| `static void Leaf(Geo geo,Vector3 p,Vector3 dir,float length,float width,Color col)` | Genera geometría de hoja. | [L38](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:38) |
| `static void Tube(Geo geo,List<Vector3> path,float radius,Color col)` | Genera un tubo poligonal siguiendo puntos o entre dos extremos. | [L42](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:42) |
| `public static string Crear()` | Genera cavidad, tres túneles, terreno, agua y vegetación; desactiva piezas antiguas y reajusta estalactitas. | [L48](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/RemodelarCenote.cs:48) |

## VerificarUICenote

Archivo: [Assets/CenoteVivo/Editor/VerificarUICenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs)

Tipo: herramienta del Editor.

| Firma | Función | Código |
|---|---|---|
| `static Type Type(string n)` | Accede a un tipo interno de UnityEditor mediante reflexión. | [L12](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs:12) |
| `static object Group()` | Obtiene el grupo de tamaños de Game View. | [L13](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs:13) |
| `public static string Resolucion(int width,int height)` | Crea/selecciona un tamaño QA temporal de Game View. | [L18](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs:18) |
| `public static string Restaurar(int original)` | Vuelve al índice indicado y elimina tamaños llamados QA Cenote. | [L27](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs:27) |
| `public static string Click(UnityEngine.UI.Button button)` | Comprueba raycast del botón y ejecuta pointerClick; no simula Down/Up. | [L34](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs:34) |
| `public static string Inspeccionar(Transform root)` | Enumera tamaños fuera de pantalla y overflow de TMP activos. | [L44](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Editor/VerificarUICenote.cs:44) |

## AmbienteCenote

Archivo: [Assets/CenoteVivo/Scripts/AmbienteCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void Awake()` | Inicializa referencias/estado al cargar el componente. | [L20](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs:20) |
| `void OnEnable()` | Prepara el componente o suscribe sus eventos al activarlo; ver descripción del sistema en la guía. | [L21](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs:21) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L27](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs:27) |
| `void Aplicar(CardumenCenote.EstadoCenote estado)` | Asigna sharedMaterials, escombros, vegetación reducible y niebla; sincroniza con el ciclo. | [L32](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/AmbienteCenote.cs:32) |

## CardumenCenote

Archivo: [Assets/CenoteVivo/Scripts/CardumenCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `Vector3 Punto()` | Genera punto aleatorio dentro del elipsoide local reducido al 92%. | [L22](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:22) |
| `Vector3 Contener(Vector3 p)` | Limita los puntos al 96% del elipsoide. | [L23](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:23) |
| `void Start()` | Instancia cantidadMaxima peces una vez y asigna paleta compartida, tamaños y curvas. | [L28](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:28) |
| `void Update()` | Avanza solamente PecesVisibles usando deltaTime y actividad. | [L47](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:47) |
| `void Posicionar(ref Pez p,float dt)` | Evalúa Bézier y tangente, orienta el pez y encadena la siguiente curva. | [L52](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:52) |
| `public void PonerNormal()` | Cambia al enum Normal. | [L67](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:67) |
| `public void PonerDanado()` | Cambia al enum Danado. | [L68](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:68) |
| `public void PonerContaminado()` | Cambia al enum Contaminado. | [L69](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:69) |
| `public void CambiarEstado(EstadoCenote valor)` | Guarda el enum y aplica el estado, emitiendo el evento. | [L70](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:70) |
| `void AplicarEstado()` | Emite EstadoCambiado y ajusta población/actividad; no crea ni destruye peces por cambio. | [L71](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:71) |
| `void OnDrawGizmosSelected()` | Dibuja el elipsoide de nado al seleccionar el componente. | [L80](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:80) |
| `void OnValidate()` | Evita semiejes inferiores a 0,1 y reaplica estado durante Play. | [L84](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CardumenCenote.cs:84) |

## CicloDiaNocheCenote

Archivo: [Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void Awake()` | Clona un cielo y una emisión compartida, aplica a bombillas y conecta el botón. | [L30](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:30) |
| `void OnEnable()` | Guarda RenderSettings/sol previos y aplica el progreso solar actual. | [L38](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:38) |
| `public void Alternar()` | Invierte el destino mediante PonerNoche. | [L51](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:51) |
| `public void PonerNoche(bool noche)` | Actualiza destino/etiqueta/evento, detiene transición anterior y empieza la nueva. | [L52](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:52) |
| `IEnumerator Transicion(float destino)` | Interpola progreso solar lineal en tiempo no escalado; 5 s para el recorrido completo actual. | [L60](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:60) |
| `void Aplicar(float valor)` | Rota el sol, calcula oscuridad, cielo/ambiente, intensidad y emisión de faroles y niebla. | [L73](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:73) |
| `public void ActualizarNiebla()` | Combina la niebla del estado ambiental con el nivel nocturno. | [L91](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:91) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L99](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:99) |
| `void OnDestroy()` | Libera recursos y listeners al destruir el componente. | [L110](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/CicloDiaNocheCenote.cs:110) |

## ControlesCenote

Archivo: [Assets/CenoteVivo/Scripts/ControlesCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void OnEnable()` | Prepara el componente o suscribe sus eventos al activarlo; ver descripción del sistema en la guía. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:10) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L11](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:11) |
| `void EstadoCambiado(CardumenCenote.EstadoCenote e)` | Refresca el HUD ante el evento del cardumen. | [L12](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:12) |
| `void Start()` | Prepara el sistema al comenzar a ejecutarse. | [L13](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:13) |
| `void Update()` | Trabajo por frame; la guía detalla qué se calcula y cuándo. | [L14](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:14) |
| `void ActualizarZona()` | Convierte Screen.safeArea en anchors del RectTransform. | [L15](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:15) |
| `public void Normal()` | Solicita estado Normal al cardumen y refresca. | [L23](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:23) |
| `public void Danado()` | Solicita estado Danado al cardumen y refresca. | [L24](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:24) |
| `public void Contaminado()` | Solicita estado Contaminado al cardumen y refresca. | [L25](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:25) |
| `void Refrescar()` | Actualiza descripción ambiental y selección de los tres botones. | [L26](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:26) |
| `void Pintar(UnityEngine.UI.Button b,bool seleccionado)` | Usa CenoteUIButton.SetSelected; aplica un color simple si no existe ese estilo. | [L33](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/ControlesCenote.cs:33) |

## MenuCenote

Archivo: [Assets/CenoteVivo/Scripts/MenuCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void Awake()` | Inicializa referencias/estado al cargar el componente. | [L15](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:15) |
| `void Update()` | Trabajo por frame; la guía detalla qué se calcula y cuándo. | [L16](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:16) |
| `void ActualizarLogo()` | Asigna el sprite institucional a inicio y créditos, conserva proporciones y oculta textos provisionales. | [L21](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:21) |
| `void ActualizarZona()` | Actualiza los anchors según Screen.safeArea. | [L27](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:27) |
| `void Mostrar(GameObject pantalla,bool explorar)` | Activa la página solicitada, fondo, botón de regreso, contenido 3D y HUD; reinicia scroll informativo. | [L35](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:35) |
| `public void MostrarInicio()` | Muestra inicio y oculta la exploración. | [L50](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:50) |
| `public void MostrarObjetivo()` | Muestra el objetivo. | [L51](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:51) |
| `public void MostrarCreditos()` | Muestra créditos. | [L52](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:52) |
| `public void AccederAlCenote()` | Activa el contenido 3D y HUD sin cargar otra escena. | [L53](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/MenuCenote.cs:53) |

## VistasProfilerCenote

Archivo: [Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void Start()` | Prepara el sistema al comenzar a ejecutarse. | [L17](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs:17) |
| `public void CambiarVista(int vista)` | Índice 0 restaura cámara inicial; 1 y 2 calculan vista exterior elevada; actualiza selección. | [L30](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs:30) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L56](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs:56) |
| `void CrearBotones()` | Respaldo que crea tres botones si faltan referencias serializadas. | [L63](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/Scripts/VistasProfilerCenote.cs:63) |

## CenoteHUDController

Archivo: [Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void OnEnable()` | Prepara el componente o suscribe sus eventos al activarlo; ver descripción del sistema en la guía. | [L8](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs:8) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L9](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs:9) |
| `void Actualizar(bool noche)` | Pone icono de sol o luna según la acción siguiente del botón. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteHUDController.cs:10) |

## CenoteUIButton

Archivo: [Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void Awake()` | Inicializa referencias/estado al cargar el componente. | [L19](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:19) |
| `void OnEnable()` | Prepara el componente o suscribe sus eventos al activarlo; ver descripción del sistema en la guía. | [L20](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:20) |
| `public void SetSelected(bool value)` | Guarda selected y reaplica el estilo. | [L21](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:21) |
| `public void Apply()` | Asigna superficie, color, peso del texto e iconos desde el tema. | [L22](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:22) |
| `public void OnPointerDown(PointerEventData e)` | Comprueba interactividad, aplica color presionado y anima escala a 0,97. | [L34](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:34) |
| `public void OnPointerUp(PointerEventData e)` | Restaura escala y estilo. | [L41](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:41) |
| `public void OnPointerExit(PointerEventData e)` | Restaura escala y estilo al salir del botón. | [L42](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:42) |
| `void Animate(float target)` | Reemplaza la corrutina de escala anterior. | [L43](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:43) |
| `IEnumerator ScaleTo(float target)` | Interpola escala en 0,12 s no escalados. | [L44](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:44) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L50](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIButton.cs:50) |

## CenoteUIScreenFade

Archivo: [Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs)

Tipo: componente de ejecución (MonoBehaviour).

| Firma | Función | Código |
|---|---|---|
| `void OnEnable()` | Prepara el componente o suscribe sus eventos al activarlo; ver descripción del sistema en la guía. | [L10](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs:10) |
| `IEnumerator Appear()` | Aumenta CanvasGroup.alpha hasta 1 durante duration. | [L11](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs:11) |
| `void OnDisable()` | Detiene corrutinas, desuscribe eventos o restaura el estado al desactivarlo. | [L12](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUIScreenFade.cs:12) |

## CenoteUITheme

Archivo: [Assets/CenoteVivo/UI/Scripts/CenoteUITheme.cs](/home/coque/Documents/ITD/semestre5/graficos/unity/blockout/Assets/CenoteVivo/UI/Scripts/CenoteUITheme.cs)

Tipo: datos del tema (ScriptableObject).

No declara métodos; almacena la paleta, fuente y sprites. Unity permite crear el asset con `Create > Cenote Vivo > Tema de interfaz`.

