using System;
using System.IO;
using ITKamianets.Engine.Assets.Model;

namespace ITKamianets.Engine.Assets
{
    /// <summary>
    /// Where an asset's file may come from. Library files can come from anywhere (a download, a mod folder), so their
    /// source paths are not trusted: a relative path must stay inside the library's folder or URL, and an absolute
    /// one must be https. Local absolute paths, <c>file://</c>, <c>http://</c> and <c>../</c> escapes are refused.
    /// </summary>
    public static class AssetUris
    {
        /// <summary>True for <c>scheme://…</c> and <c>jar:file://…</c>, not for a Windows drive such as <c>C:\</c>.</summary>
        public static bool HasScheme(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            var colon = text.IndexOf(':');
            return colon > 1 && text.IndexOf("://", StringComparison.Ordinal) >= colon;
        }

        /// <summary>Why a definition cannot be used, or null when it is fine.</summary>
        public static string CheckDefinition(AssetData asset)
        {
            if (asset == null) return "it is empty";
            if (!Enum.IsDefined(typeof(AssetKind), asset.Kind)) return $"unknown kind '{asset.Kind}'";
            if ((asset.Kind == AssetKind.Texture || asset.Kind == AssetKind.Audio) && (asset.Source == null || string.IsNullOrEmpty(asset.Source.Uri)))
                return "a texture or sound needs a source file";
            if (asset.Source != null && string.IsNullOrEmpty(asset.Source.Uri)) return "its source has no uri";
            return null;
        }

        /// <summary>
        /// The full location of <paramref name="uri"/> from a library at <paramref name="baseUri"/> (a folder or a URL),
        /// or null with the reason in <paramref name="refused"/>.
        /// </summary>
        public static string Resolve(string baseUri, string uri, out string refused)
        {
            refused = null;
            if (string.IsNullOrWhiteSpace(uri))
            {
                refused = "empty";
                return null;
            }

            uri = uri.Trim();
            if (HasScheme(uri) || uri.StartsWith("//", StringComparison.Ordinal))
            {
                if (Uri.TryCreate(uri, UriKind.Absolute, out var absolute) && absolute.Scheme == Uri.UriSchemeHttps) return absolute.AbsoluteUri;
                refused = "only https addresses are allowed";
                return null;
            }

            if (Path.IsPathRooted(uri) || uri.IndexOf(':') >= 0)
            {
                refused = "absolute paths are not allowed";
                return null;
            }

            if (string.IsNullOrEmpty(baseUri))
            {
                refused = "a relative path needs the library's folder";
                return null;
            }

            if (HasScheme(baseUri))
            {
                // A URL library (https, or a platform path such as jar:file:// on Android).
                var folder = baseUri.EndsWith("/", StringComparison.Ordinal) ? baseUri : baseUri + "/";
                var combined = CombineUrlPath(folder, uri.Replace('\\', '/'));
                if (combined == null)
                {
                    refused = "the path leaves the library's folder";
                    return null;
                }
                return combined;
            }

            var root = Path.GetFullPath(baseUri);
            var full = Path.GetFullPath(Path.Combine(root, uri));
            var rootWithSlash = root.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) ? root : root + Path.DirectorySeparatorChar;
            if (!full.StartsWith(rootWithSlash, StringComparison.OrdinalIgnoreCase))
            {
                refused = "the path leaves the library's folder";
                return null;
            }

            return new Uri(full).AbsoluteUri;
        }

        // Appends a relative path to a URL folder, resolving "." and "..", and refusing to climb above the folder.
        private static string CombineUrlPath(string folder, string relative)
        {
            var query = relative.IndexOfAny(new[] { '?', '#' });
            var path = query >= 0 ? relative.Substring(0, query) : relative;
            var tail = query >= 0 ? relative.Substring(query) : "";
            var parts = path.Split('/');
            var kept = new System.Collections.Generic.List<string>();
            foreach (var part in parts)
            {
                if (part.Length == 0 || part == ".") continue;
                if (part == "..")
                {
                    if (kept.Count == 0) return null;
                    kept.RemoveAt(kept.Count - 1);
                    continue;
                }
                kept.Add(Uri.EscapeDataString(Uri.UnescapeDataString(part)));
            }
            if (kept.Count == 0) return null;
            return folder + string.Join("/", kept) + tail;
        }
    }
}
