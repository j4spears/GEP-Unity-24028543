using UnityEngine;

public class chest : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField] private InventoryView inventoryView;

    private Inventory inventory;

    private bool playerInRange = false;

    void Start()
    {
        inventory = GetComponent<Inventory>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F) && gameManager.CurrentGameState == gameManager.GameplayState)
        {
            OpenChest(inventory);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        playerInRange = false;
    }

    private void OpenChest(Inventory chestContents)
    {
        inventoryView.OpenChest(chestContents);
        gameManager.ChangeState(gameManager.InventoryState);
    }
}
