using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace SiraLocalizer.HarmonyPatches
{
    /// <summary>
    /// This version of TMP always loads the first face of a font file, so this makes it load the face set in <see cref="kFaceIndices"/> instead.
    /// </summary>
    [HarmonyPatch(typeof(FontEngine), nameof(FontEngine.LoadFontFace), typeof(Font), typeof(int))]
    internal static class FontEngine_LoadFontFace
    {
        internal static readonly Dictionary<Font, int> kFaceIndices = [];

        public static bool Prefix(Font font, int pointSize, ref FontEngineError __result)
        {
            if (font == null || !kFaceIndices.TryGetValue(font, out int faceIndex))
            {
                return true;
            }

            __result = FontEngine.LoadFontFace(font, pointSize, faceIndex);
            return false;
        }
    }
}
