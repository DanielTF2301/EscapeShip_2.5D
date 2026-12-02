<div align="center">

# 🚀 EscapeShip 2.5D

**Cruza tres zonas hostiles, esquiva rocas y drones, y llega a la plataforma de evacuación.**

`Unity 6 (6000.6.5f1)` · `URP` · `WebGL / Windows`

[▶ Jugar online](https://lanrra.itch.io/escapeship) · [🎬 Vídeos y presentación](https://canva.link/7xhxkmr2hsgpns5)

</div>

---

## 📖 Historia

El planeta rojo se ha convertido en una trampa. Tras un aterrizaje forzoso, la capitana **Nova**, piloto veterana de la nave *EscapeShip*, debe cruzar tres zonas llenas de rocas, obstáculos móviles y drones hostiles hasta llegar a la plataforma de evacuación. Con el combustible y la munición justos, cada aterrizaje cuenta.

## 👩‍🚀 Personaje

**Capitana Nova** pilota la nave *EscapeShip*: una nave de empuje vertical con propulsor, giro lateral y un cañón láser. Es ágil, pero frágil: tiene pocas vidas y un depósito limitado, así que tendrá que recoger suministros por el camino.

---

## 🎮 Cómo se juega

| Acción | Control |
|---|---|
| Girar la nave | `A` / `D` |
| Propulsor | `[tecla espaciadora]` |
| Disparar | `[Click izquierdo de ratón]` |
| Encogerse (mantener) | `Shift izquierdo` |
| Pausa | `Esc` o `P` |

> El objetivo de cada nivel es **aterrizar en la `LandingPad`**. Si tu nave explota, vuelves al último checkpoint (o al inicio del nivel).

### Recorrido del juego

```mermaid
flowchart LR
    M[Menú principal] --> N1[Nivel 1]
    N1 --> N2[Nivel 2]
    N2 --> N3[Nivel 3]
    N3 --> C[Créditos]
    C --> M
```

---

## ✨ Características

- **3 niveles** con dificultad progresiva y atmósfera propia (iluminación y post-procesado por nivel).
- **Física de nave** con propulsor, rotación, límite de velocidad y disparo láser con *object pooling*.
- **Recursos limitados:** vidas, **munición** y **gasolina**, con barras en el HUD. La plataforma de lanzamiento recarga combustible.
- **Power-ups** recogibles que giran y flotan: vida, munición y gasolina.
- **Obstáculos que se mueven:** rotatorios, que cambian de tamaño y móviles.
- **Enemigos con IA sencilla:**
  - Drones voladores que flotan y **te persiguen** al detectarte.
  - Drones **tiradores** que disparan proyectiles esquivables.
  - No se solapan entre ellos (separación) y **no atraviesan las rocas**.
- **Spawneo de enemigos por zonas** con pools, tintes y escala por grupo.
- **Datos configurables con `ScriptableObject`** (`EnemyData`: vida, daño y puntos).
- **Puntuación** acumulada entre niveles y récord guardado.
- **HUD con Canvas** y diseño propio (vidas, combustible, munición, nivel y puntos).
- **Menú principal, opciones, pausa y créditos** con un estilo visual común (animaciones y efectos en botones).
- **Mezclador de audio** con tres canales: *General*, *Música* y *Efectos*.
- **Guardado de progreso**: máxima puntuación, nivel máximo alcanzado y checkpoint.
- **Créditos desbloqueables:** el botón permanece bloqueado hasta que completas el último nivel.

---

## 🆕 Las dos nuevas funcionalidades

### 1. 🔽 Modo encogimiento
Mantén `Shift` y la nave **reduce su tamaño** (incluida su hitbox) para colarse por pasillos estrechos, pero tiene un coste:

- Recibe **el doble de daño**.
- El **alcance del disparo se reduce a la mitad**, aunque el daño se mantiene.

Al soltar el botón, la nave recupera su tamaño poco a poco. Es una decisión de riesgo y recompensa que se usa en algunos pasillos de los niveles 2 y 3.

### 2. 🚩 Checkpoints persistentes
Al cruzar un checkpoint, la nave reaparece allí si explota. El checkpoint:

- Se **guarda en disco**, así que sobrevive a cerrar el juego.
- Está **ligado a su nivel**: al pasar de nivel no se arrastra el del anterior.
- Se borra al completar el nivel, y **Continuar** retoma el nivel máximo alcanzado.
- Calcula el punto de reaparición **por encima de su collider**, para que la nave no aparezca atrapada.

---

## 📋 Requisitos del proyecto

| Requisito | Estado |
|---|---|
| Título, historia breve y personaje | ✅ |
| Menú principal | ✅ |
| Tres niveles como mínimo | ✅ |
| Cambio de assets | ✅ |
| Obstáculos que se mueven | ✅ |
| Power-ups (vidas, munición, gasolina) | ✅ |
| Configuración: mezclador de volumen (General, Música, Efectos) | ✅ |
| Créditos | ✅ |
| Pausar el juego | ✅ |
| Guardar máxima puntuación, checkpoint y nivel máximo | ✅ |
| Spawneo de enemigos | ✅ |
| Post-procesado e iluminación | ✅ |
| Dos nuevas funcionalidades | ✅ |
| GitHub con README | ✅ |
| Enlace a itch.io | ✅ |
| Canva con gameplay y vídeos | ✅ |

---

## 🛠️ Tecnologías

- **Unity 6** (`6000.6.5f1`) con **Universal Render Pipeline (URP)**
- **Input System** (acciones configurables)
- **Cinemachine** (cámara)
- **TextMeshPro** (interfaz)
- **DOTween** (movimiento de enemigos)
- **Audio Mixer** (volúmenes)
- **C#**

---

## 📂 Estructura del proyecto

```
Assets/
├── Audio/            Música y efectos de sonido
├── EnemyData/        ScriptableObjects de los enemigos
├── Fonts/            Orbitron (TextMeshPro)
├── Material/         Materiales (power-ups, láser...)
├── Prefabs/          Jugador, enemigos, power-ups, balas, pausa
├── Resources/        MainMixer (mezclador de audio)
├── Scenes/           MainMenu, Level1, Level2, Level3, Credits
└── Scripts/          Todo el código del juego
```

### Scripts principales

| Área | Scripts |
|---|---|
| **Jugador** | `PlayerMovement`, `PlayerShooting`, `PlayerHealth`, `PlayerFuel`, `PlayerShrink`, `PlayerRespawn` |
| **Enemigos** | `EnemyData`, `EnemyHealth`, `EnemySpawner`, `FlyingEnemy`, `EnemyShooter`, `EnemyBullet`, `EnemyBulletPool`, `ObjectPool`, `BulletController` |
| **Obstáculos** | `RotatingObstacle`, `ScalingObstacle`, `MovingObstacle` |
| **Progreso y guardado** | `SaveSystem`, `GameSession`, `ScoreManager`, `LevelManager`, `CheckpointManager`, `Checkpoint`, `CollisionManager`, `PowerUp` |
| **Interfaz y audio** | `MainMenu`, `PauseMenu`, `CreditsScreen`, `GameHud`, `UIStyler`, `UIButtonEffects`, `UIPanelAnimator`, `VolumeManager`, `VolumeSettings` |

---

## ▶️ Cómo ejecutarlo

### Jugar online
Entra en **[itch.io](https://lanrra.itch.io/escapeship)** y juega desde el navegador.

### Abrir el proyecto en Unity
1. Clona el repositorio:
   ```bash
   git clone https://github.com/[usuario]/EscapeShip_2.5D.git
   ```
2. Ábrelo con **Unity Hub** usando el editor **6000.6.5f1** (la primera vez tarda en importar, porque la carpeta `Library` no se sube al repositorio).
3. Abre la escena `Assets/Scenes/MainMenu` y pulsa **Play**.

### Generar la versión web
1. `File > Build Profiles > Web` y comprueba el orden de escenas: `MainMenu`, `Level1`, `Level2`, `Level3`, `Credits`.
2. En *Player Settings > Publishing Settings*, pon **Compression Format = Disabled**.
3. Compila, comprime el contenido de la carpeta de salida en un `.zip` (con `index.html` en la raíz) y súbelo a itch.io.

---

## 🙌 Créditos

**Desarrollo:** Lanrra

**Modelos 3D**
- *FREE Low Poly Spaceships* — Lendich
- *Sci-Fi RTS pack* — Small Hearth Studios

**Música:** «Suspense Sci Fi Underscore Music Loop» — Cyberwave, «NGGY Up» — RA

**Efectos de sonido:** Sergio

**Tipografía:** [Orbitron](https://fonts.google.com/specimen/Orbitron) — Matt McInerney (SIL Open Font License)

**Herramientas:** Unity 6, Cinemachine, TextMeshPro, [DOTween](http://dotween.demigiant.com/) — Demigiant

---

## 📄 Licencia

Proyecto educativo realizado para [módulo / centro]. El código es de [Tu nombre]; los assets de terceros mantienen sus licencias originales, indicadas en los créditos.
