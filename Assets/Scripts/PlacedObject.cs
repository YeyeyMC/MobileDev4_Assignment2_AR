using System;
using UnityEngine;

public class PlacedObject : MonoBehaviour
{
    [SerializeField] private Color highlightColor = new(0.2f, 0.2f, 0.2f);
    [SerializeField] private float highlightStrength = 0.5f;

    private Renderer[] renderers;
    private Color[] originalColors;
    private bool isSelected;

    private void Awake()
    {
        CacheRenderers();
    }

    private void CacheRenderers()
    {
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].material.color = isSelected ? Color.Lerp(originalColors[i], highlightColor, highlightStrength) : originalColors[i];
        }
    }

    public void SetMaterial(Material material)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material = material;
            originalColors[i] = material.color;
        }

        if (isSelected)
        {
            SetSelected(true);
        }
    }
}