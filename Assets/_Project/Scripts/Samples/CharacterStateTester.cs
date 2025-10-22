using UnityEngine;

namespace _Project.Scripts.Samples
{
    public class CharacterStateTester : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterStateManager characterStateManager;

        [Header("Auto Test Settings")]
        [SerializeField] private bool autoTest = false;
        [SerializeField] private float stateChangeInterval = 2f;
        
        private float _timer;
        private int _currentTestStateIndex = 0;

        private void Update()
        {
            if (autoTest && characterStateManager != null)
            {
                _timer += Time.deltaTime;
                
                if (_timer >= stateChangeInterval)
                {
                    _timer = 0f;
                    CycleToNextState();
                }
            }
            
            HandleKeyboardInput();
        }

        private void HandleKeyboardInput()
        {
            if (characterStateManager == null) return;

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                GoToNoneState();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                GoToHouseState();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                GoToCarState();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                GoToBusState();
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                CycleToNextState();
            }
        }

        private void CycleToNextState()
        {
            var states = System.Enum.GetValues(typeof(CharacterState));
            _currentTestStateIndex = (_currentTestStateIndex + 1) % states.Length;
            characterStateManager.ChangeState((CharacterState)states.GetValue(_currentTestStateIndex));
        }

        #region INSPECTOR BUTTONS (Context Menu)

        [ContextMenu("Go to None")]
        public void GoToNoneState()
        {
            characterStateManager.ChangeState(CharacterState.None);
            Debug.Log("Manually changed to: None");
        }

        [ContextMenu("Go to House")]
        public void GoToHouseState()
        {
            characterStateManager.ChangeState(CharacterState.InHouse);
            Debug.Log("Manually changed to: InHouse");
        }

        [ContextMenu("Go to Car")]
        public void GoToCarState()
        {
            characterStateManager.ChangeState(CharacterState.InCar);
            Debug.Log("Manually changed to: InCar");
        }

        [ContextMenu("Go to Bus")]
        public void GoToBusState()
        {
            characterStateManager.ChangeState(CharacterState.InBus);
            Debug.Log("Manually changed to: InBus");
        }

        [ContextMenu("Print Current State")]
        public void PrintCurrentState()
        {
            Debug.Log($"Current State: {characterStateManager.CurrentState}");
            Debug.Log($"Previous State: {characterStateManager.PreviousState}");
        }

        [ContextMenu("Check if in House or Car")]
        public void CheckMultipleStates()
        {
            var result = characterStateManager.IsInAnyState(CharacterState.InHouse, CharacterState.InCar);
            Debug.Log($"Is in House OR Car: {result}");
        }

        #endregion

        private void OnGUI()
        {
            if (characterStateManager == null) return;

            GUILayout.BeginArea(new Rect(10, 10, 300, 400));
            GUILayout.Box("Character State Tester", GUILayout.Width(280));
            
            GUILayout.Label($"Current State: {characterStateManager.CurrentState}");
            GUILayout.Label($"Previous State: {characterStateManager.PreviousState}");
            
            GUILayout.Space(10);
            
            GUILayout.Label("Click buttons or use keyboard:");
            GUILayout.Label("1 = None | 2 = House | 3 = Car | 4 = Bus");
            GUILayout.Label("Space = Cycle States");
            
            GUILayout.Space(10);

            if (GUILayout.Button("None State (1)"))
                GoToNoneState();
            
            if (GUILayout.Button("House State (2)"))
                GoToHouseState();
            
            if (GUILayout.Button("Car State (3)"))
                GoToCarState();
            
            if (GUILayout.Button("Bus State (4)"))
                GoToBusState();

            GUILayout.Space(10);

            if (GUILayout.Button("Cycle Next State (Space)"))
                CycleToNextState();

            GUILayout.EndArea();
        }
    }
}