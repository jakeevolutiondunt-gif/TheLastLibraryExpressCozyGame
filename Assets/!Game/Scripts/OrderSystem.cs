using System.Collections.Generic;
using UnityEngine;

public class OrderSystem : MonoBehaviour
{
    [Header("Каталог книг и стол")]
    [SerializeField] private List<BookData> bookCatalog = new List<BookData>();
    [SerializeField] private Transform tableSpawnPoint;
    [SerializeField] private CozyHudUI hudUI;
    [SerializeField] private CozyAudioManager audioManager;

    public BookData ActiveOrder { get; private set; }
    public bool HasActiveOrder => ActiveOrder != null;

    private GameObject _currentTableBookObj;

    private void Awake()
    {
        if (hudUI == null) hudUI = FindAnyObjectByType<CozyHudUI>();
        if (audioManager == null) audioManager = FindAnyObjectByType<CozyAudioManager>();
    }

    private void Start()
    {
        SpawnNewBookOnTable();
        if (hudUI != null)
        {
            hudUI.SetOrderText(ActiveOrder);
        }
    }

    public void AcceptOrder()
    {
        if (HasActiveOrder || bookCatalog.Count == 0) return;

        ActiveOrder = bookCatalog[Random.Range(0, bookCatalog.Count)];
        if (audioManager != null)
        {
            audioManager.PlayOrderAccept();
        }

        if (hudUI != null)
        {
            hudUI.SetOrderText(ActiveOrder);
            hudUI.SetStatusMessage($"Принят заказ: «{ActiveOrder.bookTitle}»");
        }
    }

    public void CompleteDelivery(BookData deliveredBook)
    {
        if (deliveredBook == null) return;

        if (audioManager != null)
        {
            audioManager.PlayTubeDeliver();
        }

        if (hudUI != null)
        {
            if (HasActiveOrder && deliveredBook == ActiveOrder)
            {
                hudUI.SetStatusMessage($"«{deliveredBook.bookTitle}» улетела по трубе — пассажир будет рад.");
            }
            else
            {
                hudUI.SetStatusMessage($"«{deliveredBook.bookTitle}» улетела по трубе.");
            }
        }

        ActiveOrder = null;
        if (hudUI != null)
        {
            hudUI.SetOrderText(null);
        }

        SpawnNewBookOnTable();
    }

    public void ClearTableBookReference(GameObject obj)
    {
        if (_currentTableBookObj == obj)
        {
            _currentTableBookObj = null;
        }
    }

    public void SpawnNewBookOnTable()
    {
        if (bookCatalog.Count == 0 || tableSpawnPoint == null) return;

        if (_currentTableBookObj != null)
        {
            Destroy(_currentTableBookObj);
            _currentTableBookObj = null;
        }

        BookData randomBook = bookCatalog[Random.Range(0, bookCatalog.Count)];
        if (randomBook != null && randomBook.bookVisualPrefab != null)
        {
            _currentTableBookObj = Instantiate(randomBook.bookVisualPrefab, tableSpawnPoint);
            _currentTableBookObj.transform.localPosition = Vector3.zero;
            _currentTableBookObj.transform.localRotation = Quaternion.identity;

            if (_currentTableBookObj.GetComponent<Collider>() == null)
            {
                _currentTableBookObj.AddComponent<BoxCollider>();
            }

            TableBookPickup pickup = _currentTableBookObj.GetComponent<TableBookPickup>();
            if (pickup == null)
            {
                pickup = _currentTableBookObj.AddComponent<TableBookPickup>();
            }
            pickup.Initialize(randomBook, this);

            BookTitleLabel label = _currentTableBookObj.GetComponent<BookTitleLabel>();
            if (label != null) label.SetTitle(randomBook.bookTitle);
        }
    }
}
