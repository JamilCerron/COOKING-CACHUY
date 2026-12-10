using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FocoTutorial : MaskableGraphic
{
    private readonly List<Rect> huecos = new List<Rect>();
    private readonly List<float> xs = new List<float>();
    private readonly List<float> ys = new List<float>();

    public void Definir(List<Rect> nuevos)
    {
        bool igual = nuevos.Count == huecos.Count;
        for (int i = 0; igual && i < nuevos.Count; i++)
            igual = nuevos[i] == huecos[i];
        if (igual)
            return;
        huecos.Clear();
        huecos.AddRange(nuevos);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = rectTransform.rect;

        xs.Clear();
        ys.Clear();
        xs.Add(r.xMin);
        xs.Add(r.xMax);
        ys.Add(r.yMin);
        ys.Add(r.yMax);
        foreach (Rect h in huecos)
        {
            xs.Add(Mathf.Clamp(h.xMin, r.xMin, r.xMax));
            xs.Add(Mathf.Clamp(h.xMax, r.xMin, r.xMax));
            ys.Add(Mathf.Clamp(h.yMin, r.yMin, r.yMax));
            ys.Add(Mathf.Clamp(h.yMax, r.yMin, r.yMax));
        }
        xs.Sort();
        ys.Sort();

        Color32 c = color;
        for (int i = 0; i < xs.Count - 1; i++)
        {
            float x0 = xs[i], x1 = xs[i + 1];
            if (x1 - x0 < 0.01f)
                continue;
            for (int j = 0; j < ys.Count - 1; j++)
            {
                float y0 = ys[j], y1 = ys[j + 1];
                if (y1 - y0 < 0.01f)
                    continue;
                Vector2 centro = new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f);
                bool dentro = false;
                foreach (Rect h in huecos)
                {
                    if (h.Contains(centro))
                    {
                        dentro = true;
                        break;
                    }
                }
                if (dentro)
                    continue;

                int baseIndice = vh.currentVertCount;
                vh.AddVert(new Vector3(x0, y0), c, Vector2.zero);
                vh.AddVert(new Vector3(x0, y1), c, Vector2.zero);
                vh.AddVert(new Vector3(x1, y1), c, Vector2.zero);
                vh.AddVert(new Vector3(x1, y0), c, Vector2.zero);
                vh.AddTriangle(baseIndice, baseIndice + 1, baseIndice + 2);
                vh.AddTriangle(baseIndice + 2, baseIndice + 3, baseIndice);
            }
        }
    }
}
