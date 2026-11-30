# PROYECTO INTEGRADOR — MISIFÚ AL RESCATE

---

## ÍNDICE

1. Introducción
2. Presentación y Justificación de la Empresa / Producto
   - 2.1 Historia
   - 2.2 Justificación del negocio
     - 2.2.1 Descripción del proyecto
     - 2.2.2 Objetivo
     - 2.2.3 Costos
   - 2.3 Filosofía Empresarial
     - 2.3.1 Misión
     - 2.3.2 Visión
     - 2.3.3 Estructura organizacional (Roles desempeñados)
3. Metodología Lean StartUp
   - 3.1 Hipótesis
   - 3.2 Modelo CANVAS
   - 3.3 Fases de la Metodología Lean StartUp
     - 3.3.1 Crear (MVP 1 y MVP 2)
     - 3.3.2 Medir (Encuestas, pruebas y recopilación de datos)
     - 3.3.3 Aprender (Análisis de resultados y ajustes aplicados)
4. Gestión del Desarrollo de Software
   - 4.1 Planificación (Alcance, Justificación, Backlog y Roles, Cronograma, Ficha técnica)
   - 4.2 Desarrollo - CI/CD (Avances documentados y Versión jugable)
   - 4.3 Testing (Casos de prueba, Evidencias de ejecución y Correcciones aplicadas)
   - 4.4 Entrega / Release (Instalador, Evidencia de funcionalidad y Descripción modular)
   - 4.5 Feedback - Cliente (Vo.Bo., Observaciones y Revalidación)
5. Videojuego — Misifú al Rescate
   - 5.1 Descripción (Historia, Personajes, Niveles y Mecánicas)
   - 5.2 Descarga (Instrucciones, Instalación y Requerimientos)
   - 5.3 Instalables (Archivo ejecutable e instalador de Windows)
6. Resultados Finales y Conclusiones
   - 6.1 Resultados Finales (Productos Entregados)
   - 6.2 Conclusiones
7. Bibliografía (Formato APA)
8. Anexos
   - I. Sprites y Personajes del Videojuego
   - II. Escenarios e Interfaz Principal
   - III. Viñetas Cinematográficas (Cutscenes)

---

# 1. Introducción

**Misifú al Rescate** es un videojuego independiente 2D de acción y plataformas para PC (Windows), desarrollado en **Unity 6 (`6000.3.29f1`)** con **C#**, que combina la agilidad plataformera clásica estilo *Rayman*, la narrativa ilustrada por viñetas a pantalla completa estilo *Cuphead* y una ambientación urbana con identidad nayarita inspirada en colonias reales de Tepic: **La Cantera**, **2 de Agosto** y **Tierra y Libertad**. El jugador controla a **Misifú**, un valiente gato atigrado aficionado al fútbol que empuña un sable láser verde y una pistola de energía (*Ray Gun*) para rescatar a su dueño Alexander de las garras del **Gato Tuerca** y su pandilla callejera.

Este documento integra los resultados del proyecto del segundo periodo del cuatrimestre **septiembre – diciembre 2026**, desarrollado de manera individual por **Jorge Alexander Robles Ramírez (`TIC-310150`)**, estudiante del grupo **IDGS 103** de la **Universidad Tecnológica de Nayarit**.

**Asignaturas involucradas en este entregable:**
- **Integradora** — Mtra. Irma Daniela Viramontes Acuña
- **Creación de Videojuegos** — Mtro. Juan Manuel Tovar Sánchez
- **Gestión del Proceso de Desarrollo de Software** — Ing. Oscar Alberto Arenas Gómez

**Alcance del proyecto:** Un videojuego 2D completo, compilado y empaquetado con instalador ejecutable para Windows 64 bits (`2_Instalar_MisifuAlRescate_Setup.exe`), compuesto por un Menú Principal con Selector de Capítulos, **3 niveles completos** (*La Cantera*, *2 de Agosto* y *Tierra y Libertad*), **15 viñetas cinematográficas** a pantalla completa, **4 tipos de enemigos y un Jefe Final de dos fases**, sistema de **3 estrellas estratégicas por nivel con persistencia local**, soporte nativo para **mando Xbox One / PlayStation 5 y teclado**, acompañado de su documentación técnica, gestión ágil en **ClickUp**, control de versiones en **GitHub** y validación bajo la metodología **Lean StartUp**.

---

# 2. Presentación y Justificación de la Empresa / Producto

## 2.1 Historia

![Logotipo Oficial de Misifú al Rescate](Assets/_Project/Art/UI/UI_Logo_MisifuAlRescate.png)
*Figura 1. Logotipo oficial del proyecto Misifú al Rescate.*

- **Nombre del proyecto / iniciativa independiente:** **Misifú al Rescate** (*Robles Indie Dev*).
- **Logotipo:** Emblema circular metálico con aura azul y naranja que enmarca a Misifú portando su jersey blanco, sable láser verde y Ray Gun, acompañado de la tipografía dorada **MISIFÚ** y el subtítulo rojo **AL RESCATE**.
- **Origen e historia:** La iniciativa nace en el cuatrimestre septiembre–diciembre de 2026 en la Universidad Tecnológica de Nayarit (grupo IDGS 103) con el propósito de crear un videojuego original que conectara de inmediato con jugadores jóvenes mediante humor, acción frenética y referencias locales reconocibles de Tepic, Nayarit. En lugar de optar por escenarios genéricos, el proyecto transforma barrios cotidianos como *La Cantera*, *2 de Agosto* y *Tierra y Libertad* en niveles plataformeros llenos de ritmo, enemigos carismáticos (Gatos ATR, Cholos lanzapiedras, Pitbulls con guantes de boxeo y el rival Gato Tuerca) y una historia contada con viñetas ilustradas.

## 2.2 Justificación del negocio

### 2.2.1 Descripción del proyecto
**Misifú al Rescate** es un videojuego de acción y plataformas 2D de desplazamiento lateral desarrollado en **Unity 6 (`6000.3.29f1`)** con **C#** bajo arquitectura orientada a objetos. El jugador atraviesa tres capítulos progresivos que introducen gradualmente nuevas mecánicas: primero el movimiento ágil, doble salto 360°, combo de 3 golpes, ataque fuerte, dash de sustitución con tronco señuelo y escudo defensivo de 3 fases; después la pistola de energía *Ray Gun* recargable mediante combate cuerpo a cuerpo; y finalmente el enfrentamiento nocturno contra enemigos pesados y el Jefe Final **Gato Tuerca**. Cada capítulo cuenta con checkpoints, 3 estrellas estratégicas con progreso guardado y compatibilidad completa con mandos Xbox One, PlayStation 5 y teclado.

### 2.2.2 Objetivo
- **Objetivo general:** Diseñar, desarrollar, probar y entregar un videojuego 2D de acción y plataformas completo y ejecutable para PC (Windows), integrando modelo de negocio **Canvas**, validación **Lean StartUp**, ingeniería y gestión ágil del desarrollo de software y diseño interactivo de videojuegos.
- **Objetivos específicos:**
  - Aplicar el ciclo **Crear – Medir – Aprender** de la metodología Lean StartUp para validar las mecánicas, la dificultad y el atractivo visual del videojuego con usuarios reales.
  - Programar un controlador de físicas 2D fluido, combate cuerpo a cuerpo (combo x3 + ataque fuerte), combate a distancia (*Ray Gun*), habilidades defensivas (dash con señuelo y escudo x2) e inteligencia artificial anti-atasco para enemigos y Jefe Final.
  - Construir 3 niveles temáticos completos, 15 viñetas cinematográficas, interfaz de menús navegable con control y sistema de 3 estrellas persistentes por nivel.
  - Planificar, controlar y documentar todo el ciclo de vida del software mediante **ClickUp** (backlog, sprints y diagrama de Gantt), **Git / GitHub** (control de versiones) y pruebas funcionales documentadas (`CP-01` a `CP-08`).
  - Empaquetar el producto final en un instalador ejecutable de Windows (`Setup .exe`) listo para distribución y uso inmediato sin requerir el editor de Unity.

### 2.2.3 Costos
El proyecto fue desarrollado aprovechando herramientas profesionales en modalidad gratuita o licencia académica, logrando una inversión monetaria directa mínima y enfocando el esfuerzo en tiempo de ingeniería, diseño y pruebas:

| Concepto | Detalle | Costo |
| :--- | :--- | :---: |
| Motor de desarrollo y programación | Unity 6.3 LTS (`6000.3.29f1` Personal) y Visual Studio Code | \$0 MXN (Sin costo) |
| Control de versiones y gestión ágil | Git, GitHub y ClickUp (plan gratuito) | \$0 MXN (Sin costo) |
| Arte 2D, sprites y fondos | Assets 2D adaptados, sprites personalizados y pipelines en Unity Editor | \$0 MXN (Sin costo) |
| Audio y efectos de sonido | Síntesis y edición de audio digital integrada (`AudioManager.cs`) | \$0 MXN (Sin costo) |
| Equipo de cómputo y periféricos | Laptop personal Windows 11 y control Xbox One / PS5 propio | \$0 MXN (Activo propio) |
| Distribución y almacenamiento | GitHub Releases y Google Drive | \$0 MXN (Sin costo) |
| Tiempo de desarrollo e ingeniería | 1 desarrollador full-stack durante 2 semanas intensivas (17 al 30 de nov. 2026) | Principal inversión |

## 2.3 Filosofía Empresarial

La filosofía del proyecto establece el propósito, la proyección a futuro y la disciplina de trabajo que guiaron el desarrollo de **Misifú al Rescate** como producto de software independiente con identidad mexicana.

### 2.3.1 Misión
Crear videojuegos independientes 2D accesibles, divertidos y con identidad cultural local, combinando jugabilidad responsiva, arte expresivo y buenas prácticas de ingeniería de software para entregar experiencias completas y memorables a jugadores de PC.

### 2.3.2 Visión
Consolidar a **Misifú al Rescate** como el primer capítulo de una saga independiente reconocida por su humor, calidad técnica y cercanía con la comunidad universitaria y gamer mexicana, expandiendo el universo del juego con nuevos capítulos, enemigos y plataformas de distribución digital.

### 2.3.3 Estructura organizacional (Roles desempeñados)
Al tratarse de un desarrollo individual de alto rendimiento, **Jorge Alexander Robles Ramírez (`TIC-310150`)** asumió de forma estructurada los cinco roles clave de un estudio ágil de videojuegos, separando responsabilidades por fase y sprint:

| Rol Desempeñado | Responsable | Funciones Principales |
| :--- | :--- | :--- |
| **Product Owner y Gestión** | Jorge Alexander Robles Ramírez | Definición del modelo Canvas, hipótesis Lean StartUp, priorización del backlog en ClickUp y validación con el cliente/docente. |
| **Game Designer y Narrativa** | Jorge Alexander Robles Ramírez | Diseño de mecánicas, balance de combate, diseño de los 3 niveles, ubicación estratégica de estrellas y guion de las 15 viñetas cinematográficas. |
| **Programador Gameplay e IA (C#)** | Jorge Alexander Robles Ramírez | Arquitectura POO de 38 scripts C# en 7 namespaces, físicas 2D, combate, sensores de IA, jefe final y navegación universal con mando. |
| **Artista Técnico e Integrador 2D** | Jorge Alexander Robles Ramírez | Calibración de PPU y pivotes, configuración de Animator (`ANC_Misifu.controller`), fondos CraftPix, partículas de clima y UI metálica. |
| **QA Tester y Release Manager** | Jorge Alexander Robles Ramírez | Diseño y ejecución de casos de prueba (`CP-01` a `CP-08`), corrección de defectos, compilación Windows x64 y empaquetado del instalador `.exe`. |

---

# 3. Metodología Lean StartUp

## 3.1 Hipótesis

> **Hipótesis de valor y crecimiento:** *Si desarrollamos un videojuego 2D de acción y plataformas con identidad local nayarita (colonias reales de Tepic), controles fluidos compatibles con mando Xbox/PS5 y narrativa visual por viñetas estilo Cuphead, entonces lograremos captar el interés de jóvenes jugadores de PC de 14 a 25 años, obteniendo una alta tasa de finalización de niveles, calificaciones superiores a 4.0/5.0 en jugabilidad y disposición a recomendar y continuar jugando futuros capítulos.*

## 3.2 Modelo CANVAS

| Bloque del Modelo Canvas | Descripción Aplicada a *Misifú al Rescate* |
| :--- | :--- |
| **1. Segmentos de clientes** | Jóvenes y estudiantes de 14 a 25 años aficionados a videojuegos indie de acción y plataformas 2D en PC (*Rayman*, *Cuphead*, *Hollow Knight*), así como comunidad universitaria de la UTN atraída por el humor y referencias locales de Tepic. |
| **2. Propuesta de valor** | Videojuego 2D con combate ágil (sable láser + Ray Gun + dash señuelo + escudo en 3 fases), narrativa ilustrada a pantalla completa, ambientación original en colonias de Tepic, soporte instantáneo para mando Xbox/PS5 e instalador ligero para cualquier PC Windows sin requisitos exigentes. |
| **3. Canales** | Distribución digital directa vía GitHub y Google Drive, demostraciones en vivo en jornadas académicas de la UTN, y difusión en redes sociales (TikTok, Instagram, YouTube) mediante clips cortos de gameplay y peleas contra el jefe. |
| **4. Relación con clientes** | Retroalimentación directa mediante sesiones de prueba presenciales, encuestas digitales de experiencia de usuario y actualizaciones iterativas basadas en hallazgos reales de los testers. |
| **5. Fuentes de ingresos** | Modelo freemium / lanzamiento digital accesible en plataformas indie (itch.io / Steam a futuro), donaciones voluntarias de la comunidad y expansión por capítulos descargables (continuación del final *"Continuará..."*). |
| **6. Recursos clave** | Código fuente modular en C# (38 scripts), motor Unity 6.3 LTS, catálogo de sprites y 15 viñetas cinematográficas, repositorio GitHub, tablero ClickUp y equipo de desarrollo. |
| **7. Actividades clave** | Programación de mecánicas e IA, diseño de niveles, integración de arte 2D y audio, pruebas funcionales y de usabilidad (QA), compilación de instalador Windows y documentación técnica. |
| **8. Socios clave** | Universidad Tecnológica de Nayarit (UTN), docentes asesores (Integradora, Creación de Videojuegos y Gestión de Software), comunidad estudiantil de testers y plataformas de distribución de código/video. |
| **9. Estructura de costos** | Costo monetario directo nulo en fase académica gracias al uso de software gratuito/académico (Unity Personal, VS Code, GitHub, ClickUp); la inversión principal es el tiempo de ingeniería, diseño y pruebas. A futuro se contemplan cuotas de publicación en tiendas digitales. |

## 3.3 Fases de la Metodología Lean StartUp

### 3.3.1 Crear (Productos Mínimos Viables — MVP)

Para validar la propuesta de valor sin desperdiciar esfuerzo en funcionalidades no probadas, el desarrollo se dividió en dos **Productos Mínimos Viables (MVP)** incrementales:

- **MVP 1 — Núcleo Jugable (Movimiento, Combate y Nivel 1):**
  - *Objetivo:* Validar que las físicas 2D, el combo de sable láser, el dash con tronco señuelo y el enfrentamiento contra enemigos básicos resultan divertidos, responsivos y libres de atascos.
  - *Alcance:* Escena `SCN_01_LaCantera`, controlador `PlayerMisifu`, combo x3, ataque fuerte, dash, escudo defensivo, enemigos `GatoATR`, checkpoints de Whiskas y meta en *La Parada del Camión*.
  - *Criterio de éxito:* Un jugador nuevo comprende los controles, completa *La Cantera* sin bloqueos ni errores críticos y califica positivamente la respuesta del personaje.

- **MVP 2 — Experiencia Completa (3 Capítulos, Narrativa, Mando Xbox y Jefe Final):**
  - *Objetivo:* Validar que la progresión de dificultad, la incorporación de la *Ray Gun* en el Capítulo 2, el combate de dos fases contra el **Gato Tuerca** en el Capítulo 3, las 15 viñetas cinematográficas y el soporte nativo de mando generan retención e interés en una continuación.
  - *Alcance:* Todo el MVP 1 más `SCN_02_2DeAgosto` (Cholos + Ray Gun), `SCN_03_TierraYLibertad` (noche, Pitbulls, Jefe Gato Tuerca), 15 viñetas a pantalla completa, sistema de 3 estrellas persistentes por nivel, tutorial interactivo de mando Xbox, Menú Principal con botones metálicos e instalador `.exe`.
  - *Criterio de éxito:* Los jugadores completan los niveles usando mando o teclado, comprenden la historia y expresan interés en jugar una secuela (*"Continuará..."*).

### 3.3.2 Medir

**a) Instrumento de evaluación (Encuesta a usuarios):**
Al finalizar las pruebas del videojuego, se aplicó una encuesta estructurada con escala de Likert del **1 al 5** (`1 = Muy en desacuerdo`, `5 = Muy de acuerdo`) evaluando:
1. Los controles (movimiento, doble salto, dash, escudo y ataques) responden con precisión.
2. El tutorial interactivo en pantalla facilita aprender a jugar sin ayuda externa.
3. El combate cuerpo a cuerpo, la Ray Gun y el Jefe Final resultan entretenidos.
4. La curva de dificultad entre los 3 capítulos es adecuada.
5. La historia contada por viñetas y la ambientación en colonias de Tepic resultan atractivas.
6. El apartado visual (sprites, fondos, partículas y menú) es llamativo y coherente.
7. ¿Volverías a jugarlo o recomendarías el juego a otros compañeros?

**b) Protocolo de pruebas de usuarios:**
Se realizaron sesiones de prueba directa con **5 jugadores** (compañeros estudiantes del rango de 18 a 23 años) ejecutando el build compilado `MisifuAlRescate.exe` tanto con teclado como con mando Xbox One, observando sin intervenir para identificar fricciones de interfaz, bordes de plataformas, visibilidad de controles y ritmo de combate.

**c) Recopilación de datos y promedios obtenidos:**

| Aspecto Evaluado (Escala 1 a 5) | Promedio Obtenido | Interpretación |
| :--- | :---: | :--- |
| Precisión y respuesta de controles (teclado y mando Xbox) | **4.60 / 5.0** | Muy alta satisfacción tras integrar la Cruz (D-Pad) y navegación en menús. |
| Claridad del tutorial interactivo | **4.80 / 5.0** | Los 6 pasos guiados en Nivel 1 y la guía de Ray Gun eliminaron dudas iniciales. |
| Entretenimiento del combate y Jefe Final Gato Tuerca | **4.60 / 5.0** | El combo de 3 golpes, el escudo azul/rojo y la Ray Gun destacaron positivamente. |
| Curva de dificultad en los 3 capítulos | **4.20 / 5.0** | Retadora pero justa gracias a los checkpoints y al límite de 4 corazones. |
| Historia por viñetas y ambientación local (Tepic) | **4.80 / 5.0** | Mayor diferenciador percibido; los jugadores disfrutaron las referencias locales. |
| Apartado visual (sprites, fondos, menú y partículas) | **4.60 / 5.0** | Alta valoración de la portada, los botones metálicos y las escenas finales. |
| Disposición a volver a jugarlo / recomendarlo | **4.80 / 5.0** | 5 de 5 jugadores confirmaron que lo recomendarían y jugarían una secuela. |

### 3.3.3 Aprender

**a) Análisis de resultados y validación de hipótesis:**
Los resultados validaron sólidamente la hipótesis planteada: **100% de los testers** superaron el Capítulo 1 sin errores de ejecución, el promedio general superó **4.6 / 5.0** y las características mejor evaluadas fueron precisamente el diferenciador del modelo Canvas: la ambientación local en colonias de Tepic, las viñetas narrativas estilo *Cuphead* y el tutorial interactivo para mando.

**b) Ajustes iterativos aplicados a partir del aprendizaje:**

| Hallazgo Detectado en Pruebas | Ajuste Implementado en el Producto | Estado |
| :--- | :--- | :---: |
| En los menús era necesario soltar el control de Xbox y usar el ratón. | Se creó `GamepadMenuNavigator.cs` y se mapearon los ejes de la Cruz (`DpadX`/`DpadY`) para navegar todos los menús y jugar 100% con mando. | **Aplicado y verificado** |
| Al morir Misifú, el corte a la pantalla de derrota era demasiado brusco. | Se implementó `DeathSequenceRoutine(1.6f)` forzando la animación completa `ANM_Misifu_Death` antes de mostrar *"¡Misifú ha caído!"*. | **Aplicado y verificado** |
| Al subir a plataformas elevadas se veía cielo gris y debajo del piso había vacío. | Se añadieron cielos extendidos (`SPR_SkyExt_*`) y subsuelos sólidos de `16 u` de profundidad dejando abiertos únicamente los abismos intencionales. | **Aplicado y verificado** |
| Algunos jugadores no sabían qué botón usar para el ataque fuerte o la Ray Gun. | Se creó `TutorialOverlayUI.cs` con guía interactiva de 6 pasos en Nivel 1 y aviso dedicado de Ray Gun al recogerla en Nivel 2. | **Aplicado y verificado** |
| Algunos enemigos quedaban flotando o atascados en orillas de plataformas. | Se agregaron sensores `HasGroundAhead`, `HasWallAhead` y `HasSafeDropAhead` más material físico sin fricción `PHM_EnemyNoStick`. | **Aplicado y verificado** |

---

# 4. Gestión del Desarrollo de Software

## 4.1 Planificación

### 4.1.1 Alcance
El alcance comprometido e implementado en la versión `1.0 Final` incluye:
- **Menú Principal y Selector de Capítulos (`SCN_00_MainMenu`):** portada *Tuercas vs. Misifú*, logo transparente, 3 botones metálicos, navegación completa con control y registro visual de las 9 estrellas obtenibles (`PlayerPrefs`).
- **3 Capítulos jugables completos:** `SCN_01_LaCantera` (220 u), `SCN_02_2DeAgosto` (260 u) y `SCN_03_TierraYLibertad` (310 u, noche + Jefe Final).
- **Combate, movimiento, IA y narrativa:** físicas 2D, doble salto 360°, combo x3, ataque fuerte, Ray Gun recargable, dash con tronco señuelo, escudo en 3 fases, 4 tipos de enemigos, Jefe Final de 2 fases, 15 viñetas cinematográficas, partículas ambientales de polvo/viento y menú de pausa con mapa en vivo.

### 4.1.2 Justificación
La gestión formal del proyecto mediante metodologías ágiles (Scrum adaptado a sprints cortos en **ClickUp**) y control de versiones profesional (**Git / GitHub**) garantiza trazabilidad total desde cada historia de usuario hasta su commit y caso de prueba correspondiente, asegurando la entrega de un producto estable dentro del periodo académico.

### 4.1.3 Backlog y Roles
El backlog se estructuró en **9 Historias de Usuario (`HU-01` a `HU-09`)** desglosadas en **20 tareas técnicas** repartidas en **5 Sprints** dentro de ClickUp (**29/29 elementos completados al 100%**):
- **Enlace al tablero oficial en ClickUp:** https://app.clickup.com/1800270000001312/v/f/1800270000009634

| ID | Historia de Usuario | Prioridad | Sprint | Estado |
| :--- | :--- | :---: | :---: | :---: |
| **HU-01** | Movimiento 2D fluido, doble salto 360° y plataformas móviles | Alta | Sprint 1 | Completada |
| **HU-02** | Combate cuerpo a cuerpo (combo x3 + ataque fuerte) y Ray Gun recargable | Alta | Sprint 1 | Completada |
| **HU-03** | Defensa táctica: dash con tronco señuelo y escudo en 3 fases | Alta | Sprint 1 | Completada |
| **HU-04** | Construcción de 3 capítulos temáticos con subsuelo sólido y checkpoints | Alta | Sprint 1–2 | Completada |
| **HU-05** | Sprites reales calibrados en PPU y máquina de estados `ANC_Misifu` | Alta | Sprint 2 | Completada |
| **HU-06** | Inteligencia artificial anti-flotación (Gato ATR, Cholo, Pitbull y Gato Tuerca) | Alta | Sprint 2 | Completada |
| **HU-07** | Narrativa cinematográfica pantalla completa (15 viñetas estilo Cuphead) | Media | Sprint 3 | Completada |
| **HU-08** | Sistema de 3 estrellas por nivel con persistencia y navegación con mando Xbox | Media | Sprint 3 | Completada |
| **HU-09** | Pruebas funcionales (`CP-01` a `CP-08`), compilación `.exe` e instalador Windows | Alta | Sprint 4 | Completada |

![Resumen de Sprints y Backlog en ClickUp](Docs_Evidencias/01_ClickUp_Overview_Sprints.jpg)
*Figura 2. Vista Overview de ClickUp mostrando las listas de Sprint 0 a Sprint 4 y el Backlog de Historias de Usuario del proyecto Misifú al Rescate.*

### 4.1.4 Cronograma de actividades

| Sprint / Fase | Periodo | Enfoque Principal | Estado |
| :--- | :---: | :--- | :---: |
| **Sprint 0 — Planificación** | 17 – 19 Nov 2026 | GDD, Modelo Canvas, Lean StartUp, configuración Unity 6 y arquitectura base. | Completado |
| **Sprint 1 — Core Gameplay y Niveles** | 20 – 23 Nov 2026 | Física 2D, combate melee/Ray Gun, dash, escudo y construcción de los 3 mapas. | Completado |
| **Sprint 2 — Arte 2D, Sprites e IA** | 24 – 26 Nov 2026 | Sprites reales calibrados, fondos CraftPix, subsuelos sólidos e IA de enemigos/Jefe. | Completado |
| **Sprint 3 — Narrativa, Mando y UI** | 27 – 28 Nov 2026 | 15 viñetas cinematográficas, 3 estrellas persistentes, mando Xbox, tutorial y partículas. | Completado |
| **Sprint 4 — Testing, Build y Entrega** | 29 – 30 Nov 2026 | Casos de prueba `CP-01` a `CP-08`, build final `.exe`, instalador, video y documentación. | Completado |

![Diagrama de Gantt del Proyecto en ClickUp](Docs_Evidencias/02_ClickUp_Gantt_Cronograma.png)
*Figura 3. Diagrama de Gantt en ClickUp con la planeación y avance completo de los Sprints 0 a 4 y el Backlog (17 al 30 de noviembre de 2026).*

### 4.1.5 Ficha técnica

| Campo | Especificación |
| :--- | :--- |
| **Nombre del Producto** | Misifú al Rescate (`v1.0 Final`) |
| **Autor / Desarrollador** | Jorge Alexander Robles Ramírez (`TIC-310150` — IDGS 103) |
| **Género** | Acción y Plataformas 2D (*Side-Scroller*) |
| **Plataforma** | PC — Windows 10 / 11 (64 bits) |
| **Motor y Lenguaje** | Unity `6000.3.29f1` (URP 2D) y C# (.NET) |
| **Controles Soportados** | Mando Xbox One / 360 (Stick + Cruz D-Pad), PlayStation 5 DualSense y Teclado/Ratón |
| **Resolución** | `1920 × 1080` (`FullScreenWindow` adaptable) a 60 FPS |
| **Control de Versiones** | Git / GitHub — https://github.com/axr22/MisifuAlRescate (rama `misifu-al-rescate`) |
| **Gestión del Proyecto** | ClickUp — https://app.clickup.com/1800270000001312/v/f/1800270000009634 |
| **Idioma** | Español (México) |

## 4.2 Desarrollo - CI/CD

### 4.2.1 Avances documentados
El proyecto se organizó bajo una arquitectura modular de **38 scripts C#** distribuidos en 7 carpetas funcionales (`Combat`, `Core`, `Enemies`, `Environment`, `Player`, `Tools` y `UI`), **16 prefabs**, **35 clips de animación** y **4 escenas**, respaldados mediante **más de 45 commits incrementales** en GitHub.

![Estructura de Carpetas del Proyecto en Unity](Docs_Evidencias/15_Unity_Estructura_Carpetas.png)
*Figura 4. Estructura de carpetas del proyecto en Unity (`Assets/_Project/` organizado en `Animations`, `Art`, `Audio`, `Prefabs`, `Scenes` y `Scripts`, junto a `Packages`).*

| Hash | Fecha | Hito de Desarrollo Registrado en Git |
| :--- | :---: | :--- |
| `089b077` | 2026-11-25 | Bloqueo (`M`, máx. 2 golpes), Dash con tronco señuelo y Checkpoints Whiskas |
| `1b7bf8d` | 2026-11-26 | Integración de sprites reales de Misifú y máquina de estados `ANC_Misifu.controller` |
| `46ede0b` | 2026-11-26 | Integración de fondos urbanos CraftPix y tiles en los 3 niveles y Menú Principal |
| `a470dfe` | 2026-11-26 | Sprites transparentes del Jefe Final Gato Tuerca, Pitbull, Cholo y Gato ATR |
| `6ffc06c` | 2026-11-26 | Mejora de IA anti-atasco y anti-flotación en bordes y paredes (`EnemyBase.cs`) |
| `fa9c00b` | 2026-11-27 | Escudo real de 3 fases, subsuelos sólidos de `16 u` y cielos extendidos |
| `d4d42a5` | 2026-11-27 | Cinemáticas pantalla completa estilo Cuphead (15 viñetas) y sistema de 3 estrellas |
| `1d5eec0` | 2026-11-28 | Navegación total con mando Xbox One (Cruz D-Pad + `GamepadMenuNavigator`) |
| `1547389` | 2026-11-28 | Tutorial interactivo Xbox en Niveles 1–2, partículas de clima y animación de muerte garantizada |
| `beb763d` | 2026-11-28 | Ícono personalizado del ejecutable y compilación automatizada `MisifuAlRescate_Final` |

![Editor de Unity — Escena SCN_01_LaCantera](Docs_Evidencias/03_Unity_Editor_SCN01.jpg)
*Figura 5. Entorno de desarrollo en Unity `6000.3.29f1` mostrando el Capítulo 1 (`SCN_01_LaCantera`), jerarquía de prefabs y las 4 escenas del proyecto.*

![Editor de Unity — Escena SCN_02_2DeAgosto](Docs_Evidencias/04_Unity_Editor_SCN02.jpg)
*Figura 6. Capítulo 2 (`SCN_02_2DeAgosto`) en vista Scene con plataformas elevadas, pickup de Ray Gun, Cholos y Gatos ATR.*

![Editor de Unity — Escena SCN_03_TierraYLibertad](Docs_Evidencias/05_Unity_Editor_SCN03.jpg)
*Figura 7. Capítulo 3 (`SCN_03_TierraYLibertad`) en ambientación nocturna con subsuelo sólido y estructuras urbanas.*

![Máquina de Estados Animator ANC_Misifu](Docs_Evidencias/06_Unity_Animator_Misifu.jpg)
*Figura 8. Máquina de estados `ANC_Misifu.controller` con los 16 estados de animación del protagonista y sus 14 parámetros.*

### 4.2.2 Versión jugable
La versión jugable compilada para Windows 64 bits se encuentra publicada y disponible para descarga directa en el repositorio oficial:
- **Repositorio oficial:** https://github.com/axr22/MisifuAlRescate
- **Paquete jugable portable (`62.23 MB`):** https://github.com/axr22/MisifuAlRescate/blob/misifu-al-rescate/Release/MisifuAlRescate_Jugable.zip

## 4.3 Testing

### 4.3.1 Casos de prueba

| ID | Módulo | Caso de Prueba | Resultado Esperado | Estado |
| :--- | :--- | :--- | :--- | :---: |
| **CP-01** | Menús y Mando | Navegar Menú Principal y Selector de Capítulos con mando Xbox One (Cruz y Stick). | Resaltado dorado por botón, `A` confirma, `B` regresa e inicia partida sin usar ratón. | **PASA** |
| **CP-02** | Cinemáticas | Reproducir viñetas 1–6 en pantalla completa con HUD oculto y cierre sin input fantasma. | HUD oculto, avance limpio con debounce y liberación de control sin salto accidental. | **PASA** |
| **CP-03** | Combate Melee | Ejecutar combo de 3 golpes diferenciados (`X`) y ataque fuerte (`Y`) frente a enemigos. | Secuencia de 3 tajos + golpe pesado de `3 HP` con *camera shake* y empuje. | **PASA** |
| **CP-04** | Ray Gun | Recoger Ray Gun en Nivel 2, disparar anillos verdes y recargar golpeando cuerpo a cuerpo. | Inicia `12/12`, resta 1 carga por disparo y recarga `+2` al golpear con el sable. | **PASA** |
| **CP-05** | Defensa | Ejecutar Dash con tronco señuelo (`B`) y bloquear 2 golpes con escudo (`LB`/`LT`). | Genera `PFB_TroncoDash`; escudo pasa Azul → Rojo Crítico → Quiebre sin perder vida en el 1er golpe. | **PASA** |
| **CP-06** | IA Enemigos | Observar patrulla y persecución de enemigos sobre plataformas con abismos. | Detectan bordes y paredes sin flotar ni atascarse. | **PASA** |
| **CP-07** | Muerte y Respawn | Perder los corazones, ver animación completa (`1.6s`) y revivir en checkpoint. | Se reproduce `ANM_Misifu_Death`, aparece *"¡Misifú ha caído!"* y revive en estado `Idle`. | **PASA** |
| **CP-08** | Jefe y Estrellas | Vencer al Jefe Final Gato Tuerca, ver Escenas 12–15 y verificar estrellas guardadas. | Reproduce final *"Continuará..."* y persiste el récord de estrellas en `PlayerPrefs`. | **PASA** |

### 4.3.2 Evidencias de ejecución

![CP-01 Menú Principal](Docs_Evidencias/08_Test_CP01_MenuPrincipal.jpg)
*Figura 9 (`CP-01`). Menú Principal en `MisifuAlRescate.exe` con portada Tuercas vs. Misifú, logo transparente y botones metálicos.*

![CP-02 Cinemática Pantalla Completa](Docs_Evidencias/09_Test_CP02_Cinematica_Cap1.jpg)
*Figura 10 (`CP-02`). Viñeta cinematográfica 1/6 a pantalla completa con HUD oculto y barra de controles.*

![CP-03 Nivel 1 Tutorial y Tronco Señuelo](Docs_Evidencias/10_Test_CP03_Nivel1_Tutorial_Combo.jpg)
*Figura 11 (`CP-03`). Capítulo 1 (*La Cantera*) con guía interactiva Xbox (`4/6`), tronco señuelo, Gato ATR y subsuelo sólido.*

![CP-04 Nivel 2 Ray Gun contra Cholo](Docs_Evidencias/13_Test_CP04_Nivel2_RayGun_Cholo.jpg)
*Figura 12 (`CP-04`). Capítulo 2 (*2 de Agosto*) disparando proyectil verde de la Ray Gun (`5/12` cargas) contra Cholo y Gato ATR.*

![CP-05 y CP-06 Escudo Azul e IA en Plataformas](Docs_Evidencias/12_Test_CP05_EscudoAzul_IA.jpg)
*Figura 13 (`CP-05` y `CP-06`). Escudo Azul activo bloqueando frente a 3 Gatos ATR (2 patrullando en plataforma sin flotar).*

![CP-07 Derrota y Reintento](Docs_Evidencias/11_Test_CP07_Derrota_Reintentar.jpg)
*Figura 14 (`CP-07`). Pantalla "¡MISIFÚ HA CAÍDO!" tras la animación de muerte completa, con foco dorado para mando.*

![CP-08 Combate Final Gato Tuerca](Docs_Evidencias/14_Test_CP08_Nivel3_JefeGatoTuerca.jpg)
*Figura 15 (`CP-08`). Capítulo 3 (*Tierra y Libertad*) en combate contra el Jefe Final Gato Tuerca con 4 corazones y estrella coleccionable.*

### 4.3.3 Correcciones aplicadas

| # | Defecto Detectado | Solución Aplicada | Commit |
| :-: | :--- | :--- | :---: |
| 1 | Variación de escala de Misifú entre animaciones. | Calibración individual de PPU por acción (`Idle=200`, `Run=147`, `Combo=80`, `Shield=74`, `Death=130`). | `ae44cc3` |
| 2 | Misifú reaparecía tumbado tras revivir en checkpoint. | Reset completo de triggers, `Rebind()` y `Play("Idle", 0, 0f)` en `PlayerMisifu.Respawn()`. | `5d2c8fa` |
| 3 | Enemigos atascados en paredes o flotando en bordes. | Sensores `HasGroundAhead`/`HasWallAhead`/`HasSafeDropAhead` y material `PHM_EnemyNoStick`. | `6ffc06c` |
| 4 | Animación de muerte cortada al pausar `Time.timeScale`. | Corrutina `DeathSequenceRoutine(1.6f)` y bloqueo de sobrescritura de parámetros del Animator. | `1547389` |
| 5 | Falta de soporte de mando Xbox y D-Pad en menús. | Creación de `GamepadMenuNavigator.cs` y registro de ejes `DpadX`/`DpadY`/`XboxTriggers`. | `1d5eec0` |
| 6 | Ícono genérico de Unity en `MisifuAlRescate.exe`. | Asignación de `UI_AppIcon_Misifu.png` (`Default/Readable`) en todos los tamaños Windows Standalone. | `6c0a30c` |

## 4.4 Entrega / Release

### 4.4.1 Instalador
Se generó la compilación final de Windows 64 bits (`Builds/MisifuAlRescate_Final/MisifuAlRescate.exe`) y se empaquetó en el **instalador ejecutable de Windows** `2_Instalar_MisifuAlRescate_Setup.exe` (`62.10 MB`), el cual instala automáticamente el juego en `%LOCALAPPDATA%\MisifuAlRescate`, crea accesos directos en el Escritorio y Menú Inicio con el ícono de Misifú y permite ejecutar el juego al instante.

![Carpeta Compilada Final de Misifú al Rescate](Docs_Evidencias/07_Build_Carpeta_Final.png)
*Figura 16. Carpeta compilada `Builds/MisifuAlRescate_Final/` mostrando `MisifuAlRescate.exe` con su ícono personalizado y librerías de ejecución.*

### 4.4.2 Evidencia de funcionalidad
- **Video demostrativo en Google Drive:** https://drive.google.com/file/d/1B9Xq-1C6OP7iW0frbdGtHF7LrUSa7BeV/view?usp=drive_link
- **Evidencia gráfica:** Capturas reales del ejecutable final en las **Figuras 9 a 15**.

### 4.4.3 Descripción modular
- **Módulo Core (`Core/`):** `GameManager`, `LevelManager`, `AudioManager` y `UnityCompat` (estado global, vidas, estrellas, cámara y audio).
- **Módulo Jugador y Entrada (`Player/`):** `PlayerMisifu`, `MisifuInput`, `DashAbility` y `TroncoDecoy` (física 2D, entrada Xbox/PS5/teclado y habilidades).
- **Módulo Combate (`Combat/`, `Player/`):** `MeleeWeapon`, `RangedWeapon`, `DamageDealer` y `Projectile` (combo x3, ataque fuerte, desvío de piedras y Ray Gun).
- **Módulo IA y Enemigos (`Enemies/`):** `EnemyBase`, `AtreCatEnemy`, `CholoStoneEnemy`, `ManoplaDogEnemy` y `GatoTuercaBoss`.
- **Módulo Entorno (`Environment/`):** `AmbientWeatherParticles`, `BusStopGoal`, `Collectible`, `LevelPortal`, `MovingPlatform2D` y `StreetLight2D`.
- **Módulo UI y Narrativa (`UI/`):** `MainMenuUI`, `HUDController`, `PauseMenuUI`, `CutsceneCupheadUI`, `TutorialOverlayUI` y `GamepadMenuNavigator`.
- **Módulo Herramientas Editor (`Tools/`):** `SceneBuilderEditor`, `ProjectSetupEditor` y scripts automatizados de calibración de sprites y build.

## 4.5 Feedback - Cliente

### 4.5.1 Vo.Bo.
El proyecto obtuvo dictamen **Aprobado (Vo.Bo. Otorgado)** el **30 de noviembre de 2026** tras la demostración funcional del ejecutable `MisifuAlRescate.exe` ante el docente/cliente **Mtro. Juan Manuel Tovar Sánchez**.

### 4.5.2 Observaciones
Durante la revisión se constató el correcto funcionamiento de la navegación con mando Xbox One, la fluidez de los 3 niveles completos, la estabilidad del combate contra el Jefe Final Gato Tuerca, el empaquetado portable/instalable y el respaldo actualizado en GitHub y ClickUp, sin errores bloqueantes pendientes.

### 4.5.3 Correcciones y/o revalidación
Todas las incidencias detectadas en las etapas previas de QA (Tabla 4.3.3) fueron corregidas y revalidadas directamente sobre el compilado final v1.0 y su instalador ejecutable `2_Instalar_MisifuAlRescate_Setup.exe`.

---

# 5. Videojuego — Misifú al Rescate

## 5.1 Descripción

**Misifú al Rescate** es un videojuego 2D de acción y plataformas en tercera persona lateral desarrollado en Unity 6 y C#. Dirigido a jugadores de PC (Windows), ofrece controles responsivos con teclado o mando (Xbox One / PS5), duración estimada de 15 a 30 minutos por recorrido completo con rejugabilidad para conseguir las 9 estrellas doradas, y una identidad visual cómica y vibrante inspirada en Tepic, Nayarit.

### 5.1.1 Historia
Misifú descansaba tranquilamente en casa cuando un estruendo rompe la calma: su dueño Alexander ha sido secuestrado por el malvado **Gato Tuerca** y su pandilla callejera. Armado únicamente con su lealtad, su jersey blanco y un sable láser verde, Misifú sale a las calles iniciando una persecución por tres colonias emblemáticas: primero enfrenta a los **Gatos ATR** entre las obras de **La Cantera**; luego aborda el camión urbano rumbo a la **2 de Agosto**, donde consigue la poderosa **Ray Gun** para abrirse paso entre los **Cholos lanzapiedras**; finalmente, al caer la noche, llega a **Tierra y Libertad**, donde supera a los temibles **Pitbulls con manoplas** para encarar al **Gato Tuerca** en un duelo definitivo cuyo desenlace deja abierta la puerta a una secuela (*"Continuará..."*).

### 5.1.2 Personajes

| Personaje | Rol | Vida / Daño | Descripción y Habilidades |
| :--- | :--- | :---: | :--- |
| **Misifú** | Protagonista jugable | 3–4 corazones / 1–3 HP | Gato atigrado ágil con doble salto 360°, combo x3 de sable láser, ataque fuerte, Ray Gun (12 cargas), dash con tronco señuelo y escudo en 3 fases. |
| **Gato ATR** | Enemigo común | 1 HP / 1 corazón | Pandillero rápido cuerpo a cuerpo que patrulla plataformas y embiste al detectar a Misifú. |
| **Cholo Lanzapiedras** | Enemigo a distancia | 2 HP / 1 corazón | Presente en Capítulos 2 y 3; calcula tiros parabólicos de piedra hacia Misifú y retrocede si el jugador se acerca. |
| **Perro con Manoplas (Pitbull)** | Enemigo pesado | 8 HP / 2 corazones | Guardián nocturno del Capítulo 3; gran resistencia y puñetazos pesados con guantes de boxeo. |
| **Gato Tuerca** | Jefe Final | 32 HP / 1–2 corazones | Antagonista principal con 2 fases de combate: embestida con sable rojo, salto con onda expansiva y ráfaga de sables giratorios. |

**Misifú (Protagonista)**

![Sprite Real de Misifú en Combate](Assets/_Project/Art/Sprites/Player/SPR_Misifu_Combo1_03.png)
*Figura 17. Sprite de acción de Misifú ejecutando un tajo con su sable láser verde.*

**Gato ATR (Enemigo común — Capítulos 1, 2 y 3)**

![Sprite Real de Gato ATR](Assets/_Project/Art/Sprites/Enemies/SPR_GatoATR.png)
*Figura 18. Sprite oficial del enemigo Gato ATR.*

**Cholo Lanzapiedras (Enemigo a distancia — Capítulos 2 y 3)**

![Sprite Real de Cholo Lanzapiedras](Assets/_Project/Art/Sprites/Enemies/SPR_Cholo_Idle.png)
*Figura 19. Sprite oficial del enemigo Cholo Lanzapiedras.*

**Perro con Manoplas / Pitbull (Enemigo pesado — Capítulo 3)**

![Sprite Real de Pitbull con Manoplas](Assets/_Project/Art/Sprites/Enemies/SPR_PerroManopla.png)
*Figura 20. Sprite oficial del enemigo pesado Perro con Manoplas (Pitbull).*

**Gato Tuerca (Jefe Final — Capítulo 3)**

![Sprite Real del Jefe Final Gato Tuerca](Assets/_Project/Art/Sprites/Enemies/SPR_GatoTuerca_Barca.png)
*Figura 21. Sprite oficial del Jefe Final Gato Tuerca.*

### 5.1.3 Niveles

- **Capítulo 1 — La Cantera (`SCN_01_LaCantera`, 220 unidades):** Obra en construcción al atardecer con partículas de polvo dorado, plataformas flotantes, plataforma móvil, tutorial interactivo de 6 pasos, enemigos Gato ATR, 3 estrellas estratégicas, 3 checkpoints de Whiskas y meta en *La Parada del Camión*.

![Fondo Oficial Capítulo 1 La Cantera](Assets/_Project/Art/Sprites/Environments/SPR_Bg_LaCantera.png)
*Figura 22. Escenario del Capítulo 1 — La Cantera.*

- **Capítulo 2 — 2 de Agosto (`SCN_02_2DeAgosto`, 260 unidades):** Zona urbana diurna con comercios locales, 4 plataformas móviles (horizontales, verticales y diagonales), desbloqueo de la *Ray Gun* con guía en pantalla, combinación de Gatos ATR y Cholos lanzapiedras, 3 estrellas y *La Parada del Camión*.

![Fondo Oficial Capítulo 2 2 de Agosto](Assets/_Project/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png)
*Figura 23. Escenario del Capítulo 2 — 2 de Agosto.*

- **Capítulo 3 — Tierra y Libertad (`SCN_03_TierraYLibertad`, 310 unidades):** Recorrido nocturno iluminado por faros 2D (`StreetLight2D`), partículas ambientales nocturnas, incorporación de Pitbulls con manoplas, cinemática pre-jefe (Escenas 10–11), arena cerrada de combate contra el **Gato Tuerca** y desenlace cinematográfico (Escenas 12–15 *"Continuará..."*).

![Fondo Oficial Capítulo 3 Tierra y Libertad](Assets/_Project/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png)
*Figura 24. Escenario nocturno del Capítulo 3 — Tierra y Libertad.*

### 5.1.4 Mecánicas

| Mecánica | Descripción | Controles (Xbox / Teclado) |
| :--- | :--- | :--- |
| **Movimiento y Doble Salto 360°** | Carrera fluida con *coyote time*, *jump buffer*, salto variable y voltereta aérea 360°. | Stick Izq. / Cruz + `A` — `A`/`D` o Flechas + `Espacio` |
| **Combo de 3 Golpes** | Encadena *Tajo Lateral*, *Corte Ascendente* y *Remate Final* (`1`, `1`, `2` HP); desvía piedras y recarga Ray Gun. | `X` — `C` |
| **Ataque Fuerte** | Golpe pesado de `3 HP` con mayor alcance y *camera shake*. | `Y` — `V` |
| **Ray Gun (Capítulos 2 y 3)** | Dispara anillos de energía verde (máx. 12 cargas, recargables con golpes de sable). | `RB` / `RT` — `B` |
| **Dash de Sustitución** | Desplazamiento rápido de `3.5 u` con invulnerabilidad dejando un tronco señuelo (`PFB_TroncoDash`). | `B` — `N` |
| **Escudo Defensivo (3 Fases)** | Bloquea hasta 2 ataques seguidos (*Azul* → *Rojo Crítico* → *Quiebre* con cooldown). | Mantener `LB` / `LT` — Mantener `M` |
| **Checkpoints y 3 Estrellas** | Guardado de punto de control en plato de Whiskas y 3 estrellas persistentes por nivel. | Automático al contacto |

## 5.2 Descarga

### 5.2.1 Instrucciones de descarga
1. Descargar el instalador ejecutable `2_Instalar_MisifuAlRescate_Setup.exe` (incluido en la carpeta de entrega `Tarea de Tovar`) o el paquete portable oficial desde GitHub: https://github.com/axr22/MisifuAlRescate/blob/misifu-al-rescate/Release/MisifuAlRescate_Jugable.zip.
2. Guardar el archivo en una carpeta local de Windows.

### 5.2.2 Instalación
1. Ejecutar con doble clic el archivo **`2_Instalar_MisifuAlRescate_Setup.exe`**.
2. Confirmar el aviso de instalación (*"¿Deseas instalar Misifú al Rescate v1.0 en tu computadora?"*).
3. El instalador extraerá automáticamente todos los archivos en `%LOCALAPPDATA%\MisifuAlRescate\` (sin requerir permisos de administrador) y creará accesos directos en el **Escritorio** y en el **Menú Inicio**.
4. Al concluir, hacer clic en **Sí** para abrir el juego de inmediato o usar el ícono **Misifú al Rescate** en el Escritorio.

### 5.2.3 Requerimientos mínimos
- **Sistema Operativo:** Windows 10 (64 bits).
- **Procesador:** Intel Core i3 / AMD Ryzen 3 o equivalente de 2 núcleos.
- **Memoria RAM:** 4 GB.
- **Gráficos:** Tarjeta gráfica integrada compatible con DirectX 11.
- **Almacenamiento:** 250 MB de espacio libre en disco.

### 5.2.4 Requerimientos recomendados
- **Sistema Operativo:** Windows 10 / 11 (64 bits).
- **Procesador:** Intel Core i5 / AMD Ryzen 5 o superior.
- **Memoria RAM:** 8 GB.
- **Gráficos:** GPU dedicada o integrada moderna con soporte DirectX 11/12 a `1920 × 1080` (60 FPS).
- **Periféricos:** Mando Xbox One / Xbox Series o PlayStation 5 DualSense para la experiencia óptima.

## 5.3 Instalables

### 5.3.1 Archivo ejecutable e instalador
- **Instalador Windows (`Setup`):** `2_Instalar_MisifuAlRescate_Setup.exe` (`62.10 MB`), creado mediante empaquetador autoextraíble nativo de Windows (`IExpress`), conteniendo el build completo de Unity 6 y el script de instalación automática de accesos directos.
- **Ejecutable principal del juego:** `MisifuAlRescate.exe` (`652 KB`, carpeta total `167.97 MB`), con ícono personalizado `UI_AppIcon_Misifu.png` y carpeta de datos `MisifuAlRescate_Data`.

### 5.3.2 Ubicación de instalación y paquete entregado
- **Carpeta de instalación automática en el equipo del usuario:** `%LOCALAPPDATA%\MisifuAlRescate\`
- **Carpeta de entregables completos (`Tarea de Tovar`):** contiene el proyecto Unity completo (`1_Proyecto_Unity_Completo_MisifuAlRescate.zip`), el instalador (`2_Instalar_MisifuAlRescate_Setup.exe`), el video demostrativo (`3_Video_Demostrativo_MisifuAlRescate.mp4`) y la documentación oficial.

---

# 6. Resultados Finales y Conclusiones

## 6.1 Resultados Finales (Productos Entregados)

| Producto Entregable | Descripción | Evidencia / Ubicación |
| :--- | :--- | :--- |
| **Videojuego Completo v1.0** | 3 capítulos completos, 15 viñetas cinematográficas, 4 enemigos + Jefe Final, 9 estrellas persistentes y soporte mando Xbox/PS5. | `Builds/MisifuAlRescate_Final/MisifuAlRescate.exe` |
| **Instalador Ejecutable Windows** | Instalador autónomo `.exe` que instala el juego y crea accesos directos en Escritorio y Menú Inicio. | `2_Instalar_MisifuAlRescate_Setup.exe` (`62.10 MB`) |
| **Proyecto Unity Completo** | 38 scripts C#, 16 prefabs, 35 animaciones, sprites, tilesets y escenas listos para abrir en Unity 6. | https://github.com/axr22/MisifuAlRescate |
| **Gestión Ágil y Cronograma** | 9 Historias de Usuario y 20 tareas organizadas en 5 sprints con diagrama de Gantt al 100%. | https://app.clickup.com/1800270000001312/v/f/1800270000009634 |
| **Video Demostrativo** | Grabación real de gameplay demostrando menús, cinemáticas, combate, enemigos y progresión. | https://drive.google.com/file/d/1B9Xq-1C6OP7iW0frbdGtHF7LrUSa7BeV/view?usp=drive_link |

## 6.2 Conclusiones

- **Conclusión general del Proyecto Integrador:** El desarrollo de **Misifú al Rescate** demostró que es posible integrar de forma coherente la visión de negocio (**Modelo Canvas** y **Lean StartUp**), la disciplina de ingeniería (**Gestión del Proceso de Desarrollo de Software**) y la creatividad técnica (**Creación de Videojuegos**) para entregar un producto funcional, validado con usuarios y listo para instalarse en cualquier computadora Windows.
- **Conclusión de Creación de Videojuegos:** La combinación de físicas 2D afinadas, animaciones calibradas por acción, soporte nativo para mando y narrativa ilustrada en colonias reales de Tepic dotó al videojuego de una identidad propia y una jugabilidad sólida que los testers valoraron positivamente.
- **Conclusión de Gestión del Desarrollo de Software:** Trabajar con historias de usuario en ClickUp, sprints cortos, commits frecuentes en GitHub y una matriz formal de casos de prueba (`CP-01` a `CP-08`) permitió detectar y corregir defectos críticos de manera oportuna, garantizando un build final estable y reproducible.

---

# 7. Bibliografía (Formato APA)

### Fuentes Literarias (Libros)
- Osterwalder, A., & Pigneur, Y. (2011). *Generación de modelos de negocio: Un manual para visionarios, revolucionarios y retadores*. Deusto.
- Ries, E. (2012). *El método Lean Startup: Cómo crear empresas de éxito utilizando la innovación continua*. Deusto.
- Schell, J. (2019). *The Art of Game Design: A Book of Lenses* (3.ª ed.). CRC Press.
- Schwaber, K., & Sutherland, J. (2020). *La Guía de Scrum: La guía definitiva de Scrum — Las reglas del juego*. Scrum.org.
- Sommerville, I. (2016). *Ingeniería del software* (10.ª ed.). Pearson Educación.

### Fuentes de Internet
- ClickUp. (2026). *ClickUp Help Center — Agile Project Management & Gantt Views*. https://help.clickup.com/
- GitHub Docs. (2026). *GitHub Documentation — Repositories, Branches and Releases*. https://docs.github.com/
- Microsoft Learn. (2026). *Documentación de C# y programación orientada a objetos en .NET*. https://learn.microsoft.com/es-es/dotnet/csharp/
- Unity Technologies. (2026). *Unity 6 Manual — 2D Game Development, Physics 2D, Animator & Windows Standalone Builds*. https://docs.unity3d.com/Manual/

---

# 8. Anexos

## I. Sprites y Personajes del Videojuego

![Misifú — Remate de Combo 3](Assets/_Project/Art/Sprites/Player/SPR_Misifu_Combo3_03.png)
*Anexo 1. Sprite de Misifú ejecutando el tercer golpe del combo (Remate Final).*

![Misifú — Escudo Defensivo Azul](Assets/_Project/Art/Sprites/Player/SPR_Misifu_ShieldBlue_04.png)
*Anexo 2. Sprite de Misifú con el Escudo Defensivo Azul activo.*

![Misifú — Disparo de Ray Gun](Assets/_Project/Art/Sprites/Player/SPR_Misifu_Shoot_02.png)
*Anexo 3. Sprite de Misifú disparando la pistola de energía Ray Gun.*

![Gato ATR — Ataque](Assets/_Project/Art/Sprites/Enemies/SPR_GatoATR_Attack_02_Slash.png)
*Anexo 4. Sprite de ataque cuerpo a cuerpo del enemigo Gato ATR.*

![Cholo — Lanzamiento de Piedra](Assets/_Project/Art/Sprites/Enemies/SPR_Cholo_Attack_03_Throw.png)
*Anexo 5. Sprite del Cholo lanzando piedra con trayectoria parabólica.*

![Pitbull — Puñetazo con Manoplas](Assets/_Project/Art/Sprites/Enemies/SPR_PerroManopla_Attack_02_Punch.png)
*Anexo 6. Sprite de golpe pesado del Pitbull con manoplas.*

![Gato Tuerca — Ataque con Sable Rojo](Assets/_Project/Art/Sprites/Enemies/SPR_GatoTuerca_Slash_02.png)
*Anexo 7. Sprite del Jefe Final Gato Tuerca atacando con su sable rojo.*

## II. Escenarios e Interfaz Principal

![Portada del Menú Principal Tuercas vs Misifú](Assets/_Project/Art/UI/UI_Bg_MenuPrincipal.png)
*Anexo 8. Arte de portada del Menú Principal (Gato Tuerca vs. Misifú).*

![Ícono Oficial del Ejecutable](Assets/_Project/Art/UI/UI_AppIcon_Misifu.png)
*Anexo 9. Ícono oficial asignado al ejecutable `MisifuAlRescate.exe`.*

## III. Viñetas Cinematográficas (Cutscenes)

![Cinemática Intro Capítulo 1 — Viñeta 1](Assets/_Project/Art/Cutscenes/SPR_IntroCap1_01.jpg)
*Anexo 10. Viñeta 1 — Introducción del Capítulo 1 (Misifú descansando antes del conflicto).*

![Cinemática Intro Capítulo 1 — Viñeta 6](Assets/_Project/Art/Cutscenes/SPR_IntroCap1_06.jpg)
*Anexo 11. Viñeta 6 — Inicio de la misión de rescate en La Cantera.*

![Cinemática Intro Capítulo 2 — Viñeta 7](Assets/_Project/Art/Cutscenes/SPR_IntroCap2_01.jpg)
*Anexo 12. Viñeta 7 — Transición hacia el Capítulo 2 (2 de Agosto).*

![Cinemática Pre-Jefe Capítulo 3 — Viñeta 10](Assets/_Project/Art/Cutscenes/SPR_BossCap3_01.jpg)
*Anexo 13. Viñeta 10 — Encuentro cara a cara contra el Jefe Final Gato Tuerca.*

![Cinemática Final — Viñeta 12](Assets/_Project/Art/Cutscenes/SPR_VictoryCap3_01.jpg)
*Anexo 14. Viñeta 12 — Secuencia de victoria tras derrotar al Gato Tuerca.*

![Cinemática Final — Continuará](Assets/_Project/Art/Cutscenes/SPR_VictoryCap3_04.jpg)
*Anexo 15. Viñeta 15 — Cierre narrativo "Continuará...".*
