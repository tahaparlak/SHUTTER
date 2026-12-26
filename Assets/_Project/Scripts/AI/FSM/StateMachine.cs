using System;

// Saf C# (MonoBehaviour değil) basit sonlu durum makinesi.
// Geçişleri durumların kendisi ChangeState ile yapar.
public class StateMachine
{
    public IState CurrentState { get; private set; }
    public event Action<IState> OnStateChanged;

    public void ChangeState(IState newState)
    {
        if (newState == null) return;

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
        OnStateChanged?.Invoke(CurrentState);
    }

    public void Tick() => CurrentState?.Tick();
}
