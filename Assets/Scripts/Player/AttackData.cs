using Unity.Mathematics;

public enum AttackShape
{
    Circle,
    Capsule
}

public struct AttackData
{
    public AttackShape shape;

    public float2 position;
    public float2 direction;

    public float radius;
    public float length;

    public float damage;
    public float2 knockbackOrigin;
    public float percentualDamage;
    public byte isCritical; // 0 ou 1
    public byte applyBleed; // 0 ou 1
    public float knockbackMultiplier;
    public byte dealDamage;
}