using UnityEngine;

public class TableBookPickup : MonoBehaviour
{
    public BookData BookData { get; private set; }
    private OrderSystem _orderSystem;

    public void Initialize(BookData bookData, OrderSystem orderSystem)
    {
        BookData = bookData;
        _orderSystem = orderSystem;
    }

    public BookData TakeFromTable()
    {
        if (BookData == null) return null;

        BookData taken = BookData;
        if (_orderSystem != null)
        {
            _orderSystem.ClearTableBookReference(gameObject);
        }

        Destroy(gameObject);
        return taken;
    }
}