using System;
using System.Collections.Generic;

namespace _Project.Scripts
{
    public class StateMachine<TState> where TState : Enum
    {
        public TState CurrentState { get; private set; }
        public TState PreviousState { get; private set; }

        public event Action<TState, TState> OnStateChanged;

        private readonly Dictionary<TState, StateNode> states = new();
        private bool isInitialized;

        public StateMachine(TState initialState)
        {
            CurrentState = initialState;
            PreviousState = initialState;
        }

        /// <summary>
        /// Register a state with its callbacks
        /// </summary>
        public StateNode RegisterState(TState state)
        {
            if (!states.ContainsKey(state))
            {
                states[state] = new StateNode();
            }

            return states[state];
        }

        /// <summary>
        /// Change to a new state
        /// </summary>
        public bool ChangeState(TState newState, bool force = false)
        {
            if (!force && EqualityComparer<TState>.Default.Equals(newState, CurrentState))
                return false;

            // Exit current state
            if (states.TryGetValue(CurrentState, out var currentNode))
            {
                currentNode.Exit?.Invoke();
            }

            PreviousState = CurrentState;
            CurrentState = newState;

            // Enter new state
            if (states.TryGetValue(CurrentState, out var newNode))
            {
                newNode.Enter?.Invoke();
            }

            OnStateChanged?.Invoke(PreviousState, CurrentState);
            return true;
        }

        /// <summary>
        /// Update the current state (call in Update/FixedUpdate)
        /// </summary>
        public void UpdateState()
        {
            if (states.TryGetValue(CurrentState, out var node))
            {
                node.Update?.Invoke();
            }
        }

        /// <summary>
        /// Check if current state matches
        /// </summary>
        public bool IsInState(TState state)
        {
            return EqualityComparer<TState>.Default.Equals(CurrentState, state);
        }

        /// <summary>
        /// Check if any of the states match
        /// </summary>
        public bool IsInAnyState(params TState[] statesToCheck)
        {
            foreach (var state in statesToCheck)
            {
                if (IsInState(state)) return true;
            }

            return false;
        }

        public class StateNode
        {
            public Action Enter { get; set; }
            public Action Exit { get; set; }
            public Action Update { get; set; }

            public StateNode OnEnter(Action action)
            {
                Enter = action;
                return this;
            }

            public StateNode OnExit(Action action)
            {
                Exit = action;
                return this;
            }

            public StateNode OnUpdate(Action action)
            {
                Update = action;
                return this;
            }
        }
    }
}