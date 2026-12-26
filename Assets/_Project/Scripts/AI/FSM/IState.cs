// FSM'deki her durumun uyguladığı sözleşme.
// Enter: duruma girerken bir kez, Tick: her frame, Exit: durumdan çıkarken bir kez.
public interface IState
{
    string Name { get; }
    void Enter();
    void Tick();
    void Exit();
}
