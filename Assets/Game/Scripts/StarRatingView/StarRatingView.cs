using UnityEngine;
using UnityEngine.UI;

public class StarRatingView : MonoBehaviour
{
    [SerializeField] private Image[] _stars;
    [SerializeField] private Material _filledMaterial;
    [SerializeField] private Material _emptyMaterial;

    public void Set(int filledCount)
    {
        if (_stars == null)
            return;

        int clamped = Mathf.Clamp(filledCount, 0, _stars.Length);

        for (int i = 0; i < _stars.Length; i++)
        {
            if (_stars[i] == null)
                continue;

            _stars[i].material = i < clamped ? _filledMaterial : _emptyMaterial;
        }
    }

    public void Activate()
    {
        gameObject.SetActive(true);
    }
}