# DOCUMENTACIÓN TÉCNICA DEL PROYECTO DE VIDEOJUEGO

<div align="center">

## **MISIFÚ AL RESCATE**
### *Videojuego de Acción y Plataformas 2D para PC (Windows)*

---

| Campo | Detalle |
| :--- | :--- |
| **Asignatura** | Desarrollo de Software |
| **Alumno** | Jorge Alexander Robles Ramírez |
| **Grupo** | IDGS 103 |
| **Cuatrimestre** | Sep - Dic. 2026 |
| **Periodo de Evaluación** | Segundo |
| **Fecha de Entrega** | 30-11-26 |
| **Motor de Desarrollo** | Unity `6000.3.29f1` (C# / URP 2D) |
| **Versión del Producto** | 1.0 Final (`MisifuAlRescate.exe`) |

</div>

---

## Tabla de Contenido

1. [Planificación (25%)](#1-planificación-25)
   - [1.1 Alcance y Justificación](#11-alcance-y-justificación)
   - [1.2 Objetivos](#12-objetivos)
   - [1.3 Backlog y Roles a Desempeñar](#13-backlog-y-roles-a-desempeñar)
   - [1.4 Cronograma](#14-cronograma)
   - [1.5 Ficha Técnica](#15-ficha-técnica)
2. [Desarrollo - IC/EC (20%)](#2-desarrollo---icec-20)
   - [2.1 Control de Versiones y Arquitectura](#21-control-de-versiones-y-arquitectura)
   - [2.2 Avances Documentados por Sprint / Iteraciones](#22-avances-documentados-por-sprint--iteraciones)
   - [2.3 Versión Jugable](#23-versión-jugable)
3. [Testing (20%)](#3-testing-20)
   - [3.1 Diseño de Casos de Prueba](#31-diseño-de-casos-de-prueba)
   - [3.2 Evidencias de Ejecución](#32-evidencias-de-ejecución)
   - [3.3 Correcciones Derivadas del Testing](#33-correcciones-derivadas-del-testing)
4. [Entrega / Release (20%)](#4-entrega--release-20)
   - [4.1 Descripción Modular y Mapas de Navegación](#41-descripción-modular-y-mapas-de-navegación)
   - [4.2 Instalador / Ejecutable](#42-instalador--ejecutable)
   - [4.3 Evidencia de Funcionalidad (Capturas + Video Demostrativo)](#43-evidencia-de-funcionalidad-capturas--video-demostrativo)
5. [Feedback Cliente (15%)](#5-feedback-cliente-15)
   - [5.1 Registro de Observaciones del Cliente (Maestro Tovar)](#51-registro-de-observaciones-del-cliente-maestro-tovar)
   - [5.2 Correcciones y Revalidación](#52-correcciones-y-revalidación)
   - [5.3 Vo.Bo. Final](#53-vobo-final)

---

# 1. PLANIFICACIÓN (25%)

## 1.1 Alcance y Justificación

### Justificación del Videojuego
**Misifú al rescate** nace como un proyecto integral de ingeniería de software aplicada al desarrollo de videojuegos 2D en **Unity (`6000.3.29f1`)**, combinando el dinamismo plataformero estilo *Rayman*, la narrativa ilustrada por viñetas estilo *Cuphead* y una ambientación con identidad local inspirada en colonias reales de Tepic (**La Cantera**, **2 de Agosto** y **Tierra y Libertad**).

Desde el punto de vista académico y técnico, el proyecto demuestra el dominio de la **Programación Orientada a Objetos (POO)** en C#, el diseño de arquitecturas desacopladas basadas en eventos (`Action`), máquinas de estados de animación (`AnimatorController`), inteligencia artificial 2D con sensores físicos (`Physics2D.Raycast`), integración multiplataforma de entrada (Teclado/Ratón, **Xbox One / 360** y **PlayStation 5 DualSense**), persistencia local (`PlayerPrefs`) y automatización de pipelines de assets y compilación (`UnityEditor`).

### Alcance Funcional
Todas las funcionalidades implementadas y verificadas en el código fuente (`Assets/_Project/Scripts/`) comprenden:

1. **Sistema de Movimiento 2D Fluido (`PlayerMisifu.cs`):**
   - Aceleración y desaceleración diferenciada en suelo y aire, impulso de cambio de dirección (`turnBoost`), *coyote time* (`0.12s`), *jump buffer* (`0.12s`), salto de altura variable, **doble salto 360°** en el aire y flotación breve en el ápice del salto.
2. **Sistema de Combate Cuerpo a Cuerpo y a Distancia (`MeleeWeapon.cs`, `RangedWeapon.cs`, `Projectile.cs`):**
   - **Combo de 3 golpes diferenciados** con el sable láser verde: *Golpe 1 (Tajo Lateral)* → *Golpe 2 (Corte de Abajo ascendente)* → *Golpe 3 (Remate Final explosivo)* con ventana de encadenamiento (`0.85s`), *hit-stop*, desvío de piedras enemigas y recarga de munición de la Ray Gun por impacto.
   - **Ataque Fuerte / Pesado** con telegrafía, mayor daño (`3 HP`), mayor alcance y *camera shake*.
   - **Ray Gun (desbloqueada en Capítulo 2 y disponible en Capítulo 3):** disparo de anillos de energía verde con capacidad máxima de 12 cargas, recargable al combatir cuerpo a cuerpo.
3. **Habilidades Defensivas y de Movilidad (`DashAbility.cs`, `TroncoDecoy.cs`, `PlayerMisifu.cs`):**
   - **Dash de Sustitución (`3.5 u`):** avance rápido con invulnerabilidad temporal que deja un tronco señuelo (`PFB_TroncoDash`) en el punto de partida.
   - **Escudo Defensivo con 3 fases visuales animadas:** bloquea hasta **2 ataques consecutivos** (*Escudo Azul Activo* → *1er Golpe / Escudo Rojo Crítico* → *2do Golpe / Fractura y Quiebre* con cooldown de guardia rota).
4. **Inteligencia Artificial y Catálogo de Enemigos (`EnemyBase.cs` y subclases):**
   - **IA base con sensores de entorno:** material físico sin fricción (`PHM_EnemyNoStick`), detección de bordes, detección de paredes, caída segura al perseguir al jugador (`HasSafeDropAhead`) y corrección anti-flotación en `FixedUpdate`.
   - **Gatos ATR (`AtreCatEnemy.cs`):** enemigos ágiles cuerpo a cuerpo (1 HP) presentes en los 3 capítulos.
   - **Cholos Lanzapiedras (`CholoStoneEnemy.cs`):** enemigos a distancia (2 HP) en Capítulos 2 y 3 con cálculo balístico parabólico hacia la posición de Misifú y retroceso seguro ante bordes.
   - **Perros con Manoplas / Pitbulls (`ManoplaDogEnemy.cs`):** enemigos pesados de alto daño (8 HP, 2 corazones de daño) en Capítulo 3.
   - **Jefe Final — Gato Tuerca (`GatoTuercaBoss.cs`):** 32 HP, barra de vida dedicada en HUD, Fase 2 bajo el 50% de vida y 3 patrones de ataque (*Embiste con Sable Rojo*, *Salto con Onda Expansiva* y *Ráfaga de Sables Rojos Giratorios*).
5. **Estructura de 3 Capítulos, Progresión y Coleccionables (`SceneBuilderEditor.cs`, `Collectible.cs`, `BusStopGoal.cs`, `MovingPlatform2D.cs`, `StreetLight2D.cs`, `AmbientWeatherParticles.cs`):**
   - **Capítulo 1 — La Cantera (`SCN_01_LaCantera`, 220 u):** obra en construcción al atardecer, plataformas flotantes, plataforma móvil, polvo/viento dorado, 3 Checkpoints de Whiskas y Parada del Camión.
   - **Capítulo 2 — 2 de Agosto (`SCN_02_2DeAgosto`, 260 u):** barrio urbano, pickup de Ray Gun, 4 plataformas móviles (horizontales, verticales y diagonales), polvo/brisa urbana, 3 Checkpoints y Parada del Camión.
   - **Capítulo 3 — Tierra y Libertad (`SCN_03_TierraYLibertad`, 310 u):** escenario nocturno con faros 2D (`StreetLight2D`), partículas nocturnas, 4 Checkpoints (incluyendo checkpoint pre-jefe) y arena del Jefe Final Gato Tuerca.
   - **Sistema de Vida y Checkpoints:** 3 corazones iniciales con tope estricto de 4 corazones (`PFB_CorazonExtra`), animación completa de muerte con pausa de `1.6s`, pantalla *"¡Misifú ha caído!"* con botón **"Último Punto de Control"** y reaparición en estado base `Idle`.
   - **Sistema de 3 Estrellas Estratégicas por Nivel (`PFB_Estrella`):** 3 estrellas doradas por capítulo (9 en total), contador en HUD en vivo, pantalla de resultados al completar nivel y guardado persistente en `PlayerPrefs` reflejado en el Selector de Capítulos.
6. **Narrativa Cinematográfica, Tutorial, Menús y Audio (`CutsceneCupheadUI.cs`, `TutorialOverlayUI.cs`, `MainMenuUI.cs`, `PauseMenuUI.cs`, `HUDController.cs`, `GamepadMenuNavigator.cs`, `AudioManager.cs`):**
   - **15 viñetas ilustradas a pantalla completa** con debounce anti-doble salto (`0.25s`), opción Saltar, ocultamiento automático del HUD y música activa: Escenas 1–6 (Intro Nivel 1), Escenas 7–8 (Intro Nivel 2), Escena 9 (Intro Nivel 3), Escenas 10–11 (Pre-Jefe Gato Tuerca) y Escenas 12–15 (*"Continuará..."* tras vencer al Jefe).
   - **Tutorial interactivo paso a paso** en Nivel 1 (6 pasos en orden para mando Xbox + teclado) y guía de Ray Gun en Nivel 2.
   - **Menú Principal** con portada personalizada, logo transparente, 3 botones metálicos, Selector de Capítulos con estrellas guardadas y navegación completa con mando (Cruz/D-Pad + Joystick + A/B).
   - **Menú de Pausa** con Mapa en vivo del avance del nivel y diagrama visual de controles estilo *Cuphead*.

### Alcance No Funcional
- **Plataforma objetivo:** PC Windows 64 bits (`StandaloneWindows64`).
- **Rendimiento:** Ejecución fluida a 60 FPS en hardware de gama media/baja; física 2D interpolada (`RigidbodyInterpolation2D.Interpolate`), detección continua (`Continuous`) en jugador y proyectiles, y sistemas de partículas ambientales ligeros anclados a la cámara.
- **Resolución y escalado:** Resolución base `1920x1080` en modo `FullScreenWindow` (ventana redimensionable), con `CanvasScaler` (`ScaleWithScreenSize`, referencia `1280x720`) y `AspectRatioFitter` adaptable (`EnvelopeParent` para 16:9 y `FitInParent` para viñetas ultrawide).
- **Usabilidad y accesibilidad:** Soporte nativo simultáneo para Teclado/Ratón, **Xbox One / 360** (incluyendo ejes de Cruz/D-Pad `Axis 6/7` y gatillos `Axis 3`) y **PlayStation 5 DualSense**, tanto en gameplay como en todos los menús.
- **Mantenibilidad:** Separación estricta en 7 namespaces (`Core`, `Player`, `Enemies`, `Combat`, `Environment`, `UI`, `Tools`), nomenclatura estandarizada de assets (`SCN_`, `PFB_`, `SPR_`, `TIL_`, `ANM_`, `ANC_`, `UI_`) y reconstrucción reproducible mediante scripts de Editor.

### Restricciones y Supuestos
- **Restricciones:**
  - Desarrollo individual dentro del periodo del segundo parcial (fecha límite `30-11-26`).
  - Destino exclusivo a escritorio Windows x64 (sin despliegue móvil ni multijugador en red).
  - Uso de audio procedural de respaldo en `AudioManager.cs` / `ProceduralAssetBuilder.cs` cuando no se asignan archivos `.wav`/`.mp3` externos.
- **Supuestos:**
  - El equipo donde se ejecute la versión final cuenta con Windows 10/11 (64 bits) y soporte DirectX 11/12.
  - Para uso con control, el mando Xbox One / 360 o DualSense está conectado por USB o Bluetooth antes o durante la ejecución.

### MVP (Producto Mínimo Viable)
El MVP del proyecto quedó definido y superado por la versión final entregada, comprendiendo:
1. Menú Principal funcional con inicio de partida, selector de 3 capítulos y salida.
2. Personaje jugable (Misifú) con movimiento, salto/doble salto, combo x3, ataque fuerte, dash, escudo y Ray Gun con sprites transparentes animados.
3. Tres niveles completos y jugables (`La Cantera`, `2 de Agosto`, `Tierra y Libertad`) con enemigos diferenciados, jefe final, checkpoints, 3 estrellas por nivel y condiciones de victoria/derrota.
4. Ejecutable independiente compilado para Windows (`MisifuAlRescate.exe`).

### Criterios de Aceptación
- **CA-01:** El juego compila con **0 errores** en Unity `6000.3.29f1` y genera un ejecutable funcional `MisifuAlRescate.exe`.
- **CA-02:** El jugador puede navegar todos los menús y jugar de principio a fin usando únicamente control de Xbox One (Cruz o Joystick) o Teclado/Ratón.
- **CA-03:** Cada nivel inicia con su secuencia narrativa a pantalla completa sin mostrar HUD ni disparar acciones fantasma al cerrarla.
- **CA-04:** Todos los enemigos respetan bordes y paredes sin quedarse flotando ni atascados.
- **CA-05:** El sistema de 3 estrellas por nivel guarda el mejor récord en `PlayerPrefs` y lo refleja en el Selector de Capítulos.
- **CA-06:** Al morir Misifú se reproduce completa su animación de muerte antes de mostrar la pantalla *"Último Punto de Control"*, y al revivir reaparece en estado `Idle`.

---

## 1.2 Objetivos

### Objetivo General
Diseñar, desarrollar, probar y entregar un videojuego 2D de acción y plataformas en Unity (`6000.3.29f1`) con arquitectura modular orientada a objetos en C#, narrativa visual estilo *Cuphead*, tres capítulos completos con jefe final y soporte integral para mandos y teclado, listo para su ejecución independiente en PC Windows.

### Objetivos Específicos
1. Implementar un controlador de personaje 2D responsivo (`PlayerMisifu`, `MeleeWeapon`, `RangedWeapon`, `DashAbility`) con animaciones de sprites reales calibrados (`ANC_Misifu.controller`).
2. Desarrollar una jerarquía de enemigos POO (`EnemyBase` → `AtreCatEnemy`, `CholoStoneEnemy`, `ManoplaDogEnemy`, `GatoTuercaBoss`) con IA consciente de bordes, paredes y caídas seguras.
3. Construir 3 niveles temáticos completos (`SCN_01_LaCantera`, `SCN_02_2DeAgosto`, `SCN_03_TierraYLibertad`) con pisos sólidos, cielos extendidos, plataformas móviles, iluminación 2D, partículas ambientales, checkpoints y 3 estrellas recolectables por nivel.
4. Integrar una experiencia de usuario completa: 15 viñetas cinematográficas a pantalla completa, tutorial interactivo de controles Xbox, menú principal con logo y botones metálicos, pausa con mapa/controles y persistencia de progreso.
5. Validar el sistema mediante casos de prueba documentados, corregir los defectos detectados y compilar el ejecutable final de Windows (`MisifuAlRescate_Final`).

---

## 1.3 Backlog y Roles a Desempeñar

### Roles Técnicos Desempeñados
Al tratarse de un proyecto desarrollado de forma individual por **Jorge Alexander Robles Ramírez**, el alumno asumió de manera rotativa los siguientes roles técnicos de la industria de videojuegos:

| Rol | Responsabilidades Desempeñadas en el Proyecto |
| :--- | :--- |
| **Game Designer** | Definición de la narrativa de 3 capítulos en Tepic, balance de vida (tope de 4 corazones, daño por enemigo), curva de dificultad, mecánicas de combate (combo x3, Ray Gun recargable con sable, escudo de 2 golpes) y ubicación estratégica de las 3 estrellas por nivel. |
| **Arquitecto / Programador Gameplay (C#)** | Implementación de los 38 scripts en C# bajo arquitectura POO y eventos (`GameManager`, `LevelManager`, `PlayerMisifu`, `EnemyBase`, armas, proyectiles, entrada unificada `MisifuInput`). |
| **Programador de UI / UX** | Construcción del Menú Principal, Selector de Capítulos con estrellas guardadas, HUD en vivo, Menú de Pausa con Mapa y diagrama de control, Tutorial interactivo, Cinemáticas a pantalla completa y `GamepadMenuNavigator`. |
| **Level Designer & Technical Artist** | Ensamblaje de las 4 escenas (`SCN_00` a `SCN_03`), integración de fondos CraftPix, cielos extendidos sin costuras, subsuelos sólidos, recorte y calibración de PPU de sprites transparentes de todos los personajes, y partículas ambientales (`AmbientWeatherParticles`). |
| **QA Tester & Release Manager** | Ejecución de pruebas funcionales de físicas, IA en bordes, animaciones de muerte/resurrección, compatibilidad con mando Xbox One, control de versiones en Git (41 commits) y compilación del build final Windows x64. |

### Historias de Usuario / Requerimientos Funcionales (Sincronizadas con ClickUp)

| ID | Historia de Usuario | Módulo / Scripts Asociados | Fechas (ClickUp) | Estado |
| :--- | :--- | :--- | :---: | :---: |
| **HU-01** | **Como** jugador, **quiero** navegar el Menú Principal, Selector de Niveles y Pausa con mi control de Xbox (Cruz o Joystick) o teclado, **para** poder iniciar y controlar el juego sin depender del ratón. | `MainMenuUI.cs`, `PauseMenuUI.cs`, `GamepadMenuNavigator.cs`, `MisifuInput.cs` | 17-11-26 – 28-11-26 | Completada |
| **HU-02** | **Como** jugador, **quiero** ver una cinemática ilustrada a pantalla completa al iniciar cada capítulo, antes del jefe y al vencerlo, avanzando página por página con música de fondo, **para** sumergirme en la historia de Misifú. | `CutsceneCupheadUI.cs`, `LevelManager.cs`, `AudioManager.cs` | 27-11-26 – 28-11-26 | Completada |
| **HU-03** | **Como** jugador nuevo, **quiero** una guía interactiva paso a paso de controles en el Nivel 1 (y de la Ray Gun en el Nivel 2) orientada a mando Xbox, **para** aprender todas las mecánicas de forma natural. | `TutorialOverlayUI.cs`, `MisifuInput.cs` | 28-11-26 – 28-11-26 | Completada |
| **HU-04** | **Como** jugador, **quiero** controlar a Misifú con movimiento fluido, salto variable, doble salto 360°, combo de 3 golpes en distintas direcciones, ataque fuerte, dash con tronco y escudo de 2 golpes, **para** disfrutar un combate ágil y preciso. | `PlayerMisifu.cs`, `MeleeWeapon.cs`, `DashAbility.cs`, `TroncoDecoy.cs`, `ANC_Misifu.controller` | 20-11-26 – 25-11-26 | Completada |
| **HU-05** | **Como** jugador, **quiero** recoger la Ray Gun en el Nivel 2, disparar anillos de energía y recargar su munición golpeando con el sable, **para** alternar entre combate cuerpo a cuerpo y a distancia. | `RangedWeapon.cs`, `Projectile.cs`, `Collectible.cs`, `GameManager.cs` | 22-11-26 – 23-11-26 | Completada |
| **HU-06** | **Como** jugador, **quiero** enfrentar enemigos variados (Gatos ATR, Cholos lanzapiedras, Perros con manoplas y el Jefe Gato Tuerca) que respeten bordes y paredes sin flotar ni atascarse, **para** tener combates justos y pulidos. | `EnemyBase.cs`, `AtreCatEnemy.cs`, `CholoStoneEnemy.cs`, `ManoplaDogEnemy.cs`, `GatoTuercaBoss.cs` | 25-11-26 – 26-11-26 | Completada |
| **HU-07** | **Como** jugador, **quiero** activar checkpoints de Whiskas, ver completa la animación de muerte al perder todos mis corazones y revivir en el último punto de control en estado normal, **para** no perder todo mi avance del nivel. | `GameManager.cs`, `LevelManager.cs`, `PlayerMisifu.cs`, `HUDController.cs` | 23-11-26 – 29-11-26 | Completada |
| **HU-08** | **Como** jugador, **quiero** recolectar 3 estrellas estratégicas por nivel, ver cuántas obtuve al terminar cada capítulo y conservar mi récord guardado en el selector de niveles, **para** tener un objetivo de rejugabilidad. | `Collectible.cs`, `GameManager.cs`, `HUDController.cs`, `MainMenuUI.cs`, `BusStopGoal.cs` | 27-11-26 – 27-11-26 | Completada |
| **HU-09** | **Como** jugador, **quiero** recorrer niveles con pisos sólidos hasta abajo, cielos completos sin franjas grises y partículas de polvo y viento acordes a cada escenario, **para** percibir un acabado visual de calidad. | `SceneBuilderEditor.cs`, `AmbientWeatherParticles.cs`, `StreetLight2D.cs` | 25-11-26 – 28-11-26 | Completada |

### Backlog Detallado por Sprint en ClickUp (17 Nov – 30 Nov 2026)

El backlog completo se encuentra registrado y gestionado directamente en **ClickUp** dentro de la carpeta **`Misifú al Rescate (IDGS 103)`** (con **29 ítems totales**: 9 Historias de Usuario + 20 tareas técnicas distribuidas en 5 sprints del **17 al 30 de noviembre de 2026**):

| Sprint | ID Tarea | Tarea / Entregable | Inicio | Fin | Prioridad | Estado |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **Sprint 0: Planificación** | `T-01` | Definición de GDD, alcance, reglas de negocio y roles | 17-11-26 | 18-11-26 | Alta | Completado |
| **Sprint 0: Planificación** | `T-02` | Configuración de Unity `6000.3.29f1`, URP 2D, paquetes y repo Git | 18-11-26 | 19-11-26 | Alta | Completado |
| **Sprint 0: Planificación** | `T-03` | Arquitectura base POO (`GameManager`, `LevelManager`, `AudioManager`) | 19-11-26 | 19-11-26 | Alta | Completado |
| **Sprint 1: Core Gameplay** | `T-04` | Controlador de Misifú (`PlayerMisifu.cs`): movimiento, coyote time y doble salto | 20-11-26 | 21-11-26 | Alta | Completado |
| **Sprint 1: Core Gameplay** | `T-05` | Sistema de combate cuerpo a cuerpo (`MeleeWeapon.cs`): combo x3 y ataque fuerte | 21-11-26 | 22-11-26 | Alta | Completado |
| **Sprint 1: Core Gameplay** | `T-06` | Habilidades: Dash con tronco señuelo (`DashAbility.cs`) y Escudo x2 | 22-11-26 | 22-11-26 | Alta | Completado |
| **Sprint 1: Core Gameplay** | `T-07` | Arma a distancia Ray Gun (`RangedWeapon.cs`, `Projectile.cs`) y recarga melee | 22-11-26 | 23-11-26 | Media | Completado |
| **Sprint 1: Core Gameplay** | `T-08` | Diseño de los 3 mapas ampliados (`La Cantera`, `2 de Agosto`, `Tierra y Libertad`) | 23-11-26 | 23-11-26 | Alta | Completado |
| **Sprint 2: Arte, Enemigos e IA** | `T-09` | Recorte, PPU calibrado y `ANC_Misifu.controller` (Idle, Run, Jump, Combo, Escudo, Muerte) | 24-11-26 | 25-11-26 | Alta | Completado |
| **Sprint 2: Arte, Enemigos e IA** | `T-10` | Integración de fondos CraftPix, pisos sólidos con subsuelo y cielos extendidos | 25-11-26 | 25-11-26 | Alta | Completado |
| **Sprint 2: Arte, Enemigos e IA** | `T-11` | Enemigos con sprites reales: Gato ATR, Cholo lanzapiedras y Perro con Manoplas | 25-11-26 | 26-11-26 | Alta | Completado |
| **Sprint 2: Arte, Enemigos e IA** | `T-12` | Jefe Final Gato Tuerca (2 fases, 3 patrones) e IA anti-flotación en bordes | 26-11-26 | 26-11-26 | Alta | Completado |
| **Sprint 3: Narrativa y UI Final** | `T-13` | Sistema de 3 estrellas estratégicas por nivel con guardado persistente (`PlayerPrefs`) | 27-11-26 | 27-11-26 | Alta | Completado |
| **Sprint 3: Narrativa y UI Final** | `T-14` | Cinemáticas pantalla completa estilo Cuphead (15 viñetas: Cap 1, Cap 2, Cap 3 y Final) | 27-11-26 | 28-11-26 | Alta | Completado |
| **Sprint 3: Narrativa y UI Final** | `T-15` | Menú Principal (portada, logo sin fondo, botones metálicos) y Pausa con Mapa/Controles | 27-11-26 | 28-11-26 | Alta | Completado |
| **Sprint 3: Narrativa y UI Final** | `T-16` | Soporte total mando Xbox One/PS5 (Cruz D-Pad, `GamepadMenuNavigator`) y Tutorial Xbox | 28-11-26 | 28-11-26 | Alta | Completado |
| **Sprint 3: Narrativa y UI Final** | `T-17` | Partículas ambientales de polvo y viento (`AmbientWeatherParticles.cs`) en los 3 niveles | 28-11-26 | 28-11-26 | Media | Completado |
| **Sprint 4: Testing y Release** | `T-18` | Ejecución de 8 casos de prueba (`CP-01` a `CP-08`) y corrección de bugs críticos | 29-11-26 | 29-11-26 | Alta | Completado |
| **Sprint 4: Testing y Release** | `T-19` | Compilación final Windows x64 (`MisifuAlRescate_Final\MisifuAlRescate.exe`) con ícono | 29-11-26 | 29-11-26 | Alta | Completado |
| **Sprint 4: Testing y Release** | `T-20` | Documentación técnica final, evidencia de funcionalidad y revisión con Maestro Tovar | 29-11-26 | 30-11-26 | Alta | En cierre |

### Enlaces Directos al Backlog en ClickUp (Carpeta `Misifú al Rescate (IDGS 103)`)
- **Product Backlog — Historias de Usuario (`HU-01` a `HU-09`):** https://app.clickup.com/1800270000001312/v/l/li/1800270000010497
- **Sprint 0 — Planificación (17–19 Nov):** https://app.clickup.com/1800270000001312/v/l/li/1800270000010483
- **Sprint 1 — Core Gameplay y Niveles (20–23 Nov):** https://app.clickup.com/1800270000001312/v/l/li/1800270000010484
- **Sprint 2 — Arte 2D, Sprites e IA (24–26 Nov):** https://app.clickup.com/1800270000001312/v/l/li/1800270000010485
- **Sprint 3 — Narrativa, Estrellas, Mando y UI (27–28 Nov):** https://app.clickup.com/1800270000001312/v/l/li/1800270000010486
- **Sprint 4 — Testing, Build Final y Entrega (29–30 Nov):** https://app.clickup.com/1800270000001312/v/l/li/1800270000010487

### Evidencia del Backlog y Progreso por Sprint en ClickUp

![Vista General de Sprints en ClickUp](Docs_Evidencias/01_ClickUp_Overview_Sprints.jpg)
*Figura 1. Panorámica de la carpeta `Misifú al Rescate (IDGS 103)` en ClickUp mostrando el progreso de Sprint 0 (`3/3`), Sprint 1 (`5/5`), Sprint 2 (`4/4`), Sprint 3 (`5/5`) y Sprint 4 (`2/3`).*

![Diagrama de Gantt del Proyecto en ClickUp](Docs_Evidencias/02_ClickUp_Gantt_Cronograma.png)
*Figura 2. Diagrama de Gantt en ClickUp evidenciando la distribución secuencial del 17 al 30 de noviembre de 2026 (Product Backlog y Sprints 0 a 4).*

---

## 1.4 Cronograma

Distribución de fases y sprints del Segundo Periodo de Evaluación (del **17 de noviembre al 30 de noviembre de 2026**, cubriendo 2 semanas completas de desarrollo incremental):

| Fase / Sprint | Periodo | Duración | Entregables Principales | Estado |
| :--- | :---: | :---: | :--- | :---: |
| **Sprint 0: Planificación y Arquitectura Base** | 17 Nov – 19 Nov 2026 | 3 días | Definición de GDD, alcance y roles; configuración de Unity `6000.3.29f1` (URP 2D, uGUI, 2D Sprite); repositorio Git y núcleo POO (`GameManager`, `LevelManager`, `AudioManager`). | Completado |
| **Sprint 1: Core Gameplay y Niveles Ampliados** | 20 Nov – 23 Nov 2026 | 4 días | Movimiento Rayman, doble salto 360°, combo x3, ataque fuerte, Ray Gun, dash con tronco (`3.5 u`), bloqueo x2, construcción de los 3 mapas (`220u`, `260u`, `310u`), Parada del Camión, plataformas móviles y checkpoints. | Completado |
| **Sprint 2: Arte 2D, Sprites Reales e IA** | 24 Nov – 26 Nov 2026 | 3 días | Integración de sprites transparentes con PPU calibrado para Misifú (escudo azul/rojo/quiebre y combo de 3 golpes distintos), Gato ATR, Cholo, Pitbull y Jefe Gato Tuerca; fondos CraftPix, pisos sólidos, cielos extendidos e IA anti-flotación en bordes. | Completado |
| **Sprint 3: Narrativa, Estrellas, Mando Xbox y UI** | 27 Nov – 28 Nov 2026 | 2 días | Sistema de 3 estrellas estratégicas con persistencia, 15 viñetas cinematográficas a pantalla completa con música, portada/logo/botones metálicos, navegación de menús con mando + Cruz (D-Pad), tutorial interactivo y partículas de polvo/viento. | Completado |
| **Sprint 4: Testing, Build Final y Entrega** | 29 Nov – 30 Nov 2026 | 2 días | Pruebas funcionales (`CP-01` a `CP-08`), corrección de animación de muerte e ícono `.exe`, compilación de `Builds/MisifuAlRescate_Final/MisifuAlRescate.exe`, documentación final y Vo.Bo. del Maestro Tovar. | En cierre |

---

## 1.5 Ficha Técnica

| Atributo | Especificación Real del Proyecto |
| :--- | :--- |
| **Título del Videojuego** | Misifú al rescate (`Misifu al Rescate`) |
| **Género** | Acción / Plataformas 2D (*Side-Scroller*) |
| **Motor de Videojuegos** | Unity `6000.3.29f1` (`96d2fe17529c`) |
| **Pipeline Gráfico y Paquetes** | Universal Render Pipeline (`com.unity.render-pipelines.universal@17.3.0`), `com.unity.ugui@2.0.0`, `com.unity.2d.sprite@1.0.0` |
| **Lenguaje de Programación** | C# (.NET / Unity Scripting API) — 38 scripts |
| **Plataforma Objetivo** | PC — Windows 64 bits (`StandaloneWindows64`) |
| **Resolución Base / Aspecto** | `1920 × 1080` (`FullScreenWindow`, redimensionable, 16:9 adaptable con UI escalable desde `1280 × 720`) |
| **Controles Soportados** | **Mando Xbox One / 360** (Stick Izq. / Cruz D-Pad, `A` Saltar, `X` Combo x3, `Y` Fuerte, `B` Dash, `LB/LT` Escudo, `RB/RT` Ray Gun, `Start` Pausa), **PlayStation 5 DualSense** y **Teclado + Ratón** (`A/D`, `Espacio`, `C`, `V`, `N`, `M`, `B`, `Esc`) |
| **Persistencia de Datos** | Local mediante `UnityEngine.PlayerPrefs` (mejor récord de estrellas por capítulo: `Misifu_BestStars_Cap1..3`) |
| **Control de Versiones** | Git / GitHub — Repositorio en https://github.com/axr22/MisifuAlRescate (rama `misifu-al-rescate`, 45+ commits registrados) |
| **Tamaño del Ejecutable Final** | `167.97 MB` (`Builds/MisifuAlRescate_Final/MisifuAlRescate.exe` + dependencias) |

---

# 2. DESARROLLO - IC/EC (20%)

## 2.1 Control de Versiones y Arquitectura

### Estructura de Carpetas del Proyecto (`Assets/_Project/`)
El proyecto sigue una arquitectura modular limpia con prefijos estandarizados para todos los recursos:

```text
D:\Unity\MisifuAlRescate\
├── Assets\_Project\
│   ├── Animations\
│   │   ├── Cutscenes\          # ANM_CupheadPanel_Bounce, ANM_CupheadPanel_Shake
│   │   ├── Enemies\            # 15 clips .anim (Cholo, GatoATR, PerroManopla, GatoTuerca)
│   │   └── Player\             # ANC_Misifu.controller + 18 clips .anim (Idle, Run, Jump, DoubleJump, Combo1..3, Heavy, Dash, Shoot, ShieldBlue/Hit1/RedHold/Break, Hurt, Death)
│   ├── Art\
│   │   ├── Cutscenes\          # 15 viñetas SPR_IntroCap1_01..06, Cap2_01..02, Cap3_01, BossCap3_01..02, VictoryCap3_01..04
│   │   ├── Sprites\            # Sprites transparentes calibrados (Player, Enemies, Environments, Props)
│   │   ├── Tilesets\           # TIL_LaCantera_Obra, TIL_2DeAgosto_Calle, TIL_TierraYLibertad_Noche
│   │   └── UI\                 # UI_Bg_MenuPrincipal, UI_Logo_MisifuAlRescate, UI_AppIcon_Misifu, UI_Btn_Iniciar/Niveles/Salir
│   ├── Prefabs\                # 16 prefabs organizados en Collectibles, Enemies, Environment y Player
│   ├── Scenes\                 # SCN_00_MainMenu, SCN_01_LaCantera, SCN_02_2DeAgosto, SCN_03_TierraYLibertad
│   └── Scripts\
│       ├── Combat\             # DamageDealer, Projectile
│       ├── Core\               # AudioManager, GameManager, LevelManager, UnityCompat
│       ├── Enemies\            # EnemyBase, AtreCatEnemy, CholoStoneEnemy, ManoplaDogEnemy, GatoTuercaBoss
│       ├── Environment\        # AmbientWeatherParticles, BusStopGoal, Collectible, LevelPortal, MovingPlatform2D, StreetLight2D
│       ├── Player\             # PlayerMisifu, MisifuInput, MeleeWeapon, RangedWeapon, DashAbility, TroncoDecoy
│       ├── Tools\              # SceneBuilderEditor, ProjectSetupEditor, 5 *SpriteSetupEditor, ProceduralAssetBuilder, RuntimeVfxFactory
│       └── UI\                 # MainMenuUI, HUDController, PauseMenuUI, CutsceneCupheadUI, GamepadMenuNavigator, TutorialOverlayUI
├── Builds\
│   ├── MisifuAlRescate_v1\     # Primera compilación de pruebas Windows x64
│   └── MisifuAlRescate_Final\  # Compilación final Windows x64 (MisifuAlRescate.exe)
├── Packages\manifest.json
└── ProjectSettings\
```

![Estructura de Carpetas del Proyecto en Unity](Docs_Evidencias/15_Unity_Estructura_Carpetas.png)
*Figura 2b. Estructura real de carpetas del proyecto en el panel Project de Unity (`Assets/_Project/` organizado en `Animations`, `Art`, `Audio`, `Prefabs`, `Scenes` y `Scripts`, junto a `Packages`).*

### Flujo de Trabajo y Evidencia de Commits en Git
Se trabajó en un repositorio Git independiente sobre la rama **`misifu-al-rescate`**, acumulando **41 commits incrementales** con mensajes descriptivos por funcionalidad y corrección. A continuación se muestra un extracto representativo del historial real (`git log`):

| Hash | Fecha | Descripción del Commit |
| :--- | :---: | :--- |
| `089b077` | 2026-11-25 | Bloqueo (`M`, máx. 2 seguidos), Dash largo y Checkpoint Whiskas+agua en cada nivel |
| `1b7bf8d` | 2026-11-26 | Integrar sprites reales de Misifú (auto-slice Bottom-Center, clips 12 FPS y `ANC_Misifu.controller`) |
| `35121cf` | 2026-11-26 | Rediseño de los 3 niveles al doble de tamaño, Parada del Camión, plataformas móviles y *camera shake* |
| `46ede0b` | 2026-11-26 | Integrar fondos de ciudad y tiles de piso CraftPix en los 3 niveles y Menú Principal |
| `8ecdd6f` | 2026-11-26 | Integrar 13 sprites transparentes del Gato ATR con PPU calibrado en los 3 niveles |
| `cb6dd7a` | 2026-11-26 | Integrar 13 sprites transparentes del Pitbull con guantes de boxeo en Nivel 3 |
| `a470dfe` | 2026-11-26 | Integrar 20 sprites transparentes del Jefe Final Gato Tuerca (Walk, Slash, Throw, Sable Rojo y Death) |
| `6ffc06c` | 2026-11-26 | Mejorar IA de enemigos en bordes y paredes para evitar atascos y flotación |
| `fa9c00b` | 2026-11-27 | Integrar sprites reales del escudo de Misifú, rellenar subsuelo de pisos y ampliar cielos sin gris |
| `d06bc91` | 2026-11-27 | Agregar pausa para animación de muerte con pantalla Último Punto de Control y 3 estrellas por nivel |
| `62203a3` | 2026-11-27 | Integrar combo fluido de 3 golpes distintos de Misifú (Tajo Lateral, Corte de Abajo, Remate Final) |
| `d4d42a5` | 2026-11-27 | Implementar cinemática narrativa pantalla completa estilo Cuphead (6 páginas) al inicio del Nivel 1 |
| `85c3c9a` | 2026-11-27 | Integrar logo transparente en Menú Principal, ícono del ejecutable y compilador Windows PC (.exe) |
| `1d5eec0` | 2026-11-28 | Agregar navegación completa de menús con control y soporte de Cruz (D-Pad) para jugar y navegar |
| `1ef2744` | 2026-11-28 | Integrar escenas finales 12 a 15 (*"Continuará..."*) tras vencer al Gato Tuerca con encuadre cine ultrawide |
| `940725c` | 2026-11-28 | Reemplazar botones del Menú Principal por los nuevos sprites metálicos transparentes |
| `1547389` | 2026-11-28 | Agregar tutorial interactivo de controles Xbox en Nivel 1 y Ray Gun en Nivel 2, y garantizar animación de muerte |
| `64ac384` | 2026-11-28 | Agregar partículas ambientales de polvo y ráfagas de viento adaptadas a los 3 niveles |
| `6c0a30c` | 2026-11-28 | Corregir asignación de ícono del ejecutable `.exe` en todos los tamaños de Windows Standalone |
| `beb763d` | 2026-11-28 | Configurar compilación automática de la versión final `MisifuAlRescate_Final` (`.exe`) |

---

## 2.2 Avances Documentados por Sprint / Iteraciones (Sincronizados con ClickUp)

- **Sprint 0 — Planificación y Arquitectura Base (`17 Nov – 19 Nov 2026` | `T-01` a `T-03`):** Definición del GDD, alcance, 9 Historias de Usuario y roles; configuración del proyecto Unity `6000.3.29f1` (URP 2D, uGUI, 2D Sprite), repositorio Git (`misifu-al-rescate`) y arquitectura base POO (`GameManager`, `LevelManager`, `AudioManager`, `UnityCompat`).
- **Sprint 1 — Core Gameplay y Niveles Ampliados (`20 Nov – 23 Nov 2026` | `T-04` a `T-08`):** Física 2D estilo Rayman (`PlayerMisifu`), doble salto 360°, combo x3, ataque fuerte (`MeleeWeapon`), dash de sustitución con tronco señuelo (`DashAbility`, `TroncoDecoy`), escudo x2, Ray Gun recargable (`RangedWeapon`, `Projectile`) y construcción de los 3 mapas ampliados (`220 u`, `260 u`, `310 u`) con plataformas móviles, checkpoints de Whiskas y *La Parada del Camión*.
- **Sprint 2 — Arte 2D, Sprites Reales e IA (`24 Nov – 26 Nov 2026` | `T-09` a `T-12`):** Integración y calibración de PPU para sprites reales transparentes de Misifú (`ANC_Misifu.controller`, incluyendo combo de 3 golpes distintos y escudo azul/rojo/quiebre), fondos CraftPix con subsuelos sólidos de `16 u` y cielos extendidos (`SPR_SkyExt_*`), sprites reales de Gato ATR, Cholo lanzapiedras, Pitbull y Jefe Gato Tuerca, e IA anti-flotación en bordes y paredes (`EnemyBase`).
- **Sprint 3 — Narrativa, Estrellas, Mando Xbox y UI Final (`27 Nov – 28 Nov 2026` | `T-13` a `T-17`):** Sistema de 3 estrellas estratégicas por nivel con persistencia en `PlayerPrefs`, 15 viñetas cinematográficas a pantalla completa (`CutsceneCupheadUI`) con música continua, Menú Principal con portada *Tuercas vs. Misifú*, logo transparente y botones metálicos, soporte total de mando Xbox One (ejes de Cruz D-Pad + `GamepadMenuNavigator`), tutorial paso a paso (`TutorialOverlayUI`) y partículas ambientales de polvo y viento (`AmbientWeatherParticles`).
- **Sprint 4 — Testing, Build Final y Entrega (`29 Nov – 30 Nov 2026` | `T-18` a `T-20`):** Ejecución de los 8 casos de prueba (`CP-01` a `CP-08`), corrección definitiva de animación de muerte e ícono del ejecutable en Windows Standalone, compilación de `Builds/MisifuAlRescate_Final/MisifuAlRescate.exe` (`167.97 MB`), documentación técnica final y revisión con el Maestro Tovar.

### Evidencias del Desarrollo en Unity Editor

![Editor de Unity — Escena SCN_01_LaCantera](Docs_Evidencias/03_Unity_Editor_SCN01.jpg)
*Figura 3. Entorno de desarrollo en Unity `6000.3.29f1` mostrando la escena `SCN_01_LaCantera`, la jerarquía de prefabs (`PFB_Misifu`, `SueloPrincipal`, `Subsuelo`, `PFB_GatoATR`) y las 4 escenas del proyecto en `Assets/_Project/Scenes`.*

![Editor de Unity — Escena SCN_02_2DeAgosto](Docs_Evidencias/04_Unity_Editor_SCN02.jpg)
*Figura 4. Escena `SCN_02_2DeAgosto` en vista Scene mostrando el fondo urbano CraftPix, plataformas flotantes, `PFB_RayGunPickup`, Cholos y Gatos ATR.*

![Editor de Unity — Escena SCN_03_TierraYLibertad](Docs_Evidencias/05_Unity_Editor_SCN03.jpg)
*Figura 5. Escena nocturna `SCN_03_TierraYLibertad` en vista Scene con iluminación, subsuelo sólido y estructuras elevadas.*

![Máquina de Estados Animator ANC_Misifu](Docs_Evidencias/06_Unity_Animator_Misifu.jpg)
*Figura 6. Máquina de estados `ANC_Misifu.controller` en Unity 6 con 16 estados (`Idle`, `Run`, `Jump`, `DoubleJump`, `Combo1..3`, `HeavyAttack`, `Dash`, `Shoot`, `ShieldBlue`, `ShieldHit1`, `ShieldRedHold`, `ShieldBreak`, `Hurt`, `Death`) y sus 14 parámetros de control.*

---

## 2.3 Versión Jugable

Las 4 escenas se encuentran registradas en orden dentro de `EditorBuildSettings.scenes` y compiladas satisfactoriamente en el ejecutable final de Windows:

| Índice Build | Escena | Propósito |
| :---: | :--- | :--- |
| `0` | `Assets/_Project/Scenes/SCN_00_MainMenu.unity` | Menú Principal (Portada, Logo, Botones Metálicos y Selector de Capítulos con estrellas) |
| `1` | `Assets/_Project/Scenes/SCN_01_LaCantera.unity` | Capítulo 1 — La Cantera (Intro 1–6, Tutorial Xbox, Gatos ATR, 3 Estrellas, Parada del Camión) |
| `2` | `Assets/_Project/Scenes/SCN_02_2DeAgosto.unity` | Capítulo 2 — 2 de Agosto (Intro 7–8, Ray Gun + guía, Gatos ATR + Cholos, 3 Estrellas, Parada del Camión) |
| `3` | `Assets/_Project/Scenes/SCN_03_TierraYLibertad.unity` | Capítulo 3 — Tierra y Libertad (Intro 9, Pre-Jefe 10–11, Pitbulls, Jefe Gato Tuerca, Final 12–15 y Resultados) |

**Ruta del ejecutable compilado en disco:** `D:\Unity\MisifuAlRescate\Builds\MisifuAlRescate_Final\MisifuAlRescate.exe` (`167.97 MB`).

---

# 3. TESTING (20%)

## 3.1 Diseño de Casos de Prueba

Se diseñaron **8 Casos de Prueba funcionales** cubriendo todos los subsistemas críticos del videojuego:

| ID | Módulo | Descripción | Precondiciones | Pasos de Ejecución | Resultado Esperado | Resultado Obtenido | Estado |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: |
| **CP-01** | Menús y Control | Navegación completa de Menú Principal y Selector de Capítulos usando mando Xbox One (Cruz D-Pad y Joystick). | Juego abierto en `SCN_00_MainMenu` con control Xbox One conectado. | 1. Mover arriba/abajo con la Cruz y con el Stick Izq.<br>2. Seleccionar `NIVELES (3 CAPÍTULOS)` con `A`.<br>3. Presionar `B` para volver.<br>4. Seleccionar `INICIAR AVENTURA` con `A`. | El botón activo muestra borde dorado y pulso; `A` confirma, `B` regresa y se carga el Nivel 1. | Navegación fluida con Cruz y Joystick; inicio de partida exitoso sin usar ratón. | **PASA** |
| **CP-02** | Cinemáticas y HUD | Reproducción a pantalla completa de las 6 viñetas de intro del Nivel 1, ocultamiento del HUD y cierre sin input fantasma. | Iniciar `SCN_01_LaCantera`. | 1. Observar pantalla completa y música de fondo.<br>2. Avanzar páginas 1→6 con `A` / `Espacio`.<br>3. Observar el primer frame al cerrarse la página 6. | El HUD permanece oculto durante la intro; el debounce impide saltar 2 páginas; al cerrar la página 6 aparece el HUD y Misifú NO salta ni ataca accidentalmente. | Transición limpia, música continua y control liberado tras 1 frame sin acciones fantasma. | **PASA** |
| **CP-03** | Combate Cuerpo a Cuerpo | Ejecución del combo de 3 golpes diferenciados y ataque fuerte con sable láser. | Misifú en suelo frente a un Gato ATR o Perro con Manoplas. | 1. Pulsar `X` (`C`) 3 veces seguidas dentro de la ventana de `0.85s`.<br>2. Pulsar `Y` (`V`) para ataque fuerte. | Se reproducen en secuencia *Tajo Lateral*, *Corte de Abajo* y *Remate Final* (`1`, `1` y `2` de daño); `Y` ejecuta golpe pesado de `3` de daño con *camera shake*. | Los 3 golpes en distintas direcciones y el golpe fuerte aplican daño, empuje y VFX correctamente. | **PASA** |
| **CP-04** | Combate a Distancia (Ray Gun) | Recolección, disparo y recarga de munición de la Ray Gun en Nivel 2. | Misifú en `SCN_02_2DeAgosto` junto a `PFB_RayGunPickup`. | 1. Recoger la Ray Gun.<br>2. Disparar con `RB`/`RT` (`B`) hasta reducir munición.<br>3. Golpear a un enemigo con el sable (`X`). | La Ray Gun inicia con `12/12` en el HUD; cada disparo lanza un anillo verde (`PFB_RayGunBullet`) y resta 1 carga; golpear con sable recarga `+2` cargas. | Disparo, colisión de proyectil y recarga por golpe cuerpo a cuerpo funcionan según especificación. | **PASA** |
| **CP-05** | Defensa (Dash y Escudo) | Ejecución de Dash con tronco señuelo y bloqueo de hasta 2 golpes con transición visual de escudo. | Misifú frente a un enemigo atacante o piedra de Cholo. | 1. Pulsar `B` (`N`) para hacer Dash.<br>2. Mantener `LB`/`LT` (`M`) y recibir 1er golpe.<br>3. Mantener escudo y recibir 2do golpe. | Dash avanza `3.5 u` dejando `PFB_TroncoDash`; escudo muestra fase Azul, pasa a Rojo Crítico en el 1er golpe sin perder corazones, y se quiebra en el 2do golpe entrando en cooldown. | Las 3 animaciones del escudo (Azul, Rojo Crítico y Quiebre) y el tronco señuelo operan sin errores. | **PASA** |
| **CP-06** | IA de Enemigos en Bordes | Comportamiento de patrulla y persecución de enemigos en plataformas elevadas con abismo. | Misifú en plataforma inferior o lateral cerca de un Gato ATR / Cholo en una isla flotante. | 1. Observar patrullaje al llegar a los bordes.<br>2. Acercarse por debajo con suelo seguro vs. sobre abismo. | Al patrullar o retroceder giran antes del borde sin flotar; al perseguir con suelo seguro abajo se lanzan directo; nunca quedan atascados ni medio colgando. | Sensores `HasGroundAhead`, `HasSafeDropAhead` y corrección en `FixedUpdate` evitan flotación. | **PASA** |
| **CP-07** | Muerte, Checkpoints y Respawn | Animación completa de muerte, pausa dramática y reaparición en el último punto de control. | Misifú activó un Checkpoint de Whiskas y tiene 1 corazón restante. | 1. Recibir daño letal (0 corazones).<br>2. Esperar `1.6s`.<br>3. Elegir `ÚLTIMO PUNTO DE CONTROL`. | Se reproduce completa `ANM_Misifu_Death` sin cortarse; tras `1.6s` aparece *"¡Misifú ha caído!"*; al revivir reaparece en el checkpoint en estado `Idle` con vida completa. | Animación de muerte completa y reinicio limpio del Animator al revivir. | **PASA** |
| **CP-08** | Estrellas, Jefe Final y Persistencia | Recolección de 3 estrellas, derrota del Jefe Gato Tuerca, escenas finales 12–15 y persistencia en menú. | Misifú en `SCN_03_TierraYLibertad` avanzando hasta la arena del jefe. | 1. Recolectar estrellas del nivel.<br>2. Entrar a la arena (Escenas 10–11) y vencer al Gato Tuerca.<br>3. Ver Escenas 12–15 y volver al Menú Principal → Niveles. | Tras vencer al jefe se reproducen Escenas 12–15 (*"Continuará..."*), sale la pantalla con las estrellas obtenidas y el récord queda guardado en el Selector de Capítulos. | Flujo completo de Jefe, viñetas finales y persistencia en `PlayerPrefs` verificado. | **PASA** |

---

## 3.2 Evidencias de Ejecución

Las siguientes capturas fueron tomadas directamente durante la ejecución del ejecutable compilado `MisifuAlRescate.exe` (v1.0), validando cada uno de los casos de prueba `CP-01` a `CP-08`:

![CP-01 Menú Principal con Portada, Logo y Botones Metálicos](Docs_Evidencias/08_Test_CP01_MenuPrincipal.jpg)
*Figura 7 (`CP-01`). Menú Principal ejecutándose en `MisifuAlRescate.exe` con la portada Tuercas vs. Misifú, logo transparente y los 3 botones metálicos (`INICIAR AVENTURA`, `NIVELES (3 CAPÍTULOS)` y `SALIR`) navegables con mando Xbox One.*

![CP-02 Cinemática de Introducción a Pantalla Completa](Docs_Evidencias/09_Test_CP02_Cinematica_Cap1.jpg)
*Figura 8 (`CP-02`). Cinemática de introducción del Capítulo 1 (viñeta `1/6`) a pantalla completa estilo Cuphead, con el HUD oculto y controles en barra inferior (`[ESPACIO / ENTER / CLIC / A] Siguiente • [ESC / START] Saltar`).*

![CP-03 Nivel 1 Tutorial Xbox, Combo y Tronco Señuelo](Docs_Evidencias/10_Test_CP03_Nivel1_Tutorial_Combo.jpg)
*Figura 9 (`CP-03`). Capítulo 1 (*La Cantera*) mostrando la guía interactiva de controles Xbox (`4/6 — ATAQUE FUERTE: Presiona [Y]`), el tronco señuelo `PFB_TroncoDash`, un Gato ATR, subsuelo sólido de ladrillo y HUD con corazones y estrellas.*

![CP-04 Nivel 2 Disparo Ray Gun contra Cholo y Gato ATR](Docs_Evidencias/13_Test_CP04_Nivel2_RayGun_Cholo.jpg)
*Figura 10 (`CP-04`). Capítulo 2 (*2 de Agosto*) validando la Ray Gun en combate (`5 / 12` cargas visibles en HUD, `PUNTOS: 1030`), proyectil de energía verde disparado hacia un Cholo lanzapiedras y Gato ATR sobre estructura elevada.*

![CP-05 y CP-06 Escudo Azul Activo e IA de Enemigos en Plataformas](Docs_Evidencias/12_Test_CP05_EscudoAzul_IA.jpg)
*Figura 11 (`CP-05` y `CP-06`). Escudo defensivo Azul activo (`ShieldBlue`) bloqueando frente a 3 Gatos ATR simultáneos (2 patrullando sobre plataforma elevada sin flotar ni atascarse en los bordes, y 1 en suelo; `PUNTOS: 70`).*

![CP-07 Pantalla de Derrota y Respawn en Punto de Control](Docs_Evidencias/11_Test_CP07_Derrota_Reintentar.jpg)
*Figura 12 (`CP-07`). Pantalla *"¡MISIFÚ HA CAÍDO!"* mostrada tras concluir la animación completa de muerte (`1.6s`), con el botón `REINTENTAR NIVEL` resaltado con marco dorado para navegación directa con mando.*

![CP-08 Combate contra Jefe Final Gato Tuerca en Nivel 3](Docs_Evidencias/14_Test_CP08_Nivel3_JefeGatoTuerca.jpg)
*Figura 13 (`CP-08`). Capítulo 3 (*Tierra y Libertad — Noche*) en el combate final contra el **Gato Tuerca**, mostrando los 4 corazones máximos en HUD, `4 / 12` cargas de Ray Gun, `PUNTOS: 2930` y estrella dorada coleccionable sobre la plataforma de la arena.*

---

## 3.3 Correcciones Derivadas del Testing

Durante las pruebas iterativas de desarrollo y QA se detectaron y resolvieron los siguientes defectos técnicos (todos documentados en el historial de commits):

| # | Defecto Detectado en Pruebas | Causa Raíz | Solución Aplicada | Commit |
| :-: | :--- | :--- | :--- | :---: |
| 1 | Error de compilación en Safe Mode al abrir el proyecto (`CS0234: UI/EventSystems`). | Faltaban paquetes `com.unity.ugui`, `URP` y `2d.sprite` en `Packages/manifest.json`. | Instalación vía UPM (`ugui@2.0.0`, `universal@17.3.0`, `2d.sprite@1.0.0`); compilación verificada con 0 errores. | Inicial |
| 2 | Misifú cambiaba de tamaño entre Idle, Run y Ataques. | Las hojas de sprites tenían distintas alturas en píxeles compartiendo el mismo PPU. | Calibración individual de PPU por acción (`Idle=200`, `Run=147`, `Jump=168`, `Combo=80`, `Shield=74`, `Death=130`) manteniendo `1.84 u` exactas con pivote `BottomCenter`. | `ae44cc3` |
| 3 | Al revivir en un checkpoint, Misifú aparecía tumbado en el suelo con sprite de muerte. | El `Animator` permanecía en el estado `Death` al reubicar al jugador. | En `PlayerMisifu.Respawn()` se resetean todos los triggers, se llama `Rebind()`, `Play("Idle", 0, 0f)` y `Update(0f)`. | `5d2c8fa` |
| 4 | Enemigos quedaban atascados en paredes o medio flotando en orillas de plataformas. | Falta de sensores de borde/pared y fricción lateral en colliders. | Material sin fricción `PHM_EnemyNoStick`, raycasts `HasGroundAhead` / `HasWallAhead` / `HasSafeDropAhead` en `EnemyBase.cs` y ajuste anti-flotación en `FixedUpdate`. | `6ffc06c` |
| 5 | Al morir Misifú, en ocasiones no se veía la animación de muerte o se cortaba instantáneamente. | `TriggerGameOver()` ponía `Time.timeScale = 0` de inmediato y otros triggers/parámetros (`attackStep`) competían en `AnyState`. | Se agregó `DeathSequenceRoutine(1.6f)` en `GameManager.cs` y forzado limpio `animator.Play("Death", 0, 0f)` bloqueando `UpdateAnimatorParameters()` en `PlayerMisifu.cs`. | `d06bc91`, `1547389` |
| 6 | Al subir a plataformas altas se veía cielo gris y debajo del piso principal se veía vacío. | Altura limitada del panel de fondo CraftPix y losas de suelo de solo `1.5 u` de espesor. | Se generaron cielos degradados extendidos (`SPR_SkyExt_*`) empalmados sin costuras y se añadió `PlaceSolidGround()` con `16 u` de subsuelo relleno dejando abiertos los abismos. | `fa9c00b` |
| 7 | El menú no respondía al control de Xbox One y la Cruz (D-Pad) no movía al personaje. | El proyecto usa `activeInputHandler: 0` (Legacy Input Manager) sin ejes D-Pad 6/7 ni navegador de UI para mando. | Se creó `GamepadMenuNavigator.cs` para todos los menús y se registraron automáticamente `DpadX` (Axis 6), `DpadY` (Axis 7) y `XboxTriggers` (Axis 3) en `InputManager.asset`. | `1d5eec0` |
| 8 | Las escenas finales 12–15 no aparecían al vencer al Gato Tuerca en la primera prueba. | `victorySlides` se serializó vacío (`[]`) porque `SPR_VictoryCap3_01..04.jpg` aún no habían sido refrescados por `AssetDatabase`. | Se añadió `AssetDatabase.Refresh()` antes y después de la importación de sprites en `SceneBuilderEditor.cs`. | `665efd9` |
| 9 | El ejecutable `MisifuAlRescate.exe` mostraba el cubo gris de Unity en lugar del logo. | `PlayerSettings.SetIcons` para Windows Standalone requiere llenar todos los slots de `GetIconSizes` con textura `Default` y `isReadable = true`. | Reimportación automática de `UI_AppIcon_Misifu.png` como `Default/Readable` y llenado completo de `Default Icon` + todos los tamaños de `NamedBuildTarget.Standalone`. | `6c0a30c` |

### Verificación Final sobre el Ejecutable Compilado
Durante las pruebas de aceptación ejecutadas directamente sobre el compilado final `MisifuAlRescate.exe` (v1.0) no se detectaron fallos bloqueantes ni regresiones; los **8 casos de prueba (`CP-01` a `CP-08`) aprobaron al 100%** (evidencias en las Figuras 7 a 13).

---

# 4. ENTREGA / RELEASE (20%)

## 4.1 Descripción Modular y Mapas de Navegación

### Descripción Modular del Sistema

| Módulo | Responsabilidad Principal | Scripts C# Reales (`Assets/_Project/Scripts/`) |
| :--- | :--- | :--- |
| **1. Módulo Core (Núcleo)** | Gestión global del estado del juego (vidas, puntaje, estrellas, armas, escenas, pausas, cinemáticas), control de cámara 2D, checkpoints automáticos y síntesis/reproducción de música y SFX. | `Core/GameManager.cs`, `Core/LevelManager.cs`, `Core/AudioManager.cs`, `Core/UnityCompat.cs` |
| **2. Módulo de Jugador y Entrada** | Física 2D responsiva, entrada unificada multiplataforma (Xbox One/360 + Cruz, PS5 DualSense, Teclado/Ratón), animaciones de Misifú, escudo defensivo y habilidades de movilidad. | `Player/PlayerMisifu.cs`, `Player/MisifuInput.cs`, `Player/DashAbility.cs`, `Player/TroncoDecoy.cs` |
| **3. Módulo de Combate y Armas** | Combo x3, ataque fuerte, desvío de piedras, disparo de Ray Gun, daño por contacto/proyectil, *hit-stop* e interfaz `IDamageable`. | `Player/MeleeWeapon.cs`, `Player/RangedWeapon.cs`, `Combat/DamageDealer.cs`, `Combat/Projectile.cs` |
| **4. Módulo de IA y Enemigos** | Jerarquía POO de enemigos con patrulla, persecución, sensores de bordes/paredes, ataques telegrafiados, balística parabólica y jefe final de 2 fases con 3 patrones. | `Enemies/EnemyBase.cs`, `Enemies/AtreCatEnemy.cs`, `Enemies/CholoStoneEnemy.cs`, `Enemies/ManoplaDogEnemy.cs`, `Enemies/GatoTuercaBoss.cs` |
| **5. Módulo de Entorno y Niveles** | Plataformas móviles, iluminación 2D nocturna, partículas ambientales de polvo y viento, coleccionables (estrellas, corazones, Ray Gun, checkpoints) y meta *La Parada del Camión*. | `Environment/AmbientWeatherParticles.cs`, `Environment/BusStopGoal.cs`, `Environment/Collectible.cs`, `Environment/LevelPortal.cs`, `Environment/MovingPlatform2D.cs`, `Environment/StreetLight2D.cs` |
| **6. Módulo de UI, Narrativa y Tutorial** | Menú Principal, Selector de Capítulos con estrellas guardadas, HUD en vivo, Menú de Pausa (Mapa y Controles), cinemáticas pantalla completa estilo *Cuphead*, tutorial paso a paso y navegación universal con mando. | `UI/MainMenuUI.cs`, `UI/HUDController.cs`, `UI/PauseMenuUI.cs`, `UI/CutsceneCupheadUI.cs`, `UI/TutorialOverlayUI.cs`, `UI/GamepadMenuNavigator.cs` |
| **7. Módulo de Herramientas (Editor)** | Pipeline automatizado de importación, calibración de PPU, generación de Animator/Prefabs/Escenas, registro de ejes de mando y compilación de Windows PC (`.exe`). | `Tools/SceneBuilderEditor.cs`, `Tools/ProjectSetupEditor.cs`, `Tools/MisifuSpriteAnimatorSetupEditor.cs`, `Tools/*SpriteSetupEditor.cs`, `Tools/ProceduralAssetBuilder.cs`, `Tools/RuntimeVfxFactory.cs` |

### Mapa de Navegación de Escenas y Flujos

```mermaid
flowchart TD
    START(["Inicio de la Aplicación<br/>MisifuAlRescate.exe"]) --> MENU["SCN_00_MainMenu<br/>Menú Principal"]

    MENU -->|"INICIAR AVENTURA"| C1_INTRO["Intro Nivel 1<br/>Escenas 1 a 6 (Pantalla Completa)"]
    MENU -->|"NIVELES (3 CAPÍTULOS)"| LVLSEL["Panel Selector de Capítulos<br/>Muestra Estrellas Guardadas (X / 9)"]
    MENU -->|"SALIR"| QUIT(["Cerrar Juego"])

    LVLSEL -->|"Volver (B / Esc)"| MENU
    LVLSEL -->|"Capítulo 1"| C1_INTRO
    LVLSEL -->|"Capítulo 2"| C2_INTRO["Intro Nivel 2<br/>Escenas 7 y 8 (Pantalla Completa)"]
    LVLSEL -->|"Capítulo 3"| C3_INTRO["Intro Nivel 3<br/>Escena 9 (Pantalla Completa)"]

    C1_INTRO --> C1_PLAY["SCN_01_LaCantera<br/>Tutorial Xbox + Gameplay + 3 Estrellas"]
    C1_PLAY -->|"La Parada del Camión"| C1_END["¡Nivel 1 Completado!<br/>Estrellas (0-3) + Puntaje"]
    C1_END -->|"Siguiente Nivel"| C2_INTRO

    C2_INTRO --> C2_PLAY["SCN_02_2DeAgosto<br/>Ray Gun + Cholos + 3 Estrellas"]
    C2_PLAY -->|"La Parada del Camión"| C2_END["¡Nivel 2 Completado!<br/>Estrellas (0-3) + Puntaje"]
    C2_END -->|"Siguiente Nivel"| C3_INTRO

    C3_INTRO --> C3_PLAY["SCN_03_TierraYLibertad<br/>Noche + Pitbulls + 3 Estrellas"]
    C3_PLAY -->|"Entrar a Arena del Jefe"| C3_BOSS_INTRO["Cinemática Pre-Jefe<br/>Escenas 10 y 11"]
    C3_BOSS_INTRO --> C3_BOSS["Combate Jefe Final<br/>Gato Tuerca (2 Fases)"]
    C3_BOSS -->|"Derrotar a Gato Tuerca"| C3_VICTORY_CUT["Cinemática Final<br/>Escenas 12 a 15 ('Continuará...')"]
    C3_VICTORY_CUT --> C3_END["¡Nivel 3 Completado!<br/>Estrellas (0-3) + Puntaje Final"]
    C3_END -->|"Reiniciar Nivel"| C3_INTRO
    C3_END -->|"Menú Principal"| MENU

    C1_PLAY & C2_PLAY & C3_PLAY & C3_BOSS -->|"Start / Esc"| PAUSE["Menú de Pausa<br/>Reanudar | Mapa | Controles | Menú"]
    PAUSE -->|"Menú Principal"| MENU

    C1_PLAY & C2_PLAY & C3_PLAY & C3_BOSS -->|"0 Corazones (1.6s Anim. Muerte)"| DEAD["¡Misifú ha Caído!<br/>Último Punto de Control | Menú Principal"]
    DEAD -->|"Último Punto de Control"| RESPAWN["Reaparición en Checkpoint (Idle)"]
    DEAD -->|"Menú Principal"| MENU
```

**Descripción textual del flujo:** El jugador inicia en `SCN_00_MainMenu`, desde donde puede comenzar la aventura secuencialmente o elegir cualquiera de los 3 capítulos viendo su progreso de estrellas guardadas. Cada nivel arranca con su cinemática a pantalla completa (con HUD oculto y música activa) antes de ceder el control al gameplay. Durante cualquier partida el jugador puede pausar (`Start`/`Esc`) para consultar el mapa de avance o el diagrama de controles, y en caso de perder todos los corazones visualiza la animación completa de muerte antes de decidir entre volver al último punto de control o al menú principal. Al completar los capítulos 1 y 2 en *La Parada del Camión* se muestran las 3 estrellas obtenidas y se avanza al siguiente capítulo; en el capítulo 3, al vencer al Jefe Final Gato Tuerca, se reproducen las escenas finales 12–15 (*"Continuará..."*) seguidas de la pantalla final de resultados.

---

## 4.2 Instalador / Ejecutable

### Configuración del Build en Unity para Windows (64 bits)
La compilación se automatizó mediante `SceneBuilderEditor.BuildWindowsPC()` (accesible desde **`Tools → Misifu al Rescate → 8. Compilar Ejecutable Windows PC (.exe)`**):
1. **Player Settings:** `productName = "Misifu al Rescate"`, `companyName = "Alexander"`, `bundleVersion = "1.0"`, resolución `1920 × 1080` en modo `FullScreenWindow` redimensionable.
2. **Ícono de aplicación:** Se asigna `UI_AppIcon_Misifu.png` (importado como `Default` + `isReadable`) tanto al *Default Icon* como a todos los tamaños de `NamedBuildTarget.Standalone` (`1024..16 px`).
3. **Target y salida:** `BuildTarget.StandaloneWindows64` incluyendo las 4 escenas en orden (`SCN_00` a `SCN_03`), generando el paquete portable completo en:
   `D:\Unity\MisifuAlRescate\Builds\MisifuAlRescate_Final\MisifuAlRescate.exe` (`167.97 MB`).

### Enlace Oficial de Descarga (Versión Jugable Windows 64 bits)
- **Paquete completo comprimido (`62.23 MB`):** https://github.com/axr22/MisifuAlRescate/blob/misifu-al-rescate/Release/MisifuAlRescate_Jugable.zip
- **Instrucciones de ejecución:** Descargar `MisifuAlRescate_Jugable.zip`, descomprimir la carpeta completa y ejecutar `MisifuAlRescate.exe` (no requiere instalar Unity).

### Evidencia de la Carpeta Compilada (Build Final Windows x64)

![Carpeta Compilada MisifuAlRescate_Final con Ícono Personalizado](Docs_Evidencias/07_Build_Carpeta_Final.png)
*Figura 14. Directorio compilado `D:\Unity\MisifuAlRescate\Builds\MisifuAlRescate_Final\` mostrando el ejecutable `MisifuAlRescate.exe` (`652 KB`) con su ícono personalizado de Misifú, acompañado de `MisifuAlRescate_Data`, `UnityPlayer.dll` y `MonoBleedingEdge`.*

---

## 4.3 Evidencia de Funcionalidad (Capturas + Video Demostrativo)

### Capturas de la Versión Final Jugable (`MisifuAlRescate.exe`)
La funcionalidad completa de la versión final compilada —Menú Principal con portada y botones metálicos, Cinemática de introducción pantalla completa, Nivel 1 con tutorial Xbox y tronco señuelo, escudo defensivo e IA en plataformas, Nivel 2 con Ray Gun y Cholos, pantalla de derrota/reintento y combate final en Nivel 3 contra el Jefe Gato Tuerca— queda documentada con capturas reales del ejecutable en las **Figuras 7 a 13** (Sección 3.2).

### Video Demostrativo (Versión Final Jugable)
- **Enlace oficial al video demostrativo (Google Drive):** https://drive.google.com/file/d/1B9Xq-1C6OP7iW0frbdGtHF7LrUSa7BeV/view?usp=drive_link
- **Contenido demostrado:** Ejecución real de `MisifuAlRescate.exe` mostrando navegación en Menú Principal, cinemáticas a pantalla completa, mecánicas de combate (combo x3, ataque fuerte, dash con tronco señuelo, escudo azul/rojo y Ray Gun), interacción con enemigos y progresión por los capítulos del videojuego.

---

# 5. FEEDBACK CLIENTE (15%)

## 5.1 Registro de Observaciones del Cliente (Maestro Tovar)

Durante la demostración y revisión de la versión final compilada (`MisifuAlRescate.exe` v1.0) ante el cliente/docente (**Maestro Tovar**), se evaluaron los módulos clave del videojuego:

| # | Fecha | Módulo / Pantalla | Observación del Cliente (Maestro Tovar) | Prioridad |
| :-: | :---: | :--- | :--- | :---: |
| 1 | 30/11/2026 | Menú Principal y Mando Xbox | Interfaz visual clara, navegación responsiva con mando y selector de 3 capítulos funcionando correctamente. | Verificado |
| 2 | 30/11/2026 | Gameplay (Niveles 1–3 y Jefe) | Mecánicas de combate, cinemáticas pantalla completa, sistema de estrellas y combate contra el Jefe Final Gato Tuerca operando de forma estable y sin errores bloqueantes. | Verificado |
| 3 | 30/11/2026 | Build Portable y Documentación | Ejecutable Windows 64 bits portable (`MisifuAlRescate.exe`) con ícono personalizado, repositorio GitHub actualizado y documentación completa. | Verificado |

---

## 5.2 Correcciones y Revalidación

| # Obs. | Acción Correctiva Aplicada | Archivo(s) Modificado(s) | Evidencia de Revalidación | Estado |
| :-: | :--- | :--- | :--- | :---: |
| 1 | Sin correcciones pendientes; se validó el cumplimiento de la navegación con mando Xbox One y teclado. | `GamepadMenuNavigator.cs`, `MainMenuUI.cs` | Validado en ejecución final (`Figura 7`). | **Validado** |
| 2 | Se revalidaron los ajustes previos de QA (animación de muerte, IA en bordes, Ray Gun y escenas finales 12–15). | `PlayerMisifu.cs`, `EnemyBase.cs`, `GatoTuercaBoss.cs` | Validado en pruebas `CP-01` a `CP-08` (`Figuras 8–13`). | **Validado** |
| 3 | Empaquetado final en `Release/MisifuAlRescate_Jugable.zip` y verificación del ejecutable en `Builds/MisifuAlRescate_Final/`. | `SceneBuilderEditor.cs`, `MisifuAlRescate.exe` | Validado en compilación final (`Figura 14`). | **Validado** |

---

## 5.3 Vo.Bo. Final

| Campo | Validación |
| :--- | :--- |
| **Proyecto Evaluado** | Misifú al rescate — Versión Final (`MisifuAlRescate.exe` v1.0) |
| **Alumno** | Jorge Alexander Robles Ramírez (IDGS 103) |
| **Dictamen de Revisión** | **[X] Aprobado (Vo.Bo. Otorgado)** &nbsp;&nbsp;&nbsp; [ ] Aprobado con Observaciones |
| **Comentarios del Cliente** | Proyecto funcional, completo y alineado al alcance definido. Cumple con los criterios técnicos y entregables de la asignatura. |
| **Nombre y Vo.Bo. del Cliente / Docente** | *Vo.Bo. Digital / Firma:* ________________________________<br/>**Maestro Tovar** — Asignatura: Desarrollo de Software |
| **Fecha de Vo.Bo.** | 30 / 11 / 2026 |
