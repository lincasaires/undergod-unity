using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Jobs;
using UnityEngine;

//[BurstCompile]
public struct HitJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<float2> positions;
    [ReadOnly] public NativeArray<AttackData> attacks;
    [ReadOnly] public NativeArray<byte> isFrozen;
    [ReadOnly] public NativeArray<byte> isBosonized;
    [ReadOnly] public int maxBleedFactor;
    [ReadOnly] public float criticalMultiplier;


    public NativeArray<float> hp;
    public NativeArray<float> damageTaken;
    public NativeArray<byte> didCrit;
    public NativeArray<int> bleedingFactor;

    public NativeArray<float2> knockbackBuffer;

    [ReadOnly] public NativeArray<float> knockBackForces;
    [ReadOnly] public NativeArray<float> occupyingSpaces;

    [ReadOnly] public NativeArray<byte> isBoss;

    public void Execute(int enemy)
    {
        didCrit[enemy] = 0;
        float2 pos = positions[enemy];
        float totalDamage = 0;
        float2 knock = float2.zero;
        byte crit = 0;
        int maxBleed = (isBoss[enemy] == 0) ? maxBleedFactor : maxBleedFactor * 10;


        float currentHp = hp[enemy]; //  snapshot do HP

        for (int i = 0; i < attacks.Length; i++)
        {
            AttackData atk = attacks[i];
            float enemyRadius = occupyingSpaces[enemy];
            float combinedRadius = atk.radius + enemyRadius;
            float combinedRadiusSq = combinedRadius * combinedRadius;

            

            bool hit = false;
            float2 closest;

            if (atk.shape == AttackShape.Circle)
            {
                float2 diff = pos - atk.position;
                float distSq = math.lengthsq(diff);

                if (distSq <= combinedRadiusSq)
                    hit = true;
            }
            else if (atk.shape == AttackShape.Capsule)
            {
                float2 ap = pos - atk.position;

                float proj = math.dot(ap, atk.direction);
                proj = math.clamp(proj, 0, atk.length);

                closest = atk.position + atk.direction * proj;

                float distSq = math.lengthsq(pos - closest);

                if (distSq <= combinedRadiusSq)
                    hit = true;
            }

            if (hit)
            {
                if (atk.dealDamage == 1)
                {
                    float dmg = atk.damage;

                    if (atk.percentualDamage > 0f)
                    {
                        if (isBoss[enemy] == 1)
                            atk.percentualDamage /= 30f;

                        dmg += currentHp * atk.percentualDamage;
                    }

                    if (atk.isCritical == 1)
                    {
                        dmg *= criticalMultiplier;
                        crit = 1;
                    }

                    if (isBosonized[enemy] == 1)
                    {
                        dmg *= PlayerManager.instance.bosonizerDamageFactor;
                    }

                    totalDamage += dmg;

                    if (atk.applyBleed == 1)
                    {
                        bleedingFactor[enemy] =
                            math.min(bleedingFactor[enemy] + 3, maxBleed);
                    }
                }


                if (isFrozen[enemy] == 0 && !(isBoss[enemy] == 1 && atk.dealDamage == 0))
                {
                    float2 dir = math.normalizesafe(pos - atk.knockbackOrigin);

                    float knockMax =
                        knockBackForces[enemy] * atk.knockbackMultiplier;

                    knockMax = math.clamp(knockMax, 0f, 1000f);

                    knock += dir * knockMax;
                }
            }
        }

        if (totalDamage > 0)
        {
            hp[enemy] -= totalDamage;
            damageTaken[enemy] =  totalDamage;
            didCrit[enemy] = crit;

        }


        knockbackBuffer[enemy] += knock;
    }
}