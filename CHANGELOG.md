# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## Unreleased

Fixes from the November 2026 code review:

- Every load that cannot start or finish answers with null and `LoadFailed` (unknown kind, no or refused source, a throwing handler, a bad library download).
- Asset sources must stay inside the library folder or be https (`AssetUris`). Redefining an id drops what was loaded for it.
- `LoadLibrary` sends URLs and `jar:` paths to `LoadLibraryFromUrl`; glTFast is detected from version 5.0.0.

## [Unreleased]

### Added

- Initial Unity package structure (`Runtime`, `Editor`, `Tests` assemblies).
- C# model of 3d-asset-schema v1, `AssetJson`.
- `EngineAssets`: libraries, `AssetCatalog`, loading models (glTFast, optional), materials, textures, sounds; placeholders, missing-asset stand-in, caching, unloading; `ISceneAssetResolver` for 3d-unity-scene.

### Fixed

- The hidden loader object no longer survives the end of Play mode in the Editor (was `HideAndDontSave`, piling up one per session).
