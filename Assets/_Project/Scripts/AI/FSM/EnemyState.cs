// Düşman durumlarının ortak temeli: sahibi olan düşmana referans tutar.
// Alt sınıf yalnızca ihtiyacı olan adımı (Enter/Tick/Exit) yazar.
public abstract class EnemyState<T> : IState where T : EnemyBase
{
    protected readonly T Enemy;
    protected EnemyState(T enemy) => Enemy = enemy;

    public abstract string Name { get; }
    public virtual void Enter() { }
    public abstract void Tick();
    public virtual void Exit() { }
}
