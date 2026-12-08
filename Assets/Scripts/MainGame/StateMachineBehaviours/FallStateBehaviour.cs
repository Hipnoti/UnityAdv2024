using UnityEngine;

public class FallStateBehaviour : StateMachineBehaviour
{
  //  [SerializeField] private float percentageToPlay;
    PlayerCharacterController playerCharacterController;
    private bool playedEffect = false;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        Debug.Log("OnStateEnter");
        playedEffect = false;
        if(!playerCharacterController)
            playerCharacterController = animator.GetComponent<PlayerCharacterController>();
        
        playerCharacterController.PlaySlipEffect();
        playerCharacterController.ToggleMoving(false);
    }
    

    // public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    // {
    //     base.OnStateUpdate(animator, stateInfo, layerIndex);
    //
    //     if (!playedEffect && stateInfo.normalizedTime >= percentageToPlay)
    //     {
    //         playerCharacterController.PlaySlipEffect();
    //         playedEffect = true;
    //     }
    // }
}
