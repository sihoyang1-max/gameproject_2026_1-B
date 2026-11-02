using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System;

public class SimpleInventory : MonoBehaviour
{
    [Header("UI 연결")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private TextMeshProUGUI[] slotText;

    private List<InventoryItem> Items = new List<InventoryItem>();

    private PlayerController PlayerController;
    private PlayerPickup PlayerPickup;
    private ThirdPersonCamera ThirdPersonCamera;
    private bool isOpen;


    private void Awake()
    {
        PlayerController = GetComponent<PlayerController>();
        PlayerPickup = GetComponent<PlayerPickup>();

        if (Camera.main != null)
        {
            ThirdPersonCamera = Camera.main.GetComponent<ThirdPersonCamera>();
        }

        inventoryPanel.SetActive(false);
    }
    private void ToggleInventory()
    {
        if (isOpen == false &&PlayerController.IsNormalState() == false)
    }

    isOpen = !

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null) return;

        if (keyboard.iKey.wasPressedThisFrame)
        {

        }
    }

    private void Update()
    {
        for(int i = 0; i < slotText.Length; i++)
        {
            if (i < Items.Count)
            {
                slotText[i].text = Items[i].itemName + "\n" + Items[i].amount + "개";
            }
            else
            {
                slotText[i].text = "비어 있음";
            }
        }
    }
    
}
