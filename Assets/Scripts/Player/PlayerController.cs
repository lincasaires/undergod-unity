using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;


    // Camada que é considerada chão para o jogador

    [Header("Other Stuff")]
    // Referência ao componente Rigidbody2D

    [HideInInspector] public Vector3 mousePos; // armazena a posição do mouse

    [Header("Movement Stuff")]
    [HideInInspector] public float moveInputHorizontal;
    [HideInInspector] public float moveInputVertical;
    public float acceleration = 1f;
    private float jumpInput;
    private float flyInput;


    [Header("Camera Stuff")]
    [SerializeField] private GameObject _cameraFollowGO;
    private CameraFollowObject _cameraFollowObject;
    private float _fallSpeedYDampingChangeThreshhold;

    [Header("Attack Stuff")]
    public GameObject slash;
    [SerializeField] private Animator slashAnim;
    public Animator slash2Anim;
    public BasicAttack _attack = new BasicAttack();



    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

    }

    void Start()
    {
        PlayerManager.instance.rb = GetComponent<Rigidbody2D>();
        PlayerManager.instance.anim = GetComponent<Animator>();

        _cameraFollowObject = _cameraFollowGO.GetComponent<CameraFollowObject>();
        _fallSpeedYDampingChangeThreshhold = CameraManager.instance._fallSpeedYDampingChangeThreshhold;

        slash.transform.localScale = new Vector3(slash.transform.localScale.x + PlayerManager.instance.playerAttributes.SwordRange / 40, slash.transform.localScale.y, 0f);

    }
    void FixedUpdate()
    {


        if (moveInputVertical < 0)
        {
            MoveVertical();
        }

        Move(moveInputHorizontal * (PlayerManager.instance.playerAttributes.MoveSpeed) * (acceleration), PlayerManager.instance.rb.velocity.y);
        CanReceiveDamage();
        WindResistanceY();
    }


    void Update()
    {
        Attack();
        //CastGhostTrails();
        moveInputHorizontal = Input.GetAxis("Horizontal");
        moveInputVertical = Input.GetAxis("Vertical");
        jumpInput = Input.GetAxis("Jump");
        flyInput = Input.GetAxis("Fly");
        CameraProccess();
    }
    private void LateUpdate()
    {
        CheckMovement(moveInputHorizontal);
    }

    #region Principal Functions

    public void Move(float directionX, float directionY)
    {
        // Move o jogador na horizontal
        Vector2 velocityDirection = Vector2.zero;
        velocityDirection.x = directionX;
        velocityDirection.y = directionY;
        PlayerManager.instance.rb.velocity = velocityDirection;
        PlayerManager.instance.anim.SetFloat("yVelocity", PlayerManager.instance.rb.velocity.y);
        PlayerManager.instance.anim.SetFloat("xVelocity", PlayerManager.instance.rb.velocity.x);

        Effector();
    }
    void MoveVertical()
    {
        Vector2 accelerationDirection = Vector2.zero;
        accelerationDirection.y = moveInputVertical * (PlayerManager.instance.playerAttributes.MoveSpeed) * acceleration;
        if (PlayerManager.instance.rb.velocity.y <= PlayerManager.instance.maxFlySpeed)
        {

                PlayerManager.instance.rb.AddForce(accelerationDirection);
        }


    }


    [SerializeField] private float maxFallSpeed = 700f;



    private void WindResistanceY()
    {
        Vector2 velocity = PlayerManager.instance.rb.velocity;

        if (velocity.y < -maxFallSpeed)
        {
            velocity.y = -maxFallSpeed;
            PlayerManager.instance.rb.velocity = velocity;
        }
    }

void Effector()
    {


       
        if (transform.position.y <= (PlayerManager.instance.minAltitude - Mathf.Pow(Game_Manager.instance.elapsedTime,2)))
        {
            float upwardForce = ((PlayerManager.instance.minAltitude) - transform.position.y); // A força para empurrar o jogador para baixo
            if (transform.position.y <= PlayerManager.instance.minAltitude - 100f)
            {
                upwardForce += PlayerManager.instance.rb.velocity.y < 0 ? -PlayerManager.instance.rb.velocity.y : 0f;

            }
            // Aplica uma força para empurrar o jogador para baixo
            PlayerManager.instance.rb.AddForce(Vector2.up * upwardForce, ForceMode2D.Force);
        }

    }



    void Attack()
    {
        if ((Input.GetKey(KeyCode.Mouse0) || Game_Manager.instance.swordAutoAttack) && Game_Manager.instance.elapsedTime > 3)
        {
            Slash.instance.UpdateSlashAngle();
            if (PlayerManager.instance.canAttack)
            {
                // Inicia um novo ataque
                PlayerManager.instance.isAttacking = true;
                PlayerManager.instance.canAttack = false;
                ExecuteAttack();
                //CardSkillFunctions.instance.ShootBullet(PlayerManager.instance.numOfBullets);
                PlayerManager.instance.timeBtwAttack = PlayerManager.instance.basicAttackCooldown;
            }
            else
            {

                // Verifica se o tempo de recarga terminou
                if (PlayerManager.instance.timeBtwAttack <= 0)
                {
                    PlayerManager.instance.canAttack = true;

                }
            }
        }
        else
        {
            PlayerManager.instance.isAttacking = false;
        }
        // Atualiza o contador de tempo para o tempo de recarga
        PlayerManager.instance.timeBtwAttack -= Time.deltaTime;
    }


    //[HideInInspector]public int pad = 0;

    void CameraProccess()
    {
        //if we are falling pass certain speed threshhold
        if (PlayerManager.instance.rb.velocity.y < _fallSpeedYDampingChangeThreshhold && !CameraManager.instance.IsLerpingYDamping && !CameraManager.instance.LerpedFromPlayerFalling)
        {
            CameraManager.instance.LerpYDamping(true);
        }

        //if we are standing still or moving up
        if (PlayerManager.instance.rb.velocity.y >= 0f && !CameraManager.instance.IsLerpingYDamping && CameraManager.instance.LerpedFromPlayerFalling)
        {
            //reset
            CameraManager.instance.LerpedFromPlayerFalling = false;

            CameraManager.instance.LerpYDamping(false);
        }

        //Camera Shake Stuff
        if (CameraManager.instance._shakeCameraTimer > 0)
        {
            CameraManager.instance._shakeCameraTimer -= Time.deltaTime;
        }
        else
        {
            CameraManager.instance._cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 0f;
        }
    }

    #endregion

    #region Auxiliary Functions

    public void PlayerDie()
    {
        if ((Game_Manager.instance.playerCurrentHp <= 0) || UndestructableGameManager.instance.forcePlayerDie)
        {
            Game_Manager.instance.playerCurrentHp = 0;
            if (GotASecondChance() && !UndestructableGameManager.instance.forcePlayerDie)
            {
                float hpToRegen = PlayerManager.instance.playerAttributes.Health * 0.1f;

                Game_Manager.instance.playerCurrentHp += hpToRegen;
                LifeBarManager.instance.UpdateLifeBar(false);
                PlayerManager.instance.UpdateFuryDamage();
                PlayerManager.instance.secondChancePercentage -= 100f;
                PlayerManager.instance.secondChancePercentage = PlayerManager.instance.secondChancePercentage < 0 ? 0 : PlayerManager.instance.secondChancePercentage;
            }
            else
            {
                StartCoroutine(PlayerDieCoroutine());
            }

        }

    }

    private bool GotASecondChance()
    {
        return PlayerManager.instance.secondChancePercentage > 0 && Random.Range(0, 101) < PlayerManager.instance.secondChancePercentage;
    }
    private IEnumerator PlayerDieCoroutine()
    {
        UndestructableGameManager.instance.qntTries++;
        //PlayerManager.instance.IncreaseBerserkTime(PlayerManager.instance.playerAttributes.ExtraBerserkWrathfulPerLevel);
        LifeBarManager.instance.inicialBerserkTime = PlayerManager.instance.berserkTime;
        PlayerManager.instance.berserkTimeCountdown = PlayerManager.instance.berserkTime;
        PlayerManager.instance.isBerserkMode = true;
        CardUIAnimation.instance.cardObj.SetActive(false);
        PlayerManager.instance.anim.Play(PlayerManager.instance.anim.GetCurrentAnimatorStateInfo(2).fullPathHash, 2, 0f);
        PlayerManager.instance.anim.SetLayerWeight(2, 1);
        //LifeBarManager.instance.CleanBarrierBar();
        PlayerManager.instance.berserkTime = UndestructableGameManager.instance.forcePlayerDie ? 0 : PlayerManager.instance.berserkTime;
        yield return new WaitForSeconds(PlayerManager.instance.berserkTime);
        if (PlayerManager.instance.canDie)
        {
            OldSoundManager.Play2DSound(OldSoundManager.Sound.PlayerDie, OldSoundManager.Volume.EffectVolume, true);
            ParticleSystem ps;
            PlayerManager.instance.isDead = true;
            MouseCursor.instance.SetCursor(MouseCursor.instance.arrowCursor);
            PlayerManager.instance.IncreaseReceiveDamageCooldown(float.MaxValue);
            PlayerManager.instance.timeAliveScore = PlayerManager.GetTimeAlive();
            PlayerManager.instance.playerAttributes.souls += PlayerManager.instance.GetSoulReward();


            Game_Manager.instance.LoadTryAgainCanvas();
            ps = Instantiate(PlayerManager.instance.dieEffect, transform.position, transform.rotation).GetComponent<ParticleSystem>();
            ps.Play();
            CameraManager.instance._cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 0;

            StartCoroutine(StopTime(0.1f, 10f));
            DataManager.instance.SaveGame();
            gameObject.SetActive(false);
            Destroy(ps.gameObject, ps.main.duration);
        }
    }



    public void CastGhostTrails()
    {
        foreach (CastGhostTrail gt in PlayerManager.instance.ghostTrailEmiters)
        {
            if (gt.gameObject.activeInHierarchy)
            {
                gt.CastShadowTrail();

            }
        }
    }


    public void ManagePlayerLevel()
    {
        int tempPlayerLevel = PlayerManager.instance.tempPlayerLevel;

        if (tempPlayerLevel <= PlayerAttributes.MaxLevel)
        {
            float xpToNextLevel = GetXpRequiredToNextLevel(tempPlayerLevel);

            LevelBarManager.instance.UpdateLevelBar(PlayerManager.instance.playerXp / xpToNextLevel);
            LevelBarManager.instance.UpdateLevelBarText();
            if (PlayerManager.instance.playerXp >= xpToNextLevel)
            {
                PlayerManager.instance.tempPlayerLevel++;
                PlayerManager.instance.playerXp -= xpToNextLevel;

                if (PlayerManager.instance.doubleLevel)
                {
                    CardSkillFunctions.instance.ExtraLevelUp();
                }
            }
        }
    }



    public float GetXpRequiredToNextLevel(int currentLevel)
    {
        float factor = currentLevel;



        float xpRequired = currentLevel switch
        {
            < 100 => 1000,
            < 300 => factor * (factor / 2),
            < 500 => factor * (factor / 1.5f),
            < 800 => factor * factor,
            < 1600 => factor * factor * 2f,
            _ => factor * factor * 100
        };

        return xpRequired;
    }



    public bool CanReceiveDamage()
    {
        if (PlayerManager.instance.receiveDmgCooldown > 0)
        {
            PlayerManager.instance.receiveDmgCooldown -= Time.deltaTime;

        }
        if (PlayerManager.instance.receiveDmgCooldown > 0 || !PlayerManager.instance.isVulnerable || PlayerManager.instance.isBerserkMode || PlayerManager.instance.isDashing || PlayerManager.instance.isBlinking)
        {
            PlayerManager.instance.takeDamageCollider.SetActive(false);
            return false;
        }
        else
        {//
            PlayerManager.instance.takeDamageCollider.SetActive(true);
            return true;
        }
    }
    public bool Evade()
    {
        if (PlayerManager.instance.evasionChance > 0)
        {
            int divisor = Game_Manager.instance.rageLevel > 0 ? 2 : 1;
            if (Random.value < (PlayerManager.instance.evasionChance / divisor))
            {
                Debug.Log("Evaded");
                return true;
            }
        }
        return false;
    }
    public void TurnInvulnerability(float delayTime, bool turnOn)
    {
        if (PlayerManager.instance.isVulnerable != !turnOn)
        {
            StartCoroutine(TurnInvulnerableCoroutine(delayTime, !turnOn));
        }
    }
    private IEnumerator TurnInvulnerableCoroutine(float delayTime, bool turnOn)
    {
        //PlayerManager.instance.IncreaseReceiveDamageCooldown(delayTime);
        yield return new WaitForSeconds(delayTime);
        PlayerManager.instance.isVulnerable = turnOn;
    }

    void MouseFlip()
    {
        if (CheckMousePositionX() == -1 && PlayerManager.instance.isFacingRight)
        {
            Turn();

        }
        else if (CheckMousePositionX() == 1 && !PlayerManager.instance.isFacingRight)
        {
            Turn();
        }
    }

    void ExecuteAttack()
    {
        if (PlayerManager.instance.swordHitCount++ > PlayerManager.instance.swordMaxHitCount)
        {
            PlayerManager.instance.swordHitCount = 0;
        }
        PlayerManager.instance.UpdateSwordSlashDamage();

        OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerAttack, OldSoundManager.Volume.EffectVolume, transform.position);
        MouseFlip();
        SwordScript.instance.Attack();
        slashAnim.SetTrigger("Attack");
        slash2Anim.SetTrigger("Attack");


        _attack.Attack(PlayerManager.instance.anim, mousePos.x - gameObject.transform.position.x, mousePos.y - gameObject.transform.position.y);
    }



    float CheckMousePositionX()
    {
        float margin = PlayerManager.instance.isAttacking ? 0f : 20f;
        mousePos = Game_Manager.instance.mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f; // z = 0 para que a posição fique no plano XY 
        if (mousePos.x > gameObject.transform.position.x + margin)
            return 1;
        else if (mousePos.x < gameObject.transform.position.x - margin)
            return -1;
        return 0;
    }

    // Verifica se o jogador está correndo e vira o personagem
    void CheckMovement(float moving)
    {

        if (PlayerManager.instance.isFacingRight && CheckMousePositionX() == -1)
        {
            Turn();
        }
        if (!PlayerManager.instance.isFacingRight && CheckMousePositionX() == 1)
        {
            Turn();
        }
    }


    private void Turn()
    {
        if (PlayerManager.instance.isFacingRight)
        {
            Vector3 rotator = new Vector3(0f, 180f, gameObject.transform.rotation.z);
            gameObject.transform.rotation = Quaternion.Euler(rotator);
            PlayerManager.instance.isFacingRight = !PlayerManager.instance.isFacingRight;
            _cameraFollowObject.CallTurn();
        }
        else
        {
            Vector3 rotator = new Vector3(0f, 0f, gameObject.transform.rotation.z);
            gameObject.transform.rotation = Quaternion.Euler(rotator);
            PlayerManager.instance.isFacingRight = !PlayerManager.instance.isFacingRight;
            _cameraFollowObject.CallTurn();
        }
    }


    #endregion

    private IEnumerator StopTime(float timeVelocity, float timeBackCooldown)
    {
        Time.timeScale = timeVelocity; // pausa o tempo
        while (Time.timeScale < 1f)
        {
            Time.timeScale += 1f * Time.deltaTime;
            yield return null;
        }

    }

}
