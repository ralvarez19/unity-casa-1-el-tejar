using UnityEngine;

namespace Casa1
{
    /// <summary>
    /// Biblia visual y paleta única de Casa 1 (El Tejar, Ibarra):
    /// Estética arquitectónica contemporánea luminosa — enlucido blanco cálido,
    /// volumen gris microcemento, carpintería aluminio negro y acento terracota.
    /// </summary>
    public static class Casa1Palette
    {
        public static readonly Color StuccoWhite = Hex("#F0ECE4");
        public static readonly Color WarmGreyPB = Hex("#9E958A");
        public static readonly Color WalnutWood = Hex("#6B4229");
        public static readonly Color TerracottaAccent = Hex("#E07A42");
        public static readonly Color CoolSlateShadow = Hex("#5B6B82");
        public static readonly Color HudSurfaceDark = new Color(0.055f, 0.075f, 0.115f, 0.88f);
        public static readonly Color HudSurfaceStrong = new Color(0.043f, 0.063f, 0.098f, 0.95f);
        public static readonly Color HudTextPrimary = Hex("#F8FAFC");
        public static readonly Color HudTextSecondary = Hex("#CBD5E1");
        public static readonly Color SkyDayTint = Hex("#6B8EC2");
        public static readonly Color SkySunsetTint = Hex("#E08B5B");
        public static readonly Color SunWarmDay = Hex("#FFF3DE");
        public static readonly Color InteriorWarmLight = Hex("#FFB86C");

        public static readonly Color MepAguaFria = Hex("#38BDF8");
        public static readonly Color MepAguaCaliente = Hex("#F87171");
        public static readonly Color MepDesague = Hex("#4ADE80");
        public static readonly Color MepElectricidad = Hex("#FACC15");
        public static readonly Color MepDatos = Hex("#22D3EE");

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var c))
            {
                return c;
            }
            return new Color(0.85f, 0.82f, 0.78f, 1f);
        }
    }
}
