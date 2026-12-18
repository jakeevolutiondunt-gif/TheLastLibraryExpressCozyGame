using UnityEngine;

[CreateAssetMenu(fileName = "NewBook", menuName = "NightExpress/Book Data")]
public class BookData : ScriptableObject
{
    public string bookId;
    public string bookTitle;
    public string cozyNote;
    public GameObject bookVisualPrefab;
}