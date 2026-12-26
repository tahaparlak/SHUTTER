using System;

// Saf C# (MonoBehaviour değil) basit sonlu durum makinesi (FSM).
// Geçişe durumların kendisi karar verir ve ChangeState çağırır.
public class StateMachine
{
    public IState CurrentState { get; private set; }
    public IState PreviousState { get; private set; }
    public event Action<IState> OnStateChanged;

    public void ChangeState(IState newState)
    {
        if (newState == null) return;
        CurrentState?.Exit();
        PreviousState = CurrentState;
        CurrentState = newState;
        CurrentState.Enter();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void Tick() => CurrentState?.Tick();
}
