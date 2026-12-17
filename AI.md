# AI.md: 3d-unity-assets (for coding agents)

`com.itkamianets.3d-unity-assets` is the asset layer of the IT-Kamianets 3D Engine: it loads `3d-asset-schema` assets
by id in Unity (GLB models through glTFast, materials, textures, sounds, Unity prefabs from a catalog), with
placeholders while loading, a missing-asset stand-in, caching and unloading. It is the `ISceneAssetResolver` of
`3d-unity-scene`. Namespace `ITKamianets.Engine.Assets` (model types in `ITKamianets.Engine.Assets.Model`), assemblies
`ITKamianets.Engine.Assets` (references `ITKamianets.Engine.Core`, `ITKamianets.Engine.Scene`, `glTFast`, uses
Newtonsoft.Json), `ITKamianets.Engine.Assets.Editor` (empty so far) and the two test assemblies. Depends on
`com.itkamianets.3d-unity-core` and `com.itkamianets.3d-unity-scene`. Unity 6000.6. Version in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/EngineAssets.cs` | `EngineAssets : ISceneAssetResolver`: static `Default`; `MaterialShader`, `UnloadWhenUnused`, event `LoadFailed(id, reason)`, `ReferenceCount(id)`; `AddLibrary(library, baseUri)`, `LoadLibrary(path)`, `LoadLibraryFromUrl(url, done)`, `AddCatalog(catalog)`, `TryGetDefinition`, `IsLoaded`; `Load<T>(id, done)`, `Instantiate(id, parent, ready = null)`, `Unload(id)`, `UnloadAll()`. |
| `Runtime/AssetCatalog.cs` | `AssetCatalog : ScriptableObject`: `Entries` (id and Unity object: prefab, material, texture, AudioClip), `TryGet`. A catalog entry wins over the library file for the same id. |
| `Runtime/AssetUris.cs` | static `AssetUris`: `HasScheme`, `CheckDefinition(AssetData)`, `Resolve(baseUri, uri, out refused)`: keeps sources inside the library folder or https. |
| `Runtime/Model/AssetModel.cs` | C# model of 3d-asset-schema v1: `AssetLibraryData` (`CurrentSchemaVersion`), `AssetKind`, `AssetData` (with `Extra` for unknown fields), `AssetSourceData`, `MaterialData`, `PlaceholderData`, `ColorData`, static `AssetJson.Deserialize/Serialize`. |
| `Tests/Editor`, `Tests/Runtime` | NUnit tests (Unity Test Framework). |

## Usage rules

- Scenes and objects reference asset ids, never Unity objects: ask `EngineAssets` for the id. Order per id: catalog
  entry, then the library file, then (models) the placeholder, then a magenta stand-in with a warning.
- Load a library first (`LoadLibrary` for a path, `LoadLibraryFromUrl` for a URL or `jar:` path), then `Load<T>` or
  `Instantiate`. `Instantiate` returns at once with the placeholder and swaps in the model when it has loaded.
- Pass `EngineAssets.Default` as `SceneLoadOptions.AssetResolver` to `3d-unity-scene`.
- React to `LoadFailed`: every load that cannot finish answers null (or the placeholder) and raises it.
- Sources must stay inside the library folder or be https (`AssetUris`); never widen that.
- Keep game specifics out of this package. It depends on `3d-unity-core` and `3d-unity-scene` only among our
  packages. glTFast (`com.unity.cloud.gltfast`, 5.0.0 or newer) is optional and not in `package.json`.

## Traps

- Without glTFast (`GLTFAST_PRESENT` not defined) models fall back to their placeholders with a warning.
- Placed models are reference counted: when the last object from `Instantiate` is destroyed the model is freed
  (`UnloadWhenUnused`). Assets from `Load<T>` stay until `Unload`.
- Redefining an id (`AddLibrary` again) drops what was loaded for it.
- Library fields this version does not know are kept in `Extra` and written back; a missing or newer-major
  `schemaVersion` is logged.
- `MaterialShader` defaults to URP Lit: set it if builds strip that shader.
- The hidden loader object must not outlive Play mode in the Editor.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or write it by hand and check with `node .release/check-package.mjs`. Never
  rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
