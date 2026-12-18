using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    [Header("Перемещение")]
    [SerializeField] private float moveSpeed = 4.2f;
    [SerializeField] private float minX = -4.2f;
    [SerializeField] private float maxX = 4.2f;
    [SerializeField] private float minZ = -0.35f;
    [SerializeField] private float maxZ = 1.4f;

    [Header("Камера и обзор 360°")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float lookSensitivity = 0.16f;
    [SerializeField] private float interactRange = 4.5f;

    [Header("Руки и системы")]
    [SerializeField] private Transform handAnchor;
    [SerializeField] private OrderSystem orderSystem;
    [SerializeField] private CozyHudUI hudUI;
    [SerializeField] private CozyAudioManager audioManager;

    public BookData HeldBook { get; private set; }

    private GameObject _heldBookVisual;
    private float _yaw;
    private float _pitch;

    private BookSlot _currentLookSlot;
    private TableBookPickup _currentLookTableBook;
    private HighlightableTarget _currentLookHighlight;
    private Collider _currentLookCollider;

    private void Awake()
    {
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null) playerCamera = Camera.main;
        if (hudUI == null) hudUI = FindAnyObjectByType<CozyHudUI>();
        if (audioManager == null) audioManager = FindAnyObjectByType<CozyAudioManager>();

        _yaw = transform.eulerAngles.y;
        _pitch = 0f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleCursorToggle();
        HandleLook360();
        HandleMovement();
        UpdateLookTarget();
        HandleInteractKey();
    }

    private void HandleCursorToggle()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
#else
        if (Input.GetKeyDown(KeyCode.Escape))
#endif
        {
            bool unlock = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = unlock;
        }
    }

    private void HandleLook360()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        float mouseX = 0f;
        float mouseY = 0f;

#if ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        if (mouse != null)
        {
            Vector2 delta = mouse.delta.ReadValue();
            mouseX = delta.x * lookSensitivity;
            mouseY = delta.y * lookSensitivity;
        }
#else
        mouseX = Input.GetAxis("Mouse X") * lookSensitivity * 10f;
        mouseY = Input.GetAxis("Mouse Y") * lookSensitivity * 10f;
#endif

        _yaw += mouseX;
        _pitch = Mathf.Clamp(_pitch - mouseY, -80f, 80f);

        transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }

    private void HandleMovement()
    {
        float moveX = 0f;
        float moveZ = 0f;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveZ += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveZ -= 1f;
        }
#else
        moveX = Input.GetAxisRaw("Horizontal");
        moveZ = Input.GetAxisRaw("Vertical");
#endif

        Vector3 inputDir = new Vector3(moveX, 0f, moveZ);
        if (inputDir.sqrMagnitude < 0.001f) return;

        inputDir.Normalize();
        Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 right = new Vector3(transform.right.x, 0f, transform.right.z).normalized;
        Vector3 worldMove = (right * inputDir.x + forward * inputDir.z) * (moveSpeed * Time.deltaTime);

        Vector3 nextPos = transform.position + worldMove;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
        nextPos.z = Mathf.Clamp(nextPos.z, minZ, maxZ);
        transform.position = nextPos;
    }

    private void UpdateLookTarget()
    {
        BookSlot hitSlot = null;
        TableBookPickup hitTableBook = null;
        HighlightableTarget hitHighlight = null;
        Collider hitCollider = null;

        if (playerCamera != null)
        {
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
            {
                hitCollider = hit.collider;
                hitTableBook = hit.collider.GetComponentInParent<TableBookPickup>();
                hitSlot = hit.collider.GetComponentInParent<BookSlot>();
                hitHighlight = hit.collider.GetComponentInParent<HighlightableTarget>();
            }
        }

        if (_currentLookSlot != null && _currentLookSlot != hitSlot)
        {
            _currentLookSlot.SetLookTarget(false, HeldBook != null);
        }

        if (_currentLookHighlight != null && _currentLookHighlight != hitHighlight)
        {
            _currentLookHighlight.SetHighlighted(false);
        }

        _currentLookSlot = hitSlot;
        _currentLookTableBook = hitTableBook;
        _currentLookHighlight = hitHighlight;
        _currentLookCollider = hitCollider;

        bool holding = HeldBook != null;
        string prompt = string.Empty;

        if (_currentLookTableBook != null)
        {
            bool canTake = !holding && _currentLookTableBook.BookData != null;
            if (canTake)
            {
                prompt = $"[E] Взять со стола «{_currentLookTableBook.BookData.bookTitle}»";
            }
            else if (holding)
            {
                prompt = "Руки заняты — сначала положите книгу на полку или отправьте в трубу";
            }
        }
        else if (_currentLookSlot != null)
        {
            _currentLookSlot.SetLookTarget(true, holding);
            if (!holding && _currentLookSlot.HasBook)
            {
                prompt = $"[E] Взять «{_currentLookSlot.CurrentBook.bookTitle}»";
            }
            else if (holding && !_currentLookSlot.HasBook)
            {
                prompt = $"[E] Положить «{HeldBook.bookTitle}» на полку";
            }
        }
        else if (_currentLookCollider != null)
        {
            if (_currentLookCollider.CompareTag("DeliveryTube") && holding)
            {
                if (_currentLookHighlight != null) _currentLookHighlight.SetHighlighted(true);
                prompt = $"[E] Отправить «{HeldBook.bookTitle}» через трубу";
            }
            else if (_currentLookCollider.CompareTag("OrderDesk") && orderSystem != null && !orderSystem.HasActiveOrder)
            {
                if (_currentLookHighlight != null) _currentLookHighlight.SetHighlighted(true);
                prompt = "[E] Принять заказ";
            }
        }

        if (hudUI != null)
        {
            hudUI.SetPromptText(prompt);
        }
    }

    private void HandleInteractKey()
    {
        bool pressedE = false;
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb.eKey.wasPressedThisFrame) pressedE = true;
#else
        if (Input.GetKeyDown(KeyCode.E)) pressedE = true;
#endif
        if (!pressedE) return;

        if (_currentLookTableBook != null && HeldBook == null)
        {
            BookData taken = _currentLookTableBook.TakeFromTable();
            _currentLookTableBook = null;
            if (taken != null)
            {
                PickUpBook(taken);
                if (audioManager != null) audioManager.PlayBookPickup();
            }
            return;
        }

        if (_currentLookSlot != null)
        {
            if (HeldBook == null && _currentLookSlot.HasBook)
            {
                PickUpBook(_currentLookSlot.TakeBook());
                if (audioManager != null) audioManager.PlayBookPickup();
                _currentLookSlot.SetLookTarget(true, HeldBook != null);
            }
            else if (HeldBook != null && !_currentLookSlot.HasBook)
            {
                if (_currentLookSlot.PlaceBook(HeldBook))
                {
                    ClearHeldBookVisual();
                    HeldBook = null;
                    if (audioManager != null) audioManager.PlayBookPlace();
                    _currentLookSlot.SetLookTarget(true, false);
                }
            }
            return;
        }

        if (_currentLookCollider == null) return;

        if (_currentLookCollider.CompareTag("DeliveryTube") && HeldBook != null)
        {
            BookData bookToSend = HeldBook;
            ClearHeldBookVisual();
            HeldBook = null;

            if (orderSystem != null)
            {
                orderSystem.CompleteDelivery(bookToSend);
            }
            return;
        }

        if (_currentLookCollider.CompareTag("OrderDesk") && orderSystem != null && !orderSystem.HasActiveOrder)
        {
            orderSystem.AcceptOrder();
        }
    }

    private void PickUpBook(BookData book)
    {
        HeldBook = book;
        ClearHeldBookVisual();

        if (book != null && book.bookVisualPrefab != null && handAnchor != null)
        {
            _heldBookVisual = Instantiate(book.bookVisualPrefab, handAnchor);
            _heldBookVisual.transform.localPosition = Vector3.zero;
            _heldBookVisual.transform.localRotation = Quaternion.identity;

            BookTitleLabel label = _heldBookVisual.GetComponent<BookTitleLabel>();
            if (label != null) label.SetTitle(book.bookTitle);
        }
    }

    private void ClearHeldBookVisual()
    {
        if (_heldBookVisual != null)
        {
            Destroy(_heldBookVisual);
            _heldBookVisual = null;
        }
    }
}