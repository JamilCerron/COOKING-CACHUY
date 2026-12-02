using System.Collections.Generic;
using UnityEngine;

public static class SpritesEnPlato
{
    const string Carpeta = "CookingCachuy/EnPlato/";

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static string NombreArchivo(Ingrediente.TipoIngrediente tipo, Ingrediente.Estado estado)
        => tipo.ToString().ToLowerInvariant() + "_" + estado.ToString().ToLowerInvariant();

    public static Sprite Obtener(Ingrediente ingrediente, Sprite referencia)
    {
        if (ingrediente == null) return null;

        string nombre = NombreArchivo(ingrediente.tipoIngrediente, ingrediente.ObtenerEstado());
        if (cache.TryGetValue(nombre, out Sprite guardado)) return guardado;

        Texture2D tex = Resources.Load<Texture2D>(Carpeta + nombre);
        Sprite sprite = null;
        if (tex != null)
        {
            tex.filterMode = FilterMode.Point;
            float ppu = referencia != null ? referencia.pixelsPerUnit : 26f;
            sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
            sprite.name = nombre + "_enPlato";
        }

        cache[nombre] = sprite;
        return sprite;
    }
}
