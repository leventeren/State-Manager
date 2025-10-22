using UnityEngine;

namespace _Project.Scripts.Samples
{
    public enum CharacterState
    {
        None,
        InHouse,
        InCar,
        InBus
    }
    
    public class CharacterStateManager : MonoBehaviour
    {
        private StateMachine<CharacterState> stateMachine;
    
    public CharacterState CurrentState => stateMachine.CurrentState;
    public CharacterState PreviousState => stateMachine.PreviousState;

    private void Awake()
    {
        InitializeStateMachine();
    }

    private void Update()
    {
        stateMachine.UpdateState();
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine<CharacterState>(CharacterState.None);

        // Subscribe to state changes
        stateMachine.OnStateChanged += OnStateTransition;

        // Register states with their callbacks
        stateMachine.RegisterState(CharacterState.InHouse)
            .OnEnter(HouseEntered)
            .OnExit(HouseExited)
            .OnUpdate(InHouseUpdate);

        stateMachine.RegisterState(CharacterState.InCar)
            .OnEnter(CarEntered)
            .OnExit(CarExited);
    }

    private void OnStateTransition(CharacterState from, CharacterState to)
    {
        Debug.Log($"State changed: {from} -> {to}");
    }

    #region STATE CALLBACKS

    private void HouseEntered()
    {
        Debug.Log("Character entered house.");
    }

    private void HouseExited()
    {
        Debug.Log("Character exited from house.");
    }

    private void InHouseUpdate()
    {
        // Update logic for InHouse state
    }

    private void CarEntered()
    {
        Debug.Log("Character entered car.");
    }

    private void CarExited()
    {
        Debug.Log("Character exited car.");
    }

    #endregion

    #region PUBLIC API

    public void ChangeState(CharacterState newState)
    {
        stateMachine.ChangeState(newState);
    }

    public bool IsInState(CharacterState state)
    {
        return stateMachine.IsInState(state);
    }

    public bool IsInAnyState(params CharacterState[] states)
    {
        return stateMachine.IsInAnyState(states);
    }

    #endregion
    }
}