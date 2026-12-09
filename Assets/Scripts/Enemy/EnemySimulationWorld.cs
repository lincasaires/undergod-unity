using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using Unity.Burst;
using Unity.Jobs;
using UnityEngine.Jobs;
using System.Runtime.CompilerServices;

public class EnemySimulationWorld : MonoBehaviour
{
    public static EnemySimulationWorld Instance;

    JobHandle lastFrameHandle;

    private int maxEnemies = 10000;
    public int enemyCount;
    float lastBleedTickTime;

    public EnemyManager[] enemyManagers;

    public NativeArray<float2> positions;
    public NativeArray<float2> velocities;
    public NativeArray<float2> velocitiesNext;
    public NativeArray<float2> anchors;

    public NativeList<AttackData> attacks;
    public NativeArray<float> hp;
    public NativeArray<byte> lives;
    public NativeArray<float> damageTaken;
    public NativeArray<byte> didCrit;
    public NativeArray<int> bleedingFactors;
    public NativeArray<byte> isFrozen;

    public NativeArray<byte> isBosonized;
    // =========================================================
    // BOSONIZER
    // =========================================================

    public byte bosonizerActive;

    public float2 bosonizerCenter;
    public float2 bosonizerHalfSize;
    public float bosonizerRotation;

    public NativeArray<float2> knockbackBuffer;
    public NativeArray<float> knockBackForces;
    public NativeArray<float2> knockbackNext;

    public NativeArray<float> moveSpeeds;
    public NativeArray<float> damages;
    public NativeArray<float> occupyingSpaces;

    public NativeArray<float> gridEffectCooldown;

    public NativeArray<byte> facingDirections;
    public NativeArray<float> rotateDistances;

    public NativeArray<byte> isBoss;


    public int gridCapacity;
    public float damageEffectCooldown = 0.3f;


    public TransformAccessArray transformAccessArray;

    public SpatialGrid grid;

    void Awake()
    {
        Instance = this;
        lastBleedTickTime = -999f;
        maxEnemies = UndestructableGameManager.instance.maxEnemies;
        enemyManagers = new EnemyManager[maxEnemies];

        positions = new NativeArray<float2>(maxEnemies, Allocator.Persistent);
        velocities = new NativeArray<float2>(maxEnemies, Allocator.Persistent);
        velocitiesNext = new NativeArray<float2>(maxEnemies, Allocator.Persistent);
        anchors = new NativeArray<float2>(maxEnemies, Allocator.Persistent);

        attacks = new NativeList<AttackData>(Allocator.Persistent);
        hp = new NativeArray<float>(maxEnemies, Allocator.Persistent);
        lives = new NativeArray<byte>(maxEnemies, Allocator.Persistent);
        damageTaken = new NativeArray<float>(maxEnemies, Allocator.Persistent);
        didCrit = new NativeArray<byte>(maxEnemies, Allocator.Persistent);
        bleedingFactors = new NativeArray<int>(maxEnemies, Allocator.Persistent);
        isFrozen = new NativeArray<byte>(maxEnemies, Allocator.Persistent);
        isBosonized = new NativeArray<byte>(maxEnemies,Allocator.Persistent);

        knockbackBuffer = new NativeArray<float2>(maxEnemies, Allocator.Persistent);
        knockBackForces = new NativeArray<float>(maxEnemies, Allocator.Persistent);
        knockbackNext = new NativeArray<float2>(maxEnemies, Allocator.Persistent);

        moveSpeeds = new NativeArray<float>(maxEnemies, Allocator.Persistent);
        damages = new NativeArray<float>(maxEnemies, Allocator.Persistent);
        occupyingSpaces = new NativeArray<float>(maxEnemies, Allocator.Persistent);

        facingDirections = new NativeArray<byte>(maxEnemies, Allocator.Persistent);
        rotateDistances = new NativeArray<float>(maxEnemies, Allocator.Persistent);

        transformAccessArray = new TransformAccessArray(maxEnemies);

        isBoss = new NativeArray<byte>(maxEnemies, Allocator.Persistent);

        grid = new SpatialGrid(maxEnemies * 2, 12f);

        gridCapacity = maxEnemies * 2;

        gridEffectCooldown = new NativeArray<float>(
            gridCapacity,
            Allocator.Persistent
        );

        for (int i = 0; i < gridCapacity; i++)
            gridEffectCooldown[i] = -999f;
    }

    void Update()
    {
        lastFrameHandle.Complete();

        if (enemyCount == 0)
            return;

        grid.cells.Clear();

        var buildGridJob = new BuildGridJob
        {
            positions = positions,
            grid = grid.cells.AsParallelWriter(),
            cellSize = grid.cellSize
        };

        JobHandle gridHandle = buildGridJob.Schedule(enemyCount, 64);


        // ---------------- HIT JOB ----------------

        JobHandle hitHandle = gridHandle;

        if (attacks.Length > 0)
        {
            var hitJob = new HitJob
            {
                positions = positions,
                attacks = attacks.AsArray(),
                hp = hp,
                damageTaken = damageTaken,
                criticalMultiplier = PlayerManager.instance.criticalFactor,
                didCrit = didCrit,
                isFrozen = isFrozen,
                isBosonized = isBosonized,

                knockbackBuffer = knockbackBuffer,
                knockBackForces = knockBackForces,
                bleedingFactor = bleedingFactors,
                maxBleedFactor = PlayerManager.instance.maxBleedFactor,
                occupyingSpaces = occupyingSpaces,

                isBoss = isBoss,
            };
            hitHandle = hitJob.Schedule(enemyCount, 64, gridHandle);
        }

        // ---------------- SEPARATION ----------------

        var separationJob = new SeparationJob
        {
            positions = positions,
            spaces = occupyingSpaces,

            velocitiesRead = velocities,
            velocitiesWrite = velocitiesNext,

            isFrozen = isFrozen,
            isBosonized = isBosonized,

            knockbackBuffer = knockbackBuffer,
            knockbackWrite = knockbackNext,

            grid = grid.cells,
            cellSize = grid.cellSize,
            isBoss = isBoss,
        };

        JobHandle separationHandle = separationJob.Schedule(enemyCount, 64, hitHandle);

        // ---------------- MOVEMENT ----------------

        var movementJob = new MovementJob
        {
            positions = positions,
            velocities = velocitiesNext,

            knockbackBuffer = knockbackNext,

            moveSpeeds = moveSpeeds,

            isFrozen = isFrozen,
            isBosonized = isBosonized,
            occupyingSpaces = occupyingSpaces,

            playerPos = new float2(
        EnemyGlobals.instance.targetToFollowPos.x,
        EnemyGlobals.instance.targetToFollowPos.y
    ),

            anchors = anchors,

            deltaTime = Time.deltaTime,
            knockbackDecay = 6f,

            // =====================================================
            // BOSONIZER
            // =====================================================

            bosonizerActive = bosonizerActive,
            bosonizerCenter = bosonizerCenter,
            bosonizerHalfSize = bosonizerHalfSize,
            bosonizerRotation = bosonizerRotation
        };

        JobHandle movementHandle = movementJob.Schedule(enemyCount, 64, separationHandle);

        // ---------------- ROTATE TO PLAYER ----------------
        var facingJob = new FacingJob
        {
            positions = positions,
            facingDirections = facingDirections,
            rotateDistances = rotateDistances,
            playerX = EnemyGlobals.instance.targetToFollowPos.x
        };

        JobHandle facingHandle = facingJob.Schedule(enemyCount, 64, movementHandle);
        // ---------------- FINALIZAÇÃO ----------------

        lastFrameHandle = facingHandle;

        var transformJob = new ApplyTransformJob
        {
            positions = positions,
            facingDirections = facingDirections
        };

        JobHandle transformHandle =
            transformJob.Schedule(transformAccessArray, lastFrameHandle);

        transformHandle.Complete();

        lastFrameHandle.Complete();

        SwapVelocities();
        SwapKnockback();

        ApplyDamage();

        attacks.Clear();
    }

    void RespawnEnemy(int id)
    {
        lives[id]--;
        if (lives[id] == 0)
        {
            ReCreateEnemy(id, EnemySpawner.Instance.currentEnemyToSpawn);
        }
        //else
        //{
        ResetEnemy(id);

        // }

    }

    private void ResetEnemy(int id)
    {
        EnemyManager manager = enemyManagers[id];
        Vector2 playerPos = Game_Manager.instance.player.transform.position;

        Vector2 pos = EnemySpawner.Instance.GetRespawnPosition(playerPos);

        positions[id] = new float2(pos.x, pos.y);

        velocities[id] = float2.zero;
        knockbackBuffer[id] = float2.zero;
        isFrozen[id] = 0;

        bleedingFactors[id] = 0;
        didCrit[id] = 0;

        hp[id] = manager.CalculateHealthValue();
        manager.RespawnVisual(pos);
    }

    public void ReCreateEnemy(int id, GameObject prefab)
    {
        lastFrameHandle.Complete();

        EnemyManager oldManager = enemyManagers[id];
        if (oldManager == null)
        {
            Debug.LogError($"ReCreateEnemy: enemyManagers[{id}] está NULL");
            return;
        }

        EnemySlotLink slot = oldManager.GetComponentInParent<EnemySlotLink>();
        if (slot == null)
        {
            Debug.LogError($"ReCreateEnemy: SlotLink não encontrado para id={id}");
            return;
        }

        // 1) destruir o enemy antigo (FILHO)
        Destroy(oldManager.gameObject);

        // 2) instanciar novo enemy (FILHO)
        GameObject newEnemy = Instantiate(prefab, slot.transform, false);

        newEnemy.transform.localPosition = Vector3.zero;
        newEnemy.transform.localRotation = Quaternion.identity;

        EnemyManager newManager = newEnemy.GetComponent<EnemyManager>();
        if (newManager is BossEnemy)
        {
            EnemySpawner.Instance.canSpawnBoss = false;
            Debug.Log("BossBeingSpawned");
            EnemySpawner.Instance.currentEnemyToSpawn = EnemySpawner.Instance.GetRandomEnemy();
        }
        if (newManager == null)
        {
            Debug.LogError($"ReCreateEnemy: prefab {prefab.name} não tem EnemyManager!");
            Destroy(newEnemy);
            return;
        }

        // 3) atualizar link do slot e array
        slot.SetManager(newManager);
        enemyManagers[id] = newManager;
        isBoss[id] = (byte)(newManager is BossEnemy ? 1 : 0);

        // 4) resetar buffers do ECS
        velocities[id] = float2.zero;
        velocitiesNext[id] = float2.zero;

        knockbackBuffer[id] = float2.zero;
        knockbackNext[id] = float2.zero;

        damageTaken[id] = 0;
        isFrozen[id] = 0;
        bleedingFactors[id] = 0;
        didCrit[id] = 0;

        // 5) atualizar stats
        hp[id] = newManager.CalculateHealthValue();

        lives[id] = newManager.CalculateQntLives();

        moveSpeeds[id] = newManager.GetMoveSpeed();
        occupyingSpaces[id] = newManager.occupyingSpace;
        rotateDistances[id] = newManager.rotateToPlayerDistance;
        damages[id] = newManager.GetEnemyDamage();

        knockBackForces[id] =
            newManager.GetKnockbackFacility() *
            PlayerManager.instance.playerAttributes.KnockbackForce / 100f;

        // 6) recalcular anchor (importante!)
        anchors[id] = UnityEngine.Random.insideUnitCircle * UnityEngine.Random.Range(
            newManager.maxAnchorDistance / 4f,
            newManager.maxAnchorDistance
        );

        newEnemy.SetActive(true);

    }


    int GetCellHash(float2 pos)
    {
        int x = (int)math.floor(pos.x / grid.cellSize);
        int y = (int)math.floor(pos.y / grid.cellSize);

        int hash = (x * 73856093) + (y * 19349663);

        return math.abs(hash % gridCapacity);
    }
    void SwapVelocities()
    {
        var temp = velocities;
        velocities = velocitiesNext;
        velocitiesNext = temp;
    }

    void SwapKnockback()
    {
        var temp = knockbackBuffer;
        knockbackBuffer = knockbackNext;
        knockbackNext = temp;
    }

    public int RegisterEnemy(GameObject slotObj)
    {
        EnemySlotLink slotScript = slotObj.GetComponent<EnemySlotLink>();
        int id = enemyCount;
        slotScript.id = id;

        transformAccessArray.Add(slotScript.transform); // SLOT FIXO

        enemyManagers[id] = slotScript.manager; // manager atual
        EnemyManager manager = enemyManagers[id];
        manager.id = slotScript.id;

        positions[id] = new float2(slotScript.transform.position.x, slotScript.transform.position.y);
        velocities[id] = float2.zero;
        anchors[id] = UnityEngine.Random.insideUnitCircle * UnityEngine.Random.Range(manager.maxAnchorDistance / 4, manager.maxAnchorDistance);

        moveSpeeds[id] = manager.GetMoveSpeed();
        damages[id] = manager.GetEnemyDamage();
        occupyingSpaces[id] = manager.occupyingSpace;

        knockBackForces[id] = manager.knockBackFacility * PlayerManager.instance.playerAttributes.KnockbackForce / 100;

        rotateDistances[id] = manager.rotateToPlayerDistance;
        hp[id] = manager.CalculateHealthValue();
        lives[id] = manager.CalculateQntLives();// (byte)UnityEngine.Random.Range(EnemyGlobals.instance.minLives, EnemyGlobals.instance.maxLives);
        enemyManagers[id].gameObject.SetActive(true);

        enemyCount++;
        return id;
    }

    public int RegisterEnemy(
    EnemyManager manager,
    Transform t,
    float moveSpeed,
    float damage,
    float occupyingSpace,
    float knockBackForce,
    float rotateDistance,
    float startHp,
    float2 anchorFromTarget,
    byte startLives
)
    {
        int id = enemyCount;

        transformAccessArray.Add(t);
        enemyManagers[id] = manager;

        positions[id] = new float2(t.position.x, t.position.y);
        velocities[id] = float2.zero;
        anchors[id] = anchorFromTarget;

        moveSpeeds[id] = moveSpeed;
        damages[id] = damage * PlayerAttributes.BaseHealth * (1 + Game_Manager.instance.rageLevel);
        occupyingSpaces[id] = occupyingSpace;

        knockBackForces[id] = knockBackForce;

        rotateDistances[id] = rotateDistance;
        hp[id] = startHp;
        lives[id] = startLives;

        enemyCount++;

        return id;
    }

    public void DisposeAll()
    {
        positions.Dispose();
        velocities.Dispose();
        velocitiesNext.Dispose();
        anchors.Dispose();

        attacks.Dispose();

        hp.Dispose();
        lives.Dispose();

        knockbackBuffer.Dispose();
        knockBackForces.Dispose();
        knockbackNext.Dispose();

        moveSpeeds.Dispose();
        damages.Dispose();
        didCrit.Dispose();
        occupyingSpaces.Dispose();

        damageTaken.Dispose();
        bleedingFactors.Dispose();
        isFrozen.Dispose();
        isBosonized.Dispose();

        facingDirections.Dispose();
        rotateDistances.Dispose();

        transformAccessArray.Dispose();

        grid.Dispose();
        gridEffectCooldown.Dispose();

        isBoss.Dispose();
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCircle(float2 pos, float radius, float damage, float knockBackMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Circle,
            position = pos,
            radius = radius,
            damage = damage,
            isCritical = PlayerManager.instance.isCritical,
            knockbackOrigin = Game_Manager.instance.playerPos,
            knockbackMultiplier = knockBackMultiplier,
            dealDamage = 1,
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCircle(float2 pos, float radius, float damage, float2 knockbackOrigin)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Circle,
            position = pos,
            radius = radius,
            damage = damage,
            isCritical = PlayerManager.instance.isCritical,

            knockbackOrigin = knockbackOrigin,
            dealDamage = 1,
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCircle(float2 pos, float radius, float damage, float2 knockbackOrigin, float knockbackMultiplier)
    {
        lastFrameHandle.Complete();
        attacks.Add(new AttackData
        {
            shape = AttackShape.Circle,
            position = pos,
            radius = radius,
            damage = damage,
            isCritical = PlayerManager.instance.isCritical,
            knockbackOrigin = knockbackOrigin,
            knockbackMultiplier = knockbackMultiplier,
            dealDamage = 1,
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCapsule(float2 pos, float2 dir, float length, float radius, float damage, float knockbackMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Capsule,
            position = pos,
            direction = math.normalize(dir),
            length = length,
            radius = radius,
            damage = damage,
            isCritical = PlayerManager.instance.isCritical,
            knockbackOrigin = Game_Manager.instance.playerPos,
            knockbackMultiplier = knockbackMultiplier,
            dealDamage = 1,
        });
    }

    public void RegisterCapsule(float2 pos, float2 dir, float length, float radius, float damage, float2 knockBackOrigin, float knockbackMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Capsule,
            position = pos,
            direction = math.normalize(dir),
            length = length,
            radius = radius,
            damage = damage,
            isCritical = PlayerManager.instance.isCritical,
            knockbackOrigin = knockBackOrigin,
            knockbackMultiplier = knockbackMultiplier,
            dealDamage = 1,
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]

    public void RegisterCirclePercent(float2 pos, float radius, float percent, float knockbackMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Circle,
            position = pos,
            radius = radius,
            damage = 0f,
            percentualDamage = percent,
            knockbackOrigin = Game_Manager.instance.playerPos,
            knockbackMultiplier = knockbackMultiplier,
            dealDamage = 1,
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCapsulePercentBetween(float2 originPos, float2 endingPos, float radius, float percent, float knockbackMultiplier)
    {
        float2 diff = endingPos - originPos;

        float distSq = math.lengthsq(diff);

        // evita normalizar vetor zero
        if (distSq < 0.0001f)
            return;

        float dist = math.sqrt(distSq);
        float2 dir = diff / dist; // mais barato que normalize()

        RegisterCapsulePercent(
            originPos,
            dir,
            dist,
            radius,
            percent,
            knockbackMultiplier
        );
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCapsulePercent(float2 pos, float2 dir, float length, float radius, float percent, float knockbackMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Capsule,
            position = pos,
            direction = math.normalize(dir),
            length = length,
            radius = radius,
            damage = 0f,
            percentualDamage = percent,
            knockbackOrigin = Game_Manager.instance.playerPos,
            knockbackMultiplier = knockbackMultiplier,
            dealDamage = 1,
        });
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterCapsuleBleed(float2 pos, float2 dir, float length, float radius, float damage, float knockbackMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Capsule,
            position = pos,
            direction = math.normalize(dir),
            length = length,
            radius = radius,
            damage = damage,
            percentualDamage = 0f,
            applyBleed = 1,
            isCritical = PlayerManager.instance.isCritical,
            knockbackOrigin = Game_Manager.instance.playerPos,
            knockbackMultiplier = knockbackMultiplier,
            dealDamage = 1,
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegisterPushCircle(
    float2 pos,
    float radius,
    float2 origin,
    float knockMultiplier)
    {
        attacks.Add(new AttackData
        {
            shape = AttackShape.Circle,
            position = pos,
            radius = radius,

            damage = 0,
            percentualDamage = 0,

            knockbackOrigin = origin,
            knockbackMultiplier = knockMultiplier,

            dealDamage = 0
        });
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsPointInsideBox(
    float2 point,
    float2 center,
    float2 halfSize,
    float rotationDegrees)
    {
        float radians = math.radians(-rotationDegrees);

        float cos = math.cos(radians);
        float sin = math.sin(radians);

        float2 relative = point - center;

        float2 local;

        local.x = relative.x * cos - relative.y * sin;
        local.y = relative.x * sin + relative.y * cos;

        return
            math.abs(local.x) <= halfSize.x &&
            math.abs(local.y) <= halfSize.y;
    }

    public int GetNearestEnemy(float2 position, float radius)
    {
        float radiusSq = radius * radius;

        int cellX = (int)math.floor(position.x / grid.cellSize);
        int cellY = (int)math.floor(position.y / grid.cellSize);

        int range = (int)math.ceil(radius / grid.cellSize);

        int bestEnemy = -1;
        float bestDistSq = radiusSq;

        for (int gx = -range; gx <= range; gx++)
        {
            for (int gy = -range; gy <= range; gy++)
            {
                int hash = ((cellX + gx) * 73856093) + ((cellY + gy) * 19349663);

                NativeMultiHashMapIterator<int> it;
                int enemy;

                if (grid.cells.TryGetFirstValue(hash, out enemy, out it))
                {
                    do
                    {
                        float2 epos = positions[enemy];

                        float dx = epos.x - position.x;
                        float dy = epos.y - position.y;

                        float distSq = dx * dx + dy * dy;

                        if (distSq < bestDistSq)
                        {
                            bestDistSq = distSq;
                            bestEnemy = enemy;
                        }

                    } while (grid.cells.TryGetNextValue(out enemy, ref it));
                }
            }
        }

        return bestEnemy;
    }

    public int GetEnemiesInRadius(float2 position, float radius, NativeList<int> result)
    {
        lastFrameHandle.Complete();
        result.Clear();

        float radiusSq = radius * radius;

        int cellX = (int)math.floor(position.x / grid.cellSize);
        int cellY = (int)math.floor(position.y / grid.cellSize);

        int range = (int)math.ceil(radius / grid.cellSize);

        for (int gx = -range; gx <= range; gx++)
        {
            for (int gy = -range; gy <= range; gy++)
            {
                int hash = ((cellX + gx) * 73856093) + ((cellY + gy) * 19349663);

                NativeMultiHashMapIterator<int> it;
                int enemy;

                if (grid.cells.TryGetFirstValue(hash, out enemy, out it))
                {
                    do
                    {
                        float2 epos = positions[enemy];

                        float dx = epos.x - position.x;
                        float dy = epos.y - position.y;

                        float distSq = dx * dx + dy * dy;

                        if (distSq <= radiusSq)
                        {
                            result.Add(enemy);
                        }

                    } while (grid.cells.TryGetNextValue(out enemy, ref it));
                }
            }
        }

        return result.Length;
    }

    public int GetEnemiesInBox(float2 center,float2 halfSize,float rotationDegrees,NativeList<int> result)
    {
        lastFrameHandle.Complete();

        result.Clear();

        // AABB que engloba o quadrado rotacionado.
        float radians = math.radians(rotationDegrees);

        float cos = math.abs(math.cos(radians));
        float sin = math.abs(math.sin(radians));

        float2 extents = new float2(
            halfSize.x * cos + halfSize.y * sin,
            halfSize.x * sin + halfSize.y * cos
        );

        float2 min = center - extents;
        float2 max = center + extents;

        int minCellX = (int)math.floor(min.x / grid.cellSize);
        int maxCellX = (int)math.floor(max.x / grid.cellSize);

        int minCellY = (int)math.floor(min.y / grid.cellSize);
        int maxCellY = (int)math.floor(max.y / grid.cellSize);

        for (int x = minCellX; x <= maxCellX; x++)
        {
            for (int y = minCellY; y <= maxCellY; y++)
            {
                int hash =
                    (x * 73856093) +
                    (y * 19349663);

                NativeMultiHashMapIterator<int> it;
                int enemy;

                if (grid.cells.TryGetFirstValue(
                    hash,
                    out enemy,
                    out it))
                {
                    do
                    {
                        float2 enemyPos = positions[enemy];

                        if (IsPointInsideBox(
                            enemyPos,
                            center,
                            halfSize,
                            rotationDegrees))
                        {
                            result.Add(enemy);
                        }

                    } while (
                        grid.cells.TryGetNextValue(
                            out enemy,
                            ref it));
                }
            }
        }

        return result.Length;
    }

    public void SetBosonizerBounds(
     float2 center,
     float2 halfSize,
     float rotation)
    {
        bosonizerCenter = center;
        bosonizerHalfSize = halfSize;
        bosonizerRotation = rotation;
        bosonizerActive = 1;
    }

    public void DisableBosonizer()
    {
        bosonizerActive = 0;
    }
    void ApplyDamage()
    {
        bool applyBleed = false;
        float now = Time.time;

        if (now - lastBleedTickTime >= PlayerManager.instance.bleedCooldown)
        {
            lastBleedTickTime = now;
            applyBleed = true;
        }

        float2 playerPos = Game_Manager.instance.playerPos;
        float respawnDistanceFactor = 1;
        respawnDistanceFactor += Game_Manager.EasyPression() ? .5f : 0;

        for (int i = 0; i < enemyCount; i++)
        {
            float2 pos = positions[i];


            // --------- RESPAWN POR DISTÂNCIA ---------

            float distSq = math.lengthsq(pos - playerPos);
            if (distSq <= EnemyGlobals.RespawnDistanceSq*respawnDistanceFactor)
            {
                int bleedingFactor = bleedingFactors[i];
                bool hasBleed = applyBleed && bleedingFactor > 0;
                if (hasBleed)
                {
                    int bleedFactor = bleedingFactor;

                    float bleedDamage = bleedFactor * PlayerManager.instance.bleedDamage;

                    hp[i] -= bleedDamage;
                    damageTaken[i] += bleedDamage;
                    didCrit[i] = PlayerManager.instance.bleedIsCritical;
                }
                // --------- DAMAGE ---------

                float dmg = damageTaken[i];
                bool hasDirectDamage = dmg > 0;

                if (!hasDirectDamage && !hasBleed)
                    continue;

                int cellIndex = GetCellHash(pos);

                float lastTime = gridEffectCooldown[cellIndex];

                if (now - lastTime >= damageEffectCooldown)
                {
                    Vector2 hitPos = new Vector2(pos.x, pos.y);

                    enemyManagers[i].TakeDamageEffect(hitPos, dmg, didCrit[i]);
                    didCrit[i] = 0;

                    gridEffectCooldown[cellIndex] = now;
                }

                if (hp[i] <= 0)
                {
                    enemyManagers[i].Die();
                    RespawnEnemy(i);
                }

                damageTaken[i] = 0;
            }
            else if (enemyManagers[i] is not BossEnemy && isBosonized[i] == 0)
            {
                RespawnEnemy(i);
                continue;
            }
        }
    }


    void OnDestroy()
    {
        DisposeAll();
    }
}

public struct SpatialGrid
{
    public NativeMultiHashMap<int, int> cells;
    public float cellSize;

    public SpatialGrid(int capacity, float cellSize)
    {
        cells = new NativeMultiHashMap<int, int>(capacity, Allocator.Persistent);
        this.cellSize = cellSize;
    }

    public void Clear()
    {
        cells.Clear();
    }

    public void Dispose()
    {
        cells.Dispose();
    }
}
[BurstCompile]
public struct BuildGridJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<float2> positions;

    public NativeMultiHashMap<int, int>.ParallelWriter grid;

    public float cellSize;

    public void Execute(int index)
    {
        float2 pos = positions[index];

        int x = (int)math.floor(pos.x / cellSize);
        int y = (int)math.floor(pos.y / cellSize);

        int hash = (x * 73856093) + (y * 19349663);

        grid.Add(hash, index);
    }
}
[BurstCompile]
public struct MovementJob : IJobParallelFor
{
    public NativeArray<float2> positions;
    public NativeArray<float2> velocities;
    [ReadOnly] public NativeArray<float2> anchors;
    [ReadOnly] public NativeArray<byte> isFrozen;

    public NativeArray<float2> knockbackBuffer;

    [ReadOnly] public NativeArray<float> moveSpeeds;
    [ReadOnly] public NativeArray<byte> isBosonized;
    [ReadOnly] public NativeArray<float> occupyingSpaces;

    public byte bosonizerActive;
    public float2 bosonizerCenter;
    public float2 bosonizerHalfSize;
    public float bosonizerRotation;

    public float2 playerPos;
    public float deltaTime;
    public float knockbackDecay;

    public void Execute(int index)
    {
        if (isFrozen[index] == 1)
        {
            velocities[index] = float2.zero;
            knockbackBuffer[index] = float2.zero;
            return;
        }
        float2 pos = positions[index];
        float2 vel = velocities[index];

        float2 knock = knockbackBuffer[index];

        //float2 toPlayer = playerPos - pos;
        float2 target = playerPos + anchors[index];
        float2 toTarget = target - pos;
        if (math.lengthsq(toTarget) > 0.001f)
        {
            float2 dir = math.normalize(toTarget);
            float2 desiredVel = dir;

            vel = math.lerp(vel, desiredVel, 4f * deltaTime);
        }

        float speed = math.length(vel);

        if (speed > 1f)
            vel /= speed;

        float2 finalVel = vel * moveSpeeds[index] + knock;

        pos += finalVel * deltaTime;


        // =========================================================
        // PRENDER INIMIGO DENTRO DO BOSONIZER
        // =========================================================

        if (bosonizerActive == 1 &&
            isBosonized[index] == 1)
        {
            float radius = occupyingSpaces[index];

            // Mundo -> espaço local da box
            float radians = math.radians(-bosonizerRotation);

            float cos = math.cos(radians);
            float sin = math.sin(radians);

            float2 relative = pos - bosonizerCenter;

            float2 local;

            local.x =
                relative.x * cos -
                relative.y * sin;

            local.y =
                relative.x * sin +
                relative.y * cos;


            // Mantém o centro do inimigo dentro da box,
            // considerando o tamanho dele.
            float2 limit = bosonizerHalfSize - radius;

            limit = math.max(limit, float2.zero);

            local.x = math.clamp(
                local.x,
                -limit.x,
                limit.x
            );

            local.y = math.clamp(
                local.y,
                -limit.y,
                limit.y
            );


            // Espaço local -> mundo
            radians = math.radians(bosonizerRotation);

            cos = math.cos(radians);
            sin = math.sin(radians);

            pos.x =
                local.x * cos -
                local.y * sin +
                bosonizerCenter.x;

            pos.y =
                local.x * sin +
                local.y * cos +
                bosonizerCenter.y;
        }


        // =========================================================
        // DECAY DO KNOCKBACK
        // =========================================================

        knock *= 1f - knockbackDecay * deltaTime;

        knockbackBuffer[index] = knock;

        velocities[index] = vel;
        positions[index] = pos;
    }
}
[BurstCompile]
public struct SeparationJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<float2> positions;
    [ReadOnly] public NativeArray<float> spaces;

    [ReadOnly] public NativeMultiHashMap<int, int> grid;
    [ReadOnly] public NativeArray<byte> isFrozen;
    [ReadOnly] public NativeArray<byte> isBosonized;

    [ReadOnly] public NativeArray<float2> velocitiesRead;
    public NativeArray<float2> velocitiesWrite;

    [ReadOnly] public NativeArray<float2> knockbackBuffer;
    public NativeArray<float2> knockbackWrite;

    [ReadOnly] public NativeArray<byte> isBoss;

    public float cellSize;

    public void Execute(int index)
    {
        if (isFrozen[index] == 1)
        {
            velocitiesWrite[index] = float2.zero;
            knockbackWrite[index] = float2.zero;
            return;
        }

        if (isBosonized[index] == 1)
        {
            velocitiesWrite[index] = velocitiesRead[index];
            knockbackWrite[index] = knockbackBuffer[index];
            return;
        }
        float2 pos = positions[index];
        float mySpace = spaces[index];

        float2 push = float2.zero;
        float2 myKnock = knockbackBuffer[index];
        float2 propagatedKnock = float2.zero;

        bool boss = isBoss[index] == 1;

        int neighbors = 0;

        int x = (int)math.floor(pos.x / cellSize);
        int y = (int)math.floor(pos.y / cellSize);

        for (int gx = -1; gx <= 1; gx++)
            for (int gy = -1; gy <= 1; gy++)
            {
                int hash = ((x + gx) * 73856093) + ((y + gy) * 19349663);

                NativeMultiHashMapIterator<int> it;
                int other;

                if (grid.TryGetFirstValue(hash, out other, out it))
                {
                    do
                    {
                        if (other == index) continue;
                        if (isBosonized[other] == 1) continue;

                        float2 otherPos = positions[other];
                        float2 diff = pos - otherPos;

                        float distSq = math.lengthsq(diff);
                        float minDist = (mySpace + spaces[other]) * 1.2f;

                        float dist = math.sqrt(distSq);

                        if (dist < minDist && dist > 0.0001f)
                        {
                            float penetration = minDist - dist;

                            float2 dir = diff / dist;

                            push += dir * penetration;

                            neighbors++;

                            float2 otherKnock = knockbackBuffer[other];
                            float2 delta = otherKnock - myKnock;

                            propagatedKnock += delta * 0.25f;
                        }

                    } while (grid.TryGetNextValue(out other, ref it));
                }
            }

        if (neighbors > 0)
        {
            push /= neighbors;
            propagatedKnock /= neighbors;
        }

        //velocitiesWrite[index] = velocitiesRead[index] + push;// * 0.3f;

        //knockbackWrite[index] = myKnock + propagatedKnock;

        if (boss)
        {
            velocitiesWrite[index] = velocitiesRead[index]; // ignora push
            knockbackWrite[index] = myKnock;                // ignora knock propagado
        }
        else
        {
            velocitiesWrite[index] = velocitiesRead[index] + push;
            knockbackWrite[index] = myKnock + propagatedKnock;
        }
    }
}
[BurstCompile]
public struct FacingJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<float2> positions;
    [ReadOnly] public NativeArray<float> rotateDistances;

    public NativeArray<byte> facingDirections;

    public float playerX;

    public void Execute(int index)
    {
        float x = positions[index].x;
        float rotateDistance = rotateDistances[index];

        if (playerX > x + rotateDistance)
        {
            facingDirections[index] = 0;
        }
        else if (playerX < x - rotateDistance)
        {
            facingDirections[index] = 1;
        }
    }
}
[BurstCompile]
public struct ApplyTransformJob : IJobParallelForTransform
{
    [ReadOnly] public NativeArray<float2> positions;
    [ReadOnly] public NativeArray<byte> facingDirections;

    public void Execute(int index, TransformAccess transform)
    {
        float2 pos = positions[index];

        transform.position = new Vector3(
            pos.x,
            pos.y,
            transform.position.z
        );

        Vector3 s = transform.localScale;
        float absX = math.abs(s.x);
        s.x = facingDirections[index] == 0 ? absX : -absX;
        transform.localScale = s;
    }
}
///////// /////// //////// //////// //////// //// //// //// //// //// //// //// //// ////
///



