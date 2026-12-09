using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss8_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private GameObject lightningBoltObj;
    private Transform player;

    [SerializeField] private UnityEngine.Rendering.Universal.Light2D bossLight;
    private bool isChargingLight = false;
    private LTDescr currentLightTween;


    private float lightningBoltCooldownCountdown = 5f;
    public float lightningBoltCooldown = 5f;
    public float changeAnchorCountdown = 5f;

    private float inicialHp = 0;
    private bool isRaged = false;




    void Start()
    {

        player = Game_Manager.instance.player.transform;
        bossLight.intensity = 0f;
        lightningBoltCooldownCountdown = lightningBoltCooldown;
        inicialHp = enemyManager.GetCurrentHP();

    }

    // Update is called once per frame
    void Update()
    {
        lightningBoltCooldownCountdown -= Time.deltaTime;

        // Inicia o brilho quando faltar menos de 2 segundos
        if (!isChargingLight && lightningBoltCooldownCountdown <= 2f)
        {
            SoundManager.Play(SoundId.BossCastLightning, Utils.GetPositionBetween(player.transform.position, transform.position, 0.1f));
            isChargingLight = true;

            currentLightTween?.cancel(gameObject);

            currentLightTween = LeanTween.value(
                gameObject,
                bossLight.intensity,
                2f,
                2f)
            .setOnUpdate((float value) =>
            {
                if (bossLight != null)
                    bossLight.intensity = value;
            });
        }

        if (lightningBoltCooldownCountdown <= 0f)
        {
            CastLightningBolt();

            lightningBoltCooldownCountdown = lightningBoltCooldown;
            isChargingLight = false;
        }

        ChangeAnchor();
    }
    private void LateUpdate()
    {
        if (!isRaged && enemyManager.GetCurrentHP() <= inicialHp / 2)
        {
            isRaged = true;
            Debug.Log("Boss8 rage activated!");
            lightningBoltCooldown /= 2;
        }
    }
    void ChangeAnchor()
    {
        changeAnchorCountdown += Time.deltaTime;
        if (changeAnchorCountdown >= 5)
        {
            //enemyManager.anchorFromTarget = Random.insideUnitCircle * Random.Range(300, 600);
            changeAnchorCountdown = 0f;

        }
    }



    void CastLightningBolt()
    {
        OldSoundManager.PlaySound(
            OldSoundManager.Sound.LightningBolt,
            OldSoundManager.Volume.EffectVolume,
            Game_Manager.instance.player.transform.position);

        float errorMargin = Random.Range(-50, 50);

        Instantiate(
            lightningBoltObj,
            new Vector2(player.position.x + errorMargin, player.position.y),
            Quaternion.identity);

        // Apaga rapidamente após lançar o raio
        currentLightTween?.cancel(gameObject);

        currentLightTween = LeanTween.value(
            gameObject,
            bossLight.intensity,
            0f,
            0.5f)
        .setOnUpdate((float value) =>
        {
            if (bossLight != null)
                bossLight.intensity = value;
        });
    }

}
