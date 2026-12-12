using UnityEngine;
using System.Collections;
public class InventoryState : GameState
{
    public InventoryState(GameManager GameManager):base(GameManager){}

    public override void EnterState()
    {
        //Time.timeScale = 0.0f;
        GameManager.inventoryPanel.SetActive(true);
    }

    public override void FrameUpdate()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            GameManager.ChangeState(GameManager.PauseState);
        }
        else if(GameManager.InventoryAction.action.WasPressedThisFrame() && GameManager.inventoryPanel.GetComponent<InventoryView>().grabbedItem == null)
        {
            GameManager.ChangeState(GameManager.GameplayState);
        }
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void ExitState()
    {
        //Time.timeScale = 1.0f;
        GameManager.inventoryPanel.SetActive(false);
        base.ExitState();
    }

}