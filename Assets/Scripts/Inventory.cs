using UnityEngine;

public class Inventory : MonoBehaviour
{
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefab;

    public GameObject panelGanaste;

    private Slot[] slots;

    void Start()
    {
        slots = new Slot[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            slots[i] = Instantiate(
                slotPrefab,
                inventoryPanel.transform
            ).GetComponent<Slot>();

            if (i < itemPrefab.Length)
            {
                GameObject item = Instantiate(
                    itemPrefab[i],
                    slots[i].transform
                );

                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slots[i].currentItem = item;
            }
        }

        panelGanaste.SetActive(false);
    }

    public void ComprobarInventario()
    {
        foreach (Slot slot in slots)
        {
            if (slot.currentItem != null)
            {
                return;
            }
        }

        panelGanaste.SetActive(true);
    }
}