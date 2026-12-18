using UnityEngine;

public class BookTitleLabel : MonoBehaviour
{
    [SerializeField] private TextMesh titleTextMesh;

    public void SetTitle(string title)
    {
        EnsureLabel();
        if (titleTextMesh != null)
        {
            titleTextMesh.text = string.IsNullOrWhiteSpace(title) ? "Книга" : title;
        }
    }

    private void Awake()
    {
        EnsureLabel();
    }

    public void EnsureLabel()
    {
        if (titleTextMesh == null)
        {
            titleTextMesh = GetComponentInChildren<TextMesh>(true);
        }

        if (titleTextMesh == null)
        {
            GameObject labelObj = new GameObject("TitleLabel");
            labelObj.transform.SetParent(transform, false);
            labelObj.transform.localPosition = new Vector3(0f, 0f, -0.52f);
            labelObj.transform.localRotation = Quaternion.identity;

            Vector3 parentScale = transform.localScale;
            float sx = Mathf.Approximately(parentScale.x, 0f) ? 1f : parentScale.x;
            float sy = Mathf.Approximately(parentScale.y, 0f) ? 1f : parentScale.y;
            float sz = Mathf.Approximately(parentScale.z, 0f) ? 1f : parentScale.z;
            labelObj.transform.localScale = new Vector3(0.015f / sx, 0.015f / sy, 0.015f / sz);

            titleTextMesh = labelObj.AddComponent<TextMesh>();
            titleTextMesh.alignment = TextAlignment.Center;
            titleTextMesh.anchor = TextAnchor.MiddleCenter;
            titleTextMesh.characterSize = 1f;
            titleTextMesh.fontSize = 64;
            titleTextMesh.color = Color.white;
        }
    }
}