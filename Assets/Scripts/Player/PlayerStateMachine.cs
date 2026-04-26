using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine 
{
    public Playerstate currentState { get; private set; }   //表示这是只读的

    public void Initialize(Playerstate _startState)
    { 
        currentState = _startState;
        currentState.Enter();
    }

    public void changeState(Playerstate _newState)
    {
        currentState.Exit();
        currentState=_newState;
        currentState.Enter();
    }


}
