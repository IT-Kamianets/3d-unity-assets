using System.IO;
using ITKamianets.Engine.Assets.Model;
using NUnit.Framework;
using UnityEngine;

namespace ITKamianets.Engine.Assets.Editor.Tests
{
    public class AssetLoadingTests
    {
        static readonly string Folder = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "library"));

        [TestCase("models/tree.glb", true)]
        [TestCase("./models/../models/tree.glb", true)]
        [TestCase("../secret.glb", false)]
        [TestCase("models/../../secret.glb", false)]
        [TestCase("C:/Windows/notepad.exe", false)]
        [TestCase("/etc/passwd", false)]
        [TestCase("file:///etc/passwd", false)]
        [TestCase("http://example.com/tree.glb", false)]
        [TestCase("https://example.com/tree.glb", true)]
        [TestCase("", false)]
        public void Sources_stay_inside_the_library_folder_or_are_https(string uri, bool allowed)
        {
            var resolved = AssetUris.Resolve(Folder, uri, out var refused);
            Assert.AreEqual(allowed, resolved != null, refused);
        }

        [TestCase("https://cdn.example.com/lib/", "models/a.glb", "https://cdn.example.com/lib/models/a.glb")]
        [TestCase("https://cdn.example.com/lib/", "../a.glb", null)]
        [TestCase("jar:file:///data/app/base.apk!/assets/lib/", "a.glb", "jar:file:///data/app/base.apk!/assets/lib/a.glb")]
        [TestCase("jar:file:///data/app/base.apk!/assets/lib/", "x/../../a.glb", null)]
        public void Url_libraries_resolve_inside_their_folder(string baseUri, string uri, string expected)
        {
            Assert.AreEqual(expected, AssetUris.Resolve(baseUri, uri, out _));
        }

        [TestCase(@"C:\games\lib.json", false)]
        [TestCase("jar:file:///x.apk!/assets/lib.json", true)]
        [TestCase("https://example.com/lib.json", true)]
        [TestCase("lib.json", false)]
        public void Platform_paths_are_told_apart_from_files(string path, bool scheme)
        {
            Assert.AreEqual(scheme, AssetUris.HasScheme(path));
        }

        [Test]
        public void A_load_that_cannot_start_always_answers()
        {
            var assets = new EngineAssets();
            var library = new AssetLibraryData { LibraryId = "test" };
            library.Assets.Add(new AssetData { Id = "escape", Kind = AssetKind.Texture, Source = new AssetSourceData { Uri = "../../escape.png", Format = "png" } });
            library.Assets.Add(new AssetData { Id = "nosource", Kind = AssetKind.Audio });
            library.Assets.Add(new AssetData { Id = "weird", Kind = (AssetKind)99 });
            assets.AddLibrary(library, Folder);

            foreach (var id in new[] { "escape", "nosource", "weird", "undefined" })
            {
                var answered = false;
                assets.Load<Object>(id, loaded =>
                {
                    answered = true;
                    Assert.IsNull(loaded);
                });
                Assert.IsTrue(answered, id + " answered with null");
            }
        }

        [Test]
        public void A_definition_that_is_replaced_drops_what_was_loaded_for_it()
        {
            var assets = new EngineAssets();
            var first = new AssetLibraryData { LibraryId = "a" };
            first.Assets.Add(new AssetData { Id = "paint", Kind = AssetKind.Material, Material = new MaterialData() });
            assets.AddLibrary(first, Folder);
            Material loaded = null;
            assets.Load<Material>("paint", material => loaded = material);
            Assert.IsNotNull(loaded);
            Assert.IsTrue(assets.IsLoaded("paint"));

            var second = new AssetLibraryData { LibraryId = "b" };
            second.Assets.Add(new AssetData { Id = "paint", Kind = AssetKind.Material, Material = new MaterialData() });
            assets.AddLibrary(second, Folder);
            Assert.IsFalse(assets.IsLoaded("paint"));
        }
    }
}
