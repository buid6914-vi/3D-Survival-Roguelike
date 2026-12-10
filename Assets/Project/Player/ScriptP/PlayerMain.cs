// --- PlayerMain.cs ---
using UnityEngine;

public class PlayerMain : MonoBehaviour
{
    public enum StatePlayer { Idle, Running, Dashing }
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
        if (inputHandler.DashTriggered)
        {
            if (playerMovement.TryStartDash(inputHandler.MoveInput))
            {
                currentState = StatePlayer.Dashing;
            }
            inputHandler.ConsumeDash();
        }

        if (playerMovement.IsDashing)
        {
            currentState = StatePlayer.Dashing;
            playerMovement.Move(Vector3.zero, 0f);
            return;
        }

        currentState = inputHandler.IsMoving ? StatePlayer.Running : StatePlayer.Idle;
        if (currentState == StatePlayer.Running)
        {
            playerMovement.Move(inputHandler.MoveInput, playerStatsManager.MoveSpeed);
        }
    }
}