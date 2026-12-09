# Three-Wall Projection-Based Augmented Reality System

A reusable Unity-based implementation of a three-wall projection-based augmented reality (PBAR) environment. The system uses off-axis projection and a predefined observer eye position to render a geometrically consistent virtual environment across three physical walls.

- [Three-Wall Projection-Based Augmented Reality System](#three-wall-projection-based-augmented-reality-system)
  - [System Overview](#system-overview)
  - [Interactive Demo](#interactive-demo)
  - [Reference Hardware Configuration](#reference-hardware-configuration)
  - [Compatibility](#compatibility)
  - [Included Scripts](#included-scripts)
    - [`OffAxisProjection.cs`](#offaxisprojectioncs)
      - [Projection Method](#projection-method)
        - [*Plane Coordinate System*](#plane-coordinate-system)
        - [*Viewing-Frustum Boundaries*](#viewing-frustum-boundaries)
        - [*Distance-Based Interpretation*](#distance-based-interpretation)
      - [Three-Camera Setup](#three-camera-setup)
    - [`MultiDisplay.cs`](#multidisplaycs)
    - [`PositionChecker.cs`](#positioncheckercs)
  - [Integration into Other Projects](#integration-into-other-projects)
  - [Limitations](#limitations)


## System Overview

For each projection wall, the system:

1. Reads the wall geometry and observer eye position.
2. Derives an asymmetric viewing frustum.
3. Constructs the corresponding off-axis projection matrix.
4. Assigns the matrix to the wall's Unity camera.
5. Renders the camera output to the assigned projector.

The rendered perspective is geometrically correct from the configured observer position. Each wall functions as a window into the shared virtual environment rather than as an independent view.

## Interactive Demo

Explore the three-wall off-axis projection model in an interactive live demo with adjustable observer position, 3D room & eye views, and live projection matrices.

[**🌐 Live Demo**](https://rwth-e3d.github.io/Projection-based-AR/)

## Reference Hardware Configuration

The reference implementation uses the following laboratory configuration:

| Component | Configuration |
|---|---|
| Projection surfaces | One front wall and two side walls |
| Wall orientation | Side walls at 90° to the front wall |
| Reference wall dimensions | 4.0 m × 2.5 m per wall |
| Rendering cameras | Three Unity cameras, one per wall |
| Observer position | Predefined eye position |

The reference dimensions are not fixed software requirements. Other wall dimensions and observer positions can be accommodated by updating the projection configuration and recalculating the camera matrices. Projector resolution, throw distance, brightness, lens shift, and mounting position depend on the installation.


## Compatibility

<details>

The original implementation was developed using:

- Unity 2020.1.17f1
- C#
- OpenGLCore
- Unity multi-camera and multi-display rendering

Only Unity 2020.1.17f1 has been tested. Newer and older Unity versions may support the same APIs, but compatibility has not been verified and should be validated in the target environment.

The underlying off-axis projection algorithm is independent of Unity 2020.1.17f1. It uses standard vector operations and a custom perspective projection matrix.

However, the implementation is not guaranteed to be independent of the software or hardware environment. Compatibility can depend on:

- Unity version
- Camera and rendering-pipeline behavior
- Graphics API
- Operating system
- Multi-display support
- Projector and display-driver configuration

The core projection script uses standard `UnityEngine` classes, including `Camera`, `Transform`, `Vector3`, and `Matrix4x4`. Other Unity versions may support the same APIs.

</details>

## Included Scripts

| Script | Function |
|---|---|
| `OffAxisProjection.cs` | Calculates and applies an asymmetric projection matrix from three projection-plane corners and an observer position |
| `MultiDisplay.cs` | Activates additional Unity display outputs |
| `PositionChecker.cs` | Logs local and world positions, parent transforms, scales, and renderer bounds for debugging |

The scripts are provided as source files rather than a complete Unity project. Virtual environments, projector hardware, third-party assets, and application-specific interaction logic are not included.

---

### `OffAxisProjection.cs`

<details>

<summary>Required Components</summary>

Attach `OffAxisProjection.cs` to each projection camera. The script requires a `Camera` component on the same GameObject.

Assign the following Transforms in the Unity Inspector:

| Field | Meaning |
|---|---|
| `pa` | Lower-left corner of the projection plane |
| `pb` | Lower-right corner of the projection plane |
| `pc` | Upper-left corner of the projection plane |
| `eye` | Observer eye position |

The corner order is essential because it defines the projection plane's local right, up, and normal directions.

Use separate `pa`, `pb`, and `pc` Transforms for each wall. All three cameras should reference the same `eye` Transform.

</details>

<details>

<summary>Runtime Behavior</summary>

During `Start()`, the script obtains the Camera component.

During each `LateUpdate()`, it:

1. Checks that all required Transforms have been assigned.
2. Moves the camera to `eye.position`.
3. Calculates the projection plane's local coordinate system.
4. Derives the asymmetric viewing-frustum boundaries.
5. Constructs the off-axis projection matrix.
6. Assigns the matrix to `Camera.projectionMatrix`.

If any required Transform is missing, the update is skipped.

The script does **not** configure:

- Camera rotation
- `Camera.targetDisplay`
- Projector arrangement
- Display resolution
- Physical projector alignment

These settings must be configured separately in Unity and in the operating system's display settings.

</details>


#### Projection Method

<details>

<summary>Notation</summary>

The documentation uses descriptive subscripts for the projection-plane corners. These labels correspond to the Unity Inspector fields as follows:

| Diagram label | Unity field | Meaning |
|---|---|---|
| $p_{\mathrm{LL}}$ | `pa` | Lower-left corner of the projection plane |
| $p_{\mathrm{LR}}$ | `pb` | Lower-right corner of the projection plane |
| $p_{\mathrm{UL}}$ | `pc` | Upper-left corner of the projection plane |
| $p_{\mathrm{UR}}$ | — | Upper-right corner; shown for geometric completeness but not used directly by the script |
| $p_e$ | `eye` | Observer eye position |

The corner assignment is essential because $p_{\mathrm{LL}}$, $p_{\mathrm{LR}}$, and $p_{\mathrm{UL}}$ define the projection plane's local right, up, and normal directions.

</details>

##### *Plane Coordinate System*

The vectors from the observer to the three required corners are:

$$
v_{\mathrm{LL}} = p_{\mathrm{LL}} - p_e,
\qquad
v_{\mathrm{LR}} = p_{\mathrm{LR}} - p_e,
\qquad
v_{\mathrm{UL}} = p_{\mathrm{UL}} - p_e.
$$

The unit right and up vectors of the projection plane are:

$$
v_r =
\frac{p_{\mathrm{LR}}-p_{\mathrm{LL}}}
{\left\|p_{\mathrm{LR}}-p_{\mathrm{LL}}\right\|},
\qquad
v_u =
\frac{p_{\mathrm{UL}}-p_{\mathrm{LL}}}
{\left\|p_{\mathrm{UL}}-p_{\mathrm{LL}}\right\|}.
$$

The plane normal is:

$$
v_n = \frac{v_r \times v_u}{\left\|v_r \times v_u\right\|}.
$$

The normal is reversed when necessary so that it points toward the observer.

The perpendicular eye-to-plane distance is:

$$
d = -v_{\mathrm{LL}} \cdot v_n.
$$

The implementation skips the projection update when $d \leq 0.01$.


##### *Viewing-Frustum Boundaries*

Using the camera's near clipping distance $n$, the signed near-plane boundaries are:

$$
l = \frac{v_r \cdot v_{\mathrm{LL}}}{d}n,
\qquad
r = \frac{v_r \cdot v_{\mathrm{LR}}}{d}n,
$$

$$
b = \frac{v_u \cdot v_{\mathrm{LL}}}{d}n,
\qquad
t = \frac{v_u \cdot v_{\mathrm{UL}}}{d}n.
$$

These vector-based equations correspond directly to the implementation in `OffAxisProjection.cs`. Unlike a formulation based only on positive distances, they also preserve the signs of the frustum boundaries.

Together with the camera's far clipping distance $f$, these boundaries define the projection matrix:

$$
P =
\begin{bmatrix}
\dfrac{2n}{r-l} & 0 & \dfrac{r+l}{r-l} & 0 \\
0 & \dfrac{2n}{t-b} & \dfrac{t+b}{t-b} & 0 \\
0 & 0 & -\dfrac{f+n}{f-n} & -\dfrac{2fn}{f-n} \\
0 & 0 & -1 & 0
\end{bmatrix}.
$$

##### *Distance-Based Interpretation*

For a rectangular projection wall whose local right and up directions are orthogonal, let $d_l$, $d_r$, $d_b$, and $d_t$ denote the positive distances from the projected eye position to the left, right, bottom, and top wall edges.

When the projected eye position lies inside the projection wall, the frustum boundaries can also be written as:

$$
l = -\frac{n}{d}d_l,
\qquad
r = \frac{n}{d}d_r,
$$

$$
b = -\frac{n}{d}d_b,
\qquad
t = \frac{n}{d}d_t.
$$

These equations provide the geometric interpretation shown in the following diagram.

![projection](figs/projection.svg)

**Figure 1:** Off-axis projection in the three-wall PBAR environment. (a) Geometry of the off-axis projection with eye position $p_e$; (b) front view of the projection wall with distances $d_l$, $d_r$, $d_b$, $d_t$ from the projected eye position to the wall edges; (c) side view with near clipping distance $n$, eye-to-wall distance $d$, and far clipping distance $f$; (d) panoramic photograph of the projection in the laboratory. Note: The panoramic stitching introduces geometric distortion, causing the photograph to differ from the actual in-room viewing experience.

#### Three-Camera Setup

For a three-wall installation:

1. Create one Unity camera for each wall.
2. Attach `OffAxisProjection.cs` to all three cameras.
3. Create three corner Transforms for each projection plane.
4. Assign the corners in the order `pa`, `pb`, and `pc`.
5. Assign the same observer `eye` Transform to all cameras.
6. Configure each camera's orientation so that its right and up axes align with the wall's $v_r$ and $v_u$ vectors, respectively, and its forward direction points toward the wall, opposite to the observer-facing normal $v_n$.
7. Configure appropriate near and far clipping distances.
8. Assign each camera to the intended display output.
9. Verify that all cameras render the same virtual scene and use the same scene scale.

The script updates camera positions and projection matrices automatically, but it does not configure camera rotations. Each camera's right, up, and forward axes must remain consistent with the corresponding projection plane.


---

### `MultiDisplay.cs`

<details>

`MultiDisplay.cs` activates additional displays through Unity's `Display.displays` API.

In the current implementation:

- Activation runs once using a static guard.
- Display indices 1 through 3 are activated when available.
- The number of connected displays is written to the Unity console.
- Camera-to-display assignments are not handled by this script.

> Display index 0 is normally the primary display. Depending on the hardware configuration, the available indices may include a control monitor as well as the projectors. Multi-display behavior can differ between the Unity Editor, standalone players, operating systems, and graphics APIs.

</details>

### `PositionChecker.cs`

<details>

`PositionChecker.cs` is an optional debugging utility. At startup, it logs:

- GameObject name
- Local position
- World position
- Parent names and transforms
- Parent local and world positions
- Parent lossy scale
- Renderer bounds center and size, when a Renderer is available

It can help identify unexpected parent transforms, scaling, or differences between local and world coordinates when configuring projection-plane corners.

</details>


## Integration into Other Projects

The projection scripts can be reused independently of the original virtual environment.

When integrating them into another Unity project:

1. Add the scripts to the project.
2. Create or import the virtual scene.
3. Configure the projection-plane corners and observer eye position.
4. Set up the cameras and display outputs.
5. Add application-specific interaction and feedback separately.
6. Ensure that other scripts do not overwrite the camera positions or projection matrices after `LateUpdate()`.
7. Repeat the geometric validation for the new installation.

## Limitations

- Perspective correctness is provided only for the configured observer eye position.
- The current implementation does not provide head tracking.
- Camera rotation and display assignment require manual configuration.
