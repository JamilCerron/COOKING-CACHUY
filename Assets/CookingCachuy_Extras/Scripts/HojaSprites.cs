using System.Collections.Generic;
using UnityEngine;

/// Corta un sprite sheet horizontal (frames del mismo ancho, uno al lado del otro) en sprites.
/// Así no hace falta cortarlo a mano en el Sprite Editor.
public static class HojaSprites
{
    static readonly Dictionary<string, Sprite[]> cache = new Dictionary<string, Sprite[]>();

    /// Carga Resources/<ruta> y lo corta en 'frames' partes. Si frames = 0, usa frames cuadrados.
    public static Sprite[] Cargar(string ruta, int frames = 0, float ppu = 100f)
    {
        string clave = ruta + "|" + frames;
        if (cache.TryGetValue(clave, out var s) && s != null && s.Length > 0 && s[0] != null) return s;
        var tex = Resources.Load<Texture2D>(ruta);
        if (tex == null) return new Sprite[0];
        return cache[clave] = Cortar(tex, frames, ppu);
    }

    public static Sprite[] Cortar(Texture2D tex, int frames = 0, float ppu = 100f)
    {
        if (tex == null) return new Sprite[0];
        tex.filterMode = FilterMode.Point;
        if (frames <= 0) frames = Mathf.Max(1, tex.width / tex.height);
        int w = tex.width / frames;
        var r = new Sprite[frames];
        for (int i = 0; i < frames; i++)
        {
            r[i] = Sprite.Create(tex, new Rect(i * w, 0, w, tex.height), new Vector2(0.5f, 0.5f), ppu);
            r[i].name = tex.name + "_" + i;
        }
        return r;
    }
}
