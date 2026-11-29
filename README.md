# Steel Assembly Viewer (B1007)

A Unity viewer for steel assembly B1007: pan, zoom and rotate around an automatic pivot, a tool rail with one tool open at a time, and a Measure tool that places two-point dimensions with corner, edge and surface snapping.

## How to run

- **Unity version:** 2022.3.62f3 LTS (Built-in Render Pipeline)
- **Scene:** `Assets/_Viewer/Scenes/Viewer.unity`
- **Packages:** Unity packages only (Input System, TextMeshPro); see `Packages/manifest.json`. No third-party assets or libraries.

1. Clone the repository and open the folder in Unity Hub with Unity 2022.3 LTS.
2. Open `Viewer.unity` and press Play.
3. A 4:3 Game view matches the designs (2162 × 1620); other aspect ratios work, with panels anchored to their corners.

### Controls

| Input | Action |
| --- | --- |
| Left-drag | Rotate or pan, depending on the Move / Rotate tab |
| Right-drag | Always rotate |
| Middle-drag | Always pan |
| Scroll | Zoom toward the point under the cursor |
| Reset (header) | Return the model and camera to the starting view |
| Measure → press, drag, release on the model | Place a point; two points make a measurement |
| Esc | Cancel an unfinished measurement |

With Measure open, a press that lands on the model (or snaps to it) places a point; a press on empty space navigates.

## How the code is organised

All code is in `Assets/_Viewer/Scripts` (one assembly, `Viewer`), one folder per area:

```
ViewerBootstrap.cs        Composition root: creates every service and wires it to the scene
Input/                    PointerRouter, IPointerHandler, generated ViewerControls
Navigation/               NavigationController, CameraRig, ModelRotator, PivotSolver
Tools/                    ToolController, ITool, ToolId, PlaceholderTool
Measure/                  MeasureTool, Measurement, MeasurementStore
Measure/Snapping/         Snapper, MeshFeatureExtractor, ModelFeatures, SnapResult
UI/Widgets/               UiTheme (ScriptableObject), IconButton
UI/Views/                 HeaderView, ToolRailView, BottomBarView, MeasurePanelView, PlaceholderPanelView
UI/Overlay/               MeasurementOverlay, MeasurementGraphic, PivotMarkerView, SnapCursorView
```

**Design rules:**

- **One composition root.** `ViewerBootstrap.Awake` builds everything and passes dependencies in explicitly. No singletons or scene searches.
- **Logic is plain C#** wherever Unity doesn't need a component (`NavigationController`, `ToolController`, all tools, `PivotSolver`, `Snapper`, `MeshFeatureExtractor`). MonoBehaviours are used only for the camera, the model transform, input polling and views.
- **Dependencies point one way.** Views call controller methods and subscribe to controller events (`ModeChanged`, `ToolChanged`, `RotatingChanged`); controllers never reference a view.
- **One owner per press.** `PointerRouter` gives each press to the UI first, then to the active tool, then to navigation. The owner keeps the drag until release. This keeps the model still while a measurement point is placed and lets navigation work while Measure is open.
- **One tool open at a time** is enforced in a single place, `ToolController.Open`: it closes the current tool (which cancels its unfinished state) before opening the next. Camber, Visuals and Capture are one `PlaceholderTool` class configured three times.
- **Measurements live outside the tool.** `MeasurementStore` keeps finished measurements in model-local space, so they survive the tool closing and stay attached to the model through any rotation. `MeasurementOverlay` projects them to screen every frame.

## Automatic pivot

**Approach.** The pivot is a plain world-space point used with `Transform.RotateAround`; the camera never rotates. Because assigning a new pivot touches no transform, the model cannot jump on screen when the pivot changes.

1. The pivot always lies on the ray through the centre of the screen; only its depth varies. Rotating around a point keeps that point fixed on screen, so the part being looked at stays in view.
2. Depth comes from, in order: the centre ray's hit on the model; the nearest hit of 8 rays in a small ring around the centre; the previous pivot's depth.
3. It is recomputed at the start of a rotation only if the view was panned or zoomed since the last one. At start (and after Reset) the camera is centred on the model's bounds, so the first rotation turns around the model's centre.
4. A marker shows the pivot while rotating.

**Where it gives a poor result:**

- The centre ray passes through a gap in the assembly and hits a far part, so a nearer part swings more than expected.
- The centre ray grazes a thin flange or plate edge.
- In a side-on view the beam is a narrow band; after a small pan the centre ray and ring can miss, and the previous depth is used.
- With the model panned completely away from the centre, the fallback depth makes the model orbit around empty space.

## Snapping

**Approach.** Features are extracted once at startup from the mesh, then searched in screen space every frame.

At startup, for each part (`MeshFeatureExtractor`):

1. **Weld** vertices by position (0.1 mm). The imported mesh duplicates vertices at hard edges, so triangle indices alone don't show which faces share an edge.
2. **Sharp edges:** an edge whose two faces differ by more than **30°**, or that is open or shared by more than two faces. On this model, curved facets (holes, root fillets, bolt shanks) bend 10–20° and real edges about 90°.
3. **Corners:** a vertex with 3 or more sharp edges, or 2 that turn by more than **20°**, which keeps round hole rims out.
4. Everything is stored in ModelRoot space, so it stays valid through any rotation.

Every frame while Measure is open (`Snapper`):

1. A visible **corner** within 14 px of the cursor (scaled with screen height); otherwise
2. the closest point on a visible **edge** within 14 px; otherwise
3. the **surface** under the cursor.

Candidates are checked for occlusion with a raycast from the camera (2 mm tolerance), and features more than 5 cm behind the surface under the cursor are ignored. Snapping also works just outside the model's outline, where outer corners are aimed at. The cursor shows a corner, edge or surface glyph.

**Where it gives a poor result:**

- Curved features have facets under 30°, so they snap as surface rather than edge (the sharp rim of a hole still snaps as an edge).
- In dense areas such as bolt groups, several candidates fall within 14 px; the nearest on screen wins, which may not be the intended one.
- The front and back corners of a 12.7 mm plate land on almost the same pixel; the occlusion check picks the visible one, which depends on its tolerance.
- With Measure open, a press within 14 px of the model's outline snaps and places a point instead of navigating.

**Note on design 07:** its 6830 mm appears to be two hand-placed points on the end plates. Snapping to the nearby corners gives 6919 mm (upper) and 6709 mm (lower).

## Decisions and departures from the designs

- Controls the brief doesn't name are shown disabled, including 90° Y / 90° X / 180° Z, Hide All and Undo. `ModelRotator.RotateBy` already exists, so enabling the rotate buttons is one line each.
- Measurement endpoints are smaller than in the designs, and the label background is less transparent so the line is softened under the reading. Both for readability over the model.
- Text uses TextMeshPro's default LiberationSans: the designs appear to use Inter, which would be a third-party asset.
- Icons were drawn as SVG to match the designs' style, since third-party icon sets aren't allowed.
- Reset returns the view to the start; it does not remove measurements.

## Unfinished and next steps

- **View presets (optional):** not implemented; the preset button is shown disabled. The plan is to animate `ModelRotator` to each preset rotation around the model centre and reset the pivot.
- **Undo and Hide All:** disabled per the brief. Undo would cancel an unfinished measurement first, then remove the last finished one.
- **Orthographic view for measuring:** perspective makes dimensions hard to judge in Top/Side views. It would need pan scaled by `orthographicSize`, zoom that changes `orthographicSize` anchored to the cursor, and occlusion rays parallel to the view direction. `PivotSolver` and the overlay already handle both projections.
- **Decoupling:** `PointerRouter` references `NavigationController` directly; a small `INavigationInput` interface would remove that.
- **Tests:** there are no automated tests yet. The first would be an EditMode test for `MeshFeatureExtractor` on Unity's built-in cube (24 split vertices must give exactly 8 corners and 12 sharp edges), then `PivotSolver` and `Snapper` on a small test scene.
- **Larger models:** bake features at import time and add a spatial grid so the per-frame search only checks nearby edges.

## AI tools used

- **Claude (Anthropic):** analysis of the brief, designs and model (control inventory, colours, units and orientation, the mesh's edge angles); architecture and planning; drafting scripts, which I reviewed, integrated, tested in the editor and adjusted; debugging from my test results; generating the UI icons as SVG, traced from the supplied designs.
