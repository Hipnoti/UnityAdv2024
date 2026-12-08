using UnityEngine;

public class RiseStateBehaviour : StateMachineBehaviour
{
    PlayerCharacterController playerCharacterController;
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateExit(animator, stateInfo, layerIndex);
        
        if(!playerCharacterController)
            playerCharacterController = animator.GetComponent<PlayerCharacterController>();
        
        playerCharacterController.ToggleMoving(true);
    }
    
}
