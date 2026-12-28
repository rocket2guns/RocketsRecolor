using System;
using UnityEngine;

namespace RecolorClothing
{
    /// <summary>Strings for values redrawn every frame, rebuilt only when the value changes.</summary>
    public static class ColorText
    {
        private static readonly string[] ByteText = new string[256];

        private static string _hex;
        private static uint _hexKey = uint.MaxValue;
        private static string _hashHex;
        private static uint _hashHexKey = uint.MaxValue;

        public static uint Rgb(Color32 color) => ((uint)color.r << 16) | ((uint)color.g << 8) | color.b;

        public static string Hex(Color32 color)
        {
            var key = Rgb(color);
            if (_hex != null && _hexKey == key) return _hex;
            _hexKey = key;
            return _hex = Build(key, false);
        }

        public static string HashHex(Color32 color)
        {
            var key = Rgb(color);
            if (_hashHex != null && _hashHexKey == key) return _hashHex;
            _hashHexKey = key;
            return _hashHex = Build(key, true);
        }

        public static string Byte(int value)
        {
            if ((uint)value >= ByteText.Length) return value.ToString();
            return ByteText[value] ??= value.ToString();
        }

        private static string Build(uint rgb, bool hash)
        {
            var sb = new SpanBuilder(stackalloc char[16]);
            if (hash) sb.Append('#');
            sb.Append(rgb, "X6");
            return sb.ToString();
        }
    }
}
