# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.3.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.2.0

None that games must act on beyond these behaviour changes:

- Every load that cannot start or finish answers with `null` and raises `LoadFailed` (unknown kind, no or refused
  source, a throwing handler, a bad library download).
- Asset sources must stay inside the library folder or be https (`AssetUris`); others are refused.
- Placed models are reference counted: when the last object placed with `Instantiate` is destroyed the model is
  freed (`UnloadWhenUnused`, on by default). Set it to `false` to keep the old behaviour.
- Engine dependencies are declared in `package.json`: `3d-unity-core` and `3d-unity-scene`.

## 0.1.0

First release; nothing to migrate.
