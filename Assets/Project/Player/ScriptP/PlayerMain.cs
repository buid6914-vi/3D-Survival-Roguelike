using Unity.VisualScripting;
using UnityEngine;

public class PlayerMain : MonoBehaviour
{
    public enum StatePlayer { Idle,Jumping, Running }
    [SerializeField] private StatePlayer currentState;

    private PlayerInputHandler inputHandler;
    private PlayerMovement playerMovement;
    private PlayerStatsManager playerStatsManager;
    
    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        playerMovement = GetComponent<PlayerMovement>();
        playerStatsManager = GetComponent<PlayerStatsManager>();
        
    }
    

    private void FixedUpdate()
    {
        if (inputHandler.JumpTriggered && playerMovement.IsGround())
        {
            currentState = StatePlayer.Jumping;
            playerMovement.Jump();
            inputHandler.ConsumeJump(); 
        }
    
        else if (playerMovement.IsGround())
        {
            currentState = inputHandler.IsMoving ? StatePlayer.Running : StatePlayer.Idle;
        }

        if (currentState == StatePlayer.Running || currentState == StatePlayer.Jumping)
        {
            playerMovement.Move(inputHandler.MoveInput,playerStatsManager.MoveSpeed);
        }
        
    }
}