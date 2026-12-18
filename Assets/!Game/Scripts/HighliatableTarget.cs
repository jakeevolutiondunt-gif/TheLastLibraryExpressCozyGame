using System.Collections.Generic;
using UnityEngine;

public class HighlightableTarget : MonoBehaviour
{
    [SerializeField] private Color highlightColor = new Color(1f, 0.85f, 0.45f, 1f);
    [SerializeField] private float emissionBoost = 0.35f;

    private struct RendererCache
    {
        public Renderer renderer;
        public Color originalColor;
        public bool hasEmission;
        public Color originalEmission;
    }

    private readonly List<RendererCache> _entries = new List<RendererCache>();
    private bool _isHighlighted;

    private void Awake()
    {
        RefreshRenderers();
    }

    public void RefreshRenderers()
    {
        _entries.Clear();

        Renderer[] found = GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < found.Length; i++)
        {
            Renderer r = found[i];
            if (r == null || r.sharedMaterial == null) continue;

            Material mat = r.material;
            if (mat == null) continue;

            bool hasEm = mat.HasProperty("_EmissionColor");
            Color baseCol = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
            Color emCol = hasEm ? mat.GetColor("_EmissionColor") : Color.black;

            _entries.Add(new RendererCache
            {
                renderer = r,
                originalColor = baseCol,
                hasEmission = hasEm,
                originalEmission = emCol
            });
        }
    }

    public void SetHighlighted(bool active)
    {
        if (_isHighlighted == active) return;
        _isHighlighted = active;

        if (_entries.Count == 0)
        {
            RefreshRenderers();
        }

        for (int i = _entries.Count - 1; i >= 0; i--)
        {
            RendererCache entry = _entries[i];
            if (entry.renderer == null)
            {
                _entries.RemoveAt(i);
                continue;
            }

            Material mat = entry.renderer.material;
            if (mat == null) continue;

            if (active)
            {
                Color blended = Color.Lerp(entry.originalColor, highlightColor, 0.35f);
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", blended);
                }
                else
                {
                    mat.color = blended;
                }

                if (entry.hasEmission && mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", highlightColor * emissionBoost);
                }
            }
            else
            {
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", entry.originalColor);
                }
                else
                {
                    mat.color = entry.originalColor;
                }

                if (entry.hasEmission && mat.HasProperty("_EmissionColor"))
                {
                    mat.SetColor("_EmissionColor", entry.originalEmission);
                }
            }
        }
    }
}