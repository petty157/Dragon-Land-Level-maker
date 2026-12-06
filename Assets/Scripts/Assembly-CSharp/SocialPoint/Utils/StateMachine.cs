using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.Utils
{
	public class StateMachine<Transition, StateType, State> : IDisposable where State : IState
	{
		private class StateTransition
		{
			public Transition Transition;

			public StateType StateType;

			public StateTransition(Transition t, StateType s)
			{
				this.Transition = t;
				this.StateType = s;
			}

			public override string ToString()
			{
				return this.Transition.ToString() + "," + this.StateType.ToString();
			}

			public bool Equals(StateTransition other)
			{
				return other.Transition.Equals(this.Transition) && other.StateType.Equals(this.StateType);
			}

			public override bool Equals(object other)
			{
				StateTransition stateTransition = other as StateTransition;
				if (stateTransition == null)
				{
					return false;
				}
				return Equals(stateTransition);
			}

			public override int GetHashCode()
			{
				return this.Transition.GetHashCode() ^ this.StateType.GetHashCode();
			}
		}

		private float _nextStateDeltaTime;

		private StateType _nextStateType;

		private State _nextState;

		private Dictionary<StateTransition, StateType> _stateTransitions = new Dictionary<StateTransition, StateType>();

		private Dictionary<Transition, StateType> _transitions = new Dictionary<Transition, StateType>();

		private Dictionary<StateType, State> _states = new Dictionary<StateType, State>();

		private StateType _currentStateType;

		private State _currentState;

		public StateType CurrentStateType
		{
			get
			{
				return _currentStateType;
			}
		}

		public State CurrentState
		{
			get
			{
				return _currentState;
			}
		}

		public bool IsInTransition
		{
			get
			{
				return _nextState != null;
			}
		}

		public void Update()
		{
			_nextStateDeltaTime -= Time.deltaTime;
			if (_nextState != null && _nextStateDeltaTime <= 0f)
			{
				State currentState = _currentState;
				_currentState = _nextState;
				_currentStateType = _nextStateType;
				_nextState = default(State);
				if (currentState != null)
				{
					currentState.OnStateExit();
				}
				_currentState.OnStateEnter();
			}
			if (_currentState != null)
			{
				_currentState.Update();
			}
		}

		public void FixedUpdate()
		{
			if (_currentState != null)
			{
				_currentState.FixedUpdate();
			}
		}

		public void DefineState(StateType type, State state)
		{
			_states[type] = state;
		}

		public void DefineTransition(StateType from, Transition trans, StateType to)
		{
			_stateTransitions[new StateTransition(trans, from)] = to;
		}

		public void DefineTransition(Transition trans, StateType to)
		{
			_transitions[trans] = to;
		}

		public bool ChangeToState(StateType type, float deltaTime = 0f)
		{
			State value;
			if (_states.TryGetValue(type, out value))
			{
				return ChangeToState(type, (State)value.Clone(), deltaTime);
			}
			return false;
		}

		public bool ChangeToState(StateType type, State state, float deltaTime = 0f)
		{
			if (_currentState != null)
			{
				_currentState.OnStateUnload();
			}
			_nextStateDeltaTime = deltaTime;
			_nextState = state;
			_nextStateType = type;
			_nextState.OnStateLoad();
			return true;
		}

		public bool ChangeToStateWithTransition(Transition trans, float deltaTime = 0f)
		{
			StateType value;
			if (!_stateTransitions.TryGetValue(new StateTransition(trans, _currentStateType), out value) && !_transitions.TryGetValue(trans, out value))
			{
				return false;
			}
			return ChangeToState(value, deltaTime);
		}

		public void Dispose()
		{
			_nextState = default(State);
			if (_currentState != null)
			{
				_currentState.OnStateUnload();
				_currentState.OnStateExit();
				_currentState = default(State);
			}
		}
	}
	public class StateMachine<Transition, State> : StateMachine<Transition, Type, State> where State : IState
	{
		public void DefineState<S>(State state) where S : State
		{
			DefineState(typeof(S), state);
		}

		public void DefineState(State state)
		{
			DefineState(state.GetType(), state);
		}

		public void DefineTransition<F, T>(Transition trans) where F : State where T : State
		{
			DefineTransition(typeof(F), trans, typeof(T));
		}

		public void DefineTransition<T>(Transition trans) where T : State
		{
			DefineTransition(trans, typeof(T));
		}

		public bool ChangeToState<S>(float deltaTime = 0f) where S : State
		{
			return ChangeToState(typeof(S), deltaTime);
		}

		public bool ChangeToState<S>(State state, float deltaTime = 0f) where S : State
		{
			return ChangeToState(typeof(S), state, deltaTime);
		}
	}
	public class StateMachine<Transition> : StateMachine<Transition, IState>
	{
	}
}
