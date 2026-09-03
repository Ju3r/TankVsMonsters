using UnityEngine;

public class Colorable : MonoBehaviour
{
    [SerializeField] private Renderer[] _renderers;

    [SerializeField] private Material _redMaterial;
    [SerializeField] private Material _blueMaterial;
    [SerializeField] private Material _yellowMaterial;
    [SerializeField] private Material _greenMaterial;

    public void SetColor(GameColor color)
    {
        Material material = GetMaterial(color);

        foreach (Renderer renderer in _renderers)
            renderer.sharedMaterial = material;
    }

    private Material GetMaterial(GameColor color)
    {
        return color switch
        {
            GameColor.Red => _redMaterial,
            GameColor.Blue => _blueMaterial,
            GameColor.Yellow => _yellowMaterial,
            GameColor.Green => _greenMaterial,
            _ => null
        };
    }
}