namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;

    [GlobalClass]
    public partial class StateMachine : Node
    {
        Dictionary<string, States> _states = new(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, Interrupt> _interrupts = new(StringComparer.OrdinalIgnoreCase);
        States _currentState;
        [Export] States StartingState { get; set; }
        public AnimatedSprite2D AnimatedSprite;

        public override void _Ready()
        {
            foreach (Node child in GetChildren())
            {
                if (child is Interrupt interrupt)
                {
                    string interruptName = interrupt.Name.ToString();
                    _interrupts.Add(interruptName, interrupt);
                    interrupt.Interrupted += OnInterruptTriggered;
                }
                if (child is States state)
                {
                    string stateName = state.Name.ToString();
                    _states.Add(stateName, state);
                    state.StateChanged += OnStateChanged;
                }
            }
            if (StartingState != null)
            {
                _currentState = StartingState;
                CallDeferred(nameof(EnterCurrentState));
            }
        }

        private void EnterCurrentState()
        {
            _currentState?.Enter();
        }

        public void Reset()
        {
            if (StartingState == null) return;
            _currentState?.Exit();
            _currentState = StartingState;
            _currentState.Enter();
        }

        public override void _Process(double delta)
        {
            _currentState?.Update(delta);
        }

        public override void _PhysicsProcess(double delta)
        {
            _currentState?.PhysicsUpdate(delta);
        }

        private void OnInterruptTriggered(Interrupt interrupt, string interruptName)
        {
            ChangeState(interruptName);
        }

        private void OnStateChanged(States callingState, string newStateName)
        {
            if (callingState != _currentState) return;
            ChangeState(newStateName);
        }

        private void ChangeState(string newStateName)
        {
            if (!_states.TryGetValue(newStateName, out States newState))
            {
                GD.PrintErr("State not found: " + newStateName);
                return;
            }
            _currentState.Exit();
            _currentState = newState;
            _currentState.Enter();
        }

        public override void _ExitTree()
        {
            foreach (States state in _states.Values)
            {
                state.StateChanged -= OnStateChanged;
            }
            foreach (Interrupt interrupt in _interrupts.Values)
            {
                interrupt.Interrupted -= OnInterruptTriggered;
            }
        }
    }
}
