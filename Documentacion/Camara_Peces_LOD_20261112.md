# Cámara, escombros y optimización de peces

Actualización del 12 de noviembre de 2026, posterior a la sustitución del modelo por FBX. La escena es `Assets/Scenes/CenoteVivo_Peces.unity` y se encuentra guardada fuera de Play.

## Encuadre y geometría

La cámara interior está en `(-2.8, -2.2, -11.5)`, mira hacia `(-2, -4.5, 2)` y usa FOV vertical de 72 grados. El plano cercano es 0.08 y el lejano 130. La vista muestra más anchura y deja visible el fondo y el escombro sobre el panel inferior del HUD. Los botones de las tres vistas siguen utilizando la misma cámara.

Los cuatro meshes `EscombrosSector_0` a `EscombrosSector_3` contienen 60 piezas conectadas. Cada pieza se desplazó individualmente mediante rayos contra la roca del FBX. Se ajustó el contacto a una penetración de 0.025 metros para evitar separaciones visibles. La corrección está guardada en las mallas compartidas. Los colliders utilizados para medir el suelo fueron temporales y se retiraron.

El volumen local de peces usa semiejes `(7.5, 3.3, 7.5)` y longitudes aleatorias entre 0.22 y 0.34. Así conserva margen respecto al agua y el fondo. Las poblaciones educativas siguen siendo 56, 28 y 8.

## LOD existentes y culling

Se analizaron y reutilizaron los meshes de `PezCenote.prefab`, procedentes de `Peces.fbx`.

| Nivel | Triángulos | Vértices | Colores de vértice |
|---|---:|---:|---:|
| LOD0 | 214 | 416 | 416 |
| LOD1 | 84 | 204 | 204 |

El segundo nivel conserva colores y reduce la cantidad de triángulos un 60.7 %. El prefab sigue teniendo dos niveles y materiales compartidos. Se habilitó GPU instancing en los cuatro materiales `Pez_Var_*`. La combinación efectiva de llamadas de dibujo depende de la plataforma y del pipeline.

`CardumenCenote.cs` utiliza un `CullingGroup` para la cámara del explorador. Los valores se ajustan en el componente `CardumenCenote`, en `VidaCenote/VolumenPeces`.

- `camaraCulling` referencia la cámara principal.
- `distanciaLOD1`, por defecto 5, fuerza el segundo LOD al superar la primera banda.
- `distanciaCulling`, por defecto 22, fuerza `Renderer.forceRenderingOff` más allá de esa banda.
- El grupo también oculta peces fuera del encuadre de la cámara.
- Los peces visibles del primer nivel se mueven cada fotograma. El segundo nivel actualiza su trayectoria hasta 15 veces por segundo. Los peces fuera del encuadre se actualizan hasta cinco veces por segundo.
- Fuera de la distancia máxima se pausa el movimiento hasta que la cámara vuelve a acercarse.

Las distancias de CullingGroup se miden hasta el borde de una esfera conservadora alrededor del pez. El radio cubre el volumen del LOD para evitar recortar aletas o cola en los bordes de pantalla. Las esferas y los arrays se reutilizan durante la ejecución. Los materiales se asignan mediante `sharedMaterial`.

`PecesVisibles` conserva el significado de población activa del estado ambiental. La propiedad `PecesRenderizados` permite consultar cuántos peces autoriza a dibujar el culling. El grupo se libera al salir del explorador y se reconstruye al volver. El cambio de LOD se aplica únicamente a grupos activos para evitar advertencias al reducir la población.

## Verificación

Se probó en Play el avance del jugador, la vista interior, las dos cámaras exteriores, los tres estados ambientales, mirar fuera del cenote y regresar desde el menú.

- En una muestra de la configuración final, 56 peces estaban visibles, con 2 en la banda de LOD0 y 54 en LOD1.
- En Alejada y Lejana se observaron cero peces autorizados a dibujar y el culling forzado de toda la población activa.
- Dos lecturas de la cámara alejada mantuvieron la misma suma ponderada de posiciones mientras el tiempo y los fotogramas avanzaban, confirmando la pausa del movimiento lejano.
- Al girar la cámara fuera del cenote se observaron 56 peces forzados a ocultarse. Al restaurarla se recuperó la representación del cardumen.
- El estado Contaminado mostró 8 peces y el regreso al menú y al explorador restauró el funcionamiento del grupo.
- Se invocó el método de movimiento 1.000 veces mediante un delegado, después de calentarlo. `GC.GetAllocatedBytesForCurrentThread` midió 0 bytes gestionados en ese bloque. Esta medida cubre el método de movimiento, no el resto del fotograma.
- La consola final indicó cero errores y cero advertencias. La compilación terminó correctamente.

Las primeras pruebas detectaron una advertencia al forzar LOD de peces desactivados. Se corrigió el control de actividad y se repitió la secuencia con la consola limpia. La versión entregada incluye esa corrección.

Las pruebas fueron en el Editor. Queda pendiente medir FPS, tiempo de GPU, memoria y temperatura en los teléfonos Android de gama baja concretos.

## Archivos y evidencia

Los cambios funcionales están en `CardumenCenote.cs`, la escena principal, los cuatro materiales `Pez_Var_*` y las cuatro mallas `EscombrosSector_*`. El prefab y los dos meshes de peces se reutilizan.

El respaldo previo, las capturas y los resultados están fuera del proyecto en `/home/coque/Documents/Codex/2026-10-22/new-chat/outputs/Cenote_Camara_LOD_20261112`. Incluyen `Configuracion_final.json`, `Apoyo_escombros.txt`, `Culling_Final.ndjson`, `Culling_Play.ndjson`, `Asignaciones_Update.txt`, `Final_normal.png` y `Final_escombros.png`.

Las capturas temporales y la configuración temporal de ejecución en segundo plano se retiraron del proyecto. Los cambios siguen sin commit sobre el worktree existente de `main`.

Referencia de la API utilizada, [CullingGroup de Unity 6000.6](https://docs.unity.com/en-us/engine/6000.6/manual/cameras/occlusion-culling/culling-group-api/api).
