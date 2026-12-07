using UnityEngine;
using UnityEngine.EventSystems;


public class ItemHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
    public string tipoBasura;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        BotesBasura bote = eventData.pointerEnter?.GetComponent<BotesBasura>();
        if (bote != null && bote.tipoBasura == tipoBasura)
        {
            SoundManager.Play("Trash");
            Slot slot = originalParent.GetComponent<Slot>();

            Destroy(gameObject);

            if (slot != null)
            {
                slot.currentItem = null;
            }

            Inventory inventory = FindObjectOfType<Inventory>();

            if (inventory != null)
            {
                inventory.ComprobarInventario();
            }

            return;
        }

        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>();
        if (dropSlot == null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if (dropItem != null)
            {
                dropSlot = dropItem.GetComponent<Slot>();
            }
        }
        Slot originalSlot = originalParent.GetComponent<Slot>();

        if (dropSlot != null)
        {
            if (dropSlot.currentItem != null)
            {
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                originalSlot.currentItem = null;
            }
            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject;

        }
        else
        {
            transform.SetParent(originalParent);
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Debug.Log("Se detectó basura");

            Item item = collision.GetComponent<Item>();

            if (item != null)
            {
                Debug.Log("Se encontró el componente Item");
                
            }
            else
            {
                Debug.LogWarning("El objeto no tiene el componente Item");
            }
        }
    }
}