using UnityEngine;

[RequireComponent(typeof(HighlightableTarget))]
public class BookSlot : MonoBehaviour
{
    [SerializeField] private Transform bookAnchor;
    [SerializeField] private BookData startingBook;
    [SerializeField] private GameObject emptySlotGhost;

    public BookData CurrentBook { get; private set; }
    public bool HasBook => CurrentBook != null;

    private GameObject _spawnedVisual;
    private HighlightableTarget _highlight;

    private void Awake()
    {
        _highlight = GetComponent<HighlightableTarget>();
        if (emptySlotGhost != null) emptySlotGhost.SetActive(false);
    }

    private void Start()
    {
        if (startingBook != null)
        {
            PlaceBook(startingBook);
        }
        UpdateGhostVisibility(false);
    }

    public void SetLookTarget(bool looking, bool playerHoldingBook)
    {
        bool canInteract = (!HasBook && playerHoldingBook) || (HasBook && !playerHoldingBook);
        _highlight.SetHighlighted(looking && canInteract);
        UpdateGhostVisibility(looking && !HasBook && playerHoldingBook);
    }

    private void UpdateGhostVisibility(bool show)
    {
        if (emptySlotGhost != null)
        {
            emptySlotGhost.SetActive(show);
        }
    }

    public BookData TakeBook()
    {
        if (!HasBook) return null;

        BookData taken = CurrentBook;
        CurrentBook = null;

        if (_spawnedVisual != null)
        {
            Destroy(_spawnedVisual);
            _spawnedVisual = null;
        }

        _highlight.RefreshRenderers();
        return taken;
    }

    public bool PlaceBook(BookData book)
    {
        if (HasBook || book == null) return false;

        CurrentBook = book;

        if (book.bookVisualPrefab != null)
        {
            Transform parent = bookAnchor != null ? bookAnchor : transform;
            _spawnedVisual = Instantiate(book.bookVisualPrefab, parent);
            _spawnedVisual.transform.localPosition = Vector3.zero;
            _spawnedVisual.transform.localRotation = Quaternion.identity;

            BookTitleLabel label = _spawnedVisual.GetComponent<BookTitleLabel>();
            if (label != null) label.SetTitle(book.bookTitle);
        }

        UpdateGhostVisibility(false);
        _highlight.RefreshRenderers();
        return true;
    }
}