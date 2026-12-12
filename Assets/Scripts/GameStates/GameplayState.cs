using UnityEngine;

public class GameplayState : GameState
{
    public GameplayState(GameManager GameManager):base(GameManager){}

    public override void EnterState()
    {
        base.EnterState();
    }

    public override void FrameUpdate()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            GameManager.ChangeState(GameManager.PauseState);
        }
        else if(GameManager.InventoryAction.action.WasPressedThisFrame())
        {
            GameManager.ChangeState(GameManager.InventoryState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void ExitState()
    {
        base.ExitState();
    }
}
