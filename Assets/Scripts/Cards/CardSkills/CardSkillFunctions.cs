using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSkillFunctions : MonoBehaviour
{
    public static CardSkillFunctions instance;

    public Vector2 lastBombSpawnPosition;


    void Awake(){
        if (instance == null){
            instance = this;
        }
    }
    void Start(){
        lastBombSpawnPosition = Game_Manager.instance.player.transform.position;
        //PlayerManager.instance.bloodCollector.SetActive(false);
    }

    private void LateUpdate() {
        SpawnBomb(Game_Manager.instance.player.transform.position);
        SpamLightningBolt();
    }

#region StormBringer Build
    public void CastLightningBoltOnChance(Vector2 position, float chance, bool force = false)
    {
        if(chance > 0 && Random.value <= chance){

            GameObject lightningBolt = LightningBoltPool.instance.GetPooledLightningBolt(LightningBoltPool.instance.GetLightningSide(position.x),force);
            if(lightningBolt != null){
                lightningBolt.transform.position = position;
                lightningBolt.SetActive(true);
            }
        }
    }

    public void SpamLightningBolt(){
        if(PlayerManager.instance.canSpamLightningBolt){
            PlayerManager.instance.canSpamLightningBolt=false;
            float distanceXFromPlayer = 150f;
            distanceXFromPlayer = Random.Range(distanceXFromPlayer,-distanceXFromPlayer);
            Vector2 position = new Vector2(Game_Manager.instance.player.transform.position.x + distanceXFromPlayer, 0f);
            StartCoroutine(SpamLightningBoltCoroutine(position));

        }
    }
    private IEnumerator SpamLightningBoltCoroutine(Vector2 position)
    {
        GameObject lightningBolt = LightningBoltPool.instance.GetPooledLightningBolt(LightningBoltPool.instance.GetLightningSide(position.x),false);
        if(lightningBolt != null){
            lightningBolt.transform.position = position;
            lightningBolt.SetActive(true);
        }
        yield return new WaitForSeconds(Random.Range(.5f, 1.5f));
        PlayerManager.instance.canSpamLightningBolt = true;
        
    }
    public void CastExtraLightningBolt(GameObject player){
        Vector3 position = new Vector2(PlayerController.instance.mousePos.x,0);
        float delay = 0f;
        float delayIncrement = .5f;
        float distance = 25f;
        float posSignal = (position.x - player.transform.position.x) > 0 ? 1 : -1;

        for(int i = 0; i < PlayerManager.instance.numOfLightningBolt; i++){
            position.x += distance * posSignal;///
            delay += delayIncrement;
            StartCoroutine(CastExtraLightningBoltCoroutine(position, delay));

        }
    }

    private IEnumerator CastExtraLightningBoltCoroutine(Vector3 position, float delay){

        yield return new WaitForSeconds(delay);

        GameObject lightningBolt = LightningBoltPool.instance.GetPooledLightningBolt(LightningBoltPool.instance.GetLightningSide(position.x),false);
        if(lightningBolt != null){
            lightningBolt.transform.position = position;
            lightningBolt.SetActive(true);
        }
    }
#endregion
#region BomberBuild
    public void CastExplosionOnChance(Vector2 position, float chance, bool force = false)
    {
        if(chance > 0 && Random.value <= chance){
            GameObject explosion = ExplosionPool.instance.GetPooledExplosion(force);
            if(explosion != null){
                explosion.transform.position = position;
                explosion.SetActive(true);
            }
        }
    }

    const float SpawnBombDistance = 50f;
    public void SpawnBomb(Vector2 playerPos){
        if(PlayerManager.instance.spawnBomb)
        {
            float distance = Vector2.Distance(playerPos,lastBombSpawnPosition);

            if(distance >= SpawnBombDistance){
                lastBombSpawnPosition = playerPos;
                SpawnBombAt(playerPos);
            }
        }
    }

    public void SpawnBombAt(Vector2 playerPos){
        GameObject bomb = MissilePool.instance.GetPooledMissile();
        if(bomb != null){
            bomb.GetComponent<MissileActivator>().isTeleGuided = false;
                bomb.transform.position = playerPos;
                
                bomb.SetActive(true);             
        }
    }
#endregion
#region RazorMaster Build
    public void CastShurikenOnChance(Vector2 position, float chance){
        if(PlayerManager.instance.deadEnemyCastPentagramChance > 0 
        && Random.value <= chance
        && ShurikenStandingActivator.qntEnabled <= PlayerManager.instance.deadEnemyPentagramLimit){
            GameObject shuriken = ShurikenPool.instance.GetpooledShuriken();
            if(shuriken != null){
                shuriken.transform.position = position;
                shuriken.SetActive(true);
            }
        }
    }
#endregion

#region RenewerBuild
    public void LifeStealOnChance(){
        if(PlayerManager.instance.lifeStealChance > 0 && Random.value <= PlayerManager.instance.lifeStealChance && Game_Manager.instance.playerCurrentHp < PlayerManager.instance.playerAttributes.Health && !PlayerManager.instance.isBerserkMode){
            if(PlayerManager.instance.isVulnerable){
                Game_Manager.instance.playerCurrentHp += PlayerManager.instance.lifeStealEffectivity;
            }
            else{
                Game_Manager.instance.playerCurrentHp += PlayerManager.instance.lifeStealEffectivity/10;
            }
            LifeBarManager.instance.UpdateLifeBar(false);
        }
    }
#endregion

#region Quaker Build  
    public void ShockWaveOnChance(float chance){
        if(chance >0 && Random.value <= chance){
            CastShockWave.instance.Activate();
        }
    }
    public bool ShockWaveCloseEnemyOnChance(){
        if(PlayerManager.instance.shockWaveEnemyCloseChance >0 && Random.value <= PlayerManager.instance.shockWaveEnemyCloseChance){
            CastShockWave.instance.Activate();
            return true;
        }
        return false;
    }
#endregion
#region Immortal Build
    public void RechargeBarrier(float damageToTake){
        if(PlayerManager.instance.canRechargeBarrier && Game_Manager.instance.playerCurrentHp - damageToTake > 0){
            PlayerManager.instance.barrier++;
            PlayerEffectManager.instance.AddBarrier();
            LifeBarManager.instance.UpdateBarrierBar(1);
            //ExtraInfoManager.instance.UpdateGuardianAngelText();
        }
    }
#endregion
#region SharpShooter Build
    public void ShootBullet(int numOfBullets){
        if(numOfBullets > 0){
            for(int i=1; i<= numOfBullets; i++){

                float speed = Random.Range(100f,200f);
                float angle = Random.Range(-10f, 10f);
                float angleRad = angle * Mathf.Deg2Rad;
                GameObject bullet = BulletPool.instance.GetPooledBullet();
                if(bullet != null){
                        //PlayerController.instance.ThrowPlayerUp();
                        bullet.transform.position = Game_Manager.instance.player.transform.position;
                        bullet.SetActive(true);
                        OldSoundManager.PlaySound(OldSoundManager.Sound.BulletLaunch, OldSoundManager.Volume.EffectVolume, bullet.transform.position);
                        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
                        
                        Vector2 direction = (PlayerController.instance.mousePos - bullet.transform.position).normalized;
                        Vector2 finalDirection = new Vector2(
                        direction.x * Mathf.Cos(angleRad) - direction.y * Mathf.Sin(angleRad),
                        direction.x * Mathf.Sin(angleRad) + direction.y * Mathf.Cos(angleRad)
                        ).normalized;

                        bulletRb.velocity = finalDirection * speed;
                }
            }
        }
    }
#endregion
#region  Berserker Build
    //public float FuryDamage(){

    //    return PlayerManager.instance.GetPlayerBaseDmg() * PlayerManager.instance.PercentageOfHealthLost();
    //}
#endregion
#region Grinder Build
    public void ExtraLevelUp(){
        StartCoroutine(ExtraLevelUpCoroutine());
    }

    private IEnumerator ExtraLevelUpCoroutine(){
        yield return new WaitForSeconds(.6f);

        PlayerManager.instance.tempPlayerLevel++;
        //PlayerManager.instance.playerAttributes.playerLvl++;

        GameObject levelUpPopupObj = LevelUpPool.instance.GetPooledLevelUpPopup();
        if(levelUpPopupObj != null){
            levelUpPopupObj.transform.position = Game_Manager.instance.player.transform.position;
            levelUpPopupObj.SetActive(true);
        }
    }
    #endregion
#region InfernoWings Build

#endregion

#region Vampire Build
    public void EnableBloodCollector(float attractionForce)
    {
        PlayerManager.instance.bloodAttractionForce += attractionForce; //PlayerManager.instance.bloodCollector.gameObject.GetComponentInChildren<ParticleSystemForceField>().gravity
        PlayerManager.instance.bloodCollector.SetActive(true);
    }
    public void IncreaseBloodCollectorRadius(float value)
    {
        PlayerManager.instance.bloodCollector.GetComponentInChildren<ParticleSystemForceField>().endRange += value;
    }
    public void IncreaseBloodCollectorStrength(float value)
    {
        PlayerManager.instance.bloodAttractionForce += value;
        PlayerManager.instance.bloodCollector.gameObject.GetComponentInChildren<ParticleSystemForceField>().gravity= PlayerManager.instance.bloodAttractionForce;
    }

    #endregion

    #region CrystalSpine Build

    #endregion

    #region Obliterate Build


    public void CastObliterateSkill(Vector2 startPos,Vector2 endPos)
    {
        ShootObliterateProjectile(startPos,endPos);
        CastObliterateExplosion(endPos);


    }
    public void CastObliterateSkillOnChance(Vector2 startPos,Vector2 endPos, float chance)
    {
        if (chance > 0 && Random.value <= chance)
        {
            CastObliterateSkill(startPos,endPos);
        }
    }

    private void ShootObliterateProjectile(Vector2 startPos,Vector2 endPos)
    {
        GameObject obliterateProjectile;

        obliterateProjectile = Instantiate<GameObject>(PlayerManager.instance.obliterateProjectile, startPos, Quaternion.identity);
        obliterateProjectile.GetComponent<ObliterateProjectileActivator>().targetPosition = endPos;
        obliterateProjectile.SetActive(true);
    }
    private void CastObliterateExplosion(Vector2 pos)
    {
        GameObject obliterateExplosion;
      
        obliterateExplosion = Instantiate<GameObject>(PlayerManager.instance.obliterateExplosion, pos, Quaternion.identity);
        
        CameraManager.instance.ShakeCamera(20, 0.09f, false);
        obliterateExplosion.SetActive(true);

    }

    
    #endregion
}
