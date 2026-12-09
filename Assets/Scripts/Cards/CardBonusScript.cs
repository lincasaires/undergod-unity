using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardBonusScript : MonoBehaviour
{
    public float moveSpeed = 50f;
    public float radiusFromPlayer = 20f;
    public float speedByDistance = 0.1f;
    public bool followPlayer = true;
    public bool updatePosition = true;
    public Collider2D itemCollider;
    public Rigidbody2D rb;
    public GameObject seta;
    public float setaRadius = 20;
    public Vector3 originalSetaSize;
    private Vector2 currentVelocity;
    private Vector3 targetPos = Vector3.zero;
    private float macroTimer = 0f;
    private Vector3 anchorFromPlayer = Vector3.zero;


    private void Awake()
    {
        originalSetaSize = seta.transform.localScale;
    }
    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        anchorFromPlayer = GetRandomPointInsideCircle(radiusFromPlayer);
    }

    private void OnEnable()
    {
        seta.transform.localScale = originalSetaSize;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        
        if(itemCollider.isActiveAndEnabled && other.CompareTag("Player")){
            itemCollider.enabled = false;
            PlayerManager.instance.takenCardsBonus += 1;
            CardUIAnimation.instance.qntCardsText.text = "x" + (PlayerManager.instance.takenCardsBonus+1).ToString();
            OldSoundManager.PlaySound(OldSoundManager.Sound.ItemTaken, OldSoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position);
            Destroy(gameObject);
        }
    }

    private void FixedUpdate() {
        if(followPlayer)
            Move();
    }
    private void Update()
    {
            UpdateSetaPos();
    }
    private void LateUpdate() {
        MacroUpdate(0.5f);
    }

    private void MacroUpdate(float delay)
    {
        macroTimer += Time.deltaTime;
        if (macroTimer > delay)
        {
            macroTimer = 0;

            UpdateSetaSize();
            UpdatePositionX();
            UpdateTargetPosition();
        }
        DestroyWhenCondition();


    }

    void Move()
    {
        Vector2 direction = targetPos - transform.position;

        float smoothTime = 1f;
        direction = Vector2.SmoothDamp((Vector2)transform.forward, direction.normalized, ref currentVelocity, smoothTime);
        float velocity = GetVelocity() + GetVelocityByTime();


        direction.Normalize();
        rb.velocity = direction * velocity;


    }

    private Vector2 GetRandomPointAround(Vector2 center, float radius)
    {
        Vector2 randomPoint = Random.insideUnitCircle * radius; 
        randomPoint += center; 
        return randomPoint; 
    }
    
    private Vector2 GetRandomPointInsideCircle(float radius)
    {
        Vector2 randomPoint = Random.insideUnitCircle * radius;  
        return randomPoint; 
    }

        private float GetVelocityByTime()
    {
        return Vector2.Distance(Game_Manager.instance.player.transform.position, transform.position) * speedByDistance;
    }

    private float GetVelocity()
    {
        return moveSpeed * PlayerManager.instance.goldenCardAttractor;
    }

    public void UpdatePositionX(){
        if (updatePosition)
        {
            float distanceXFromPlayer;
            distanceXFromPlayer = transform.position.x - Game_Manager.instance.player.transform.position.x;
            if(Mathf.Abs(distanceXFromPlayer) >=415){
                if(distanceXFromPlayer >= 0){
                    transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + 280f, transform.position.y);
                }
                else{
                    transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + -280f, transform.position.y);
                }

            }

        }
    }
    public void UpdatePosition(){
        float distanceFromPlayer = Vector2.Distance(transform.position, Game_Manager.instance.player.transform.position);
        //distanceYFromPlayer = transform.position.x - Game_Manager.instance.player.transform.position.x;
        if(Mathf.Abs(distanceFromPlayer) >=415){
            if(distanceFromPlayer >= 0){
                transform.position = Game_Manager.instance.player.transform.position +(transform.position - Game_Manager.instance.player.transform.position)/2;//ponto entre player e carta
            }
            else{
                transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + -280f, transform.position.y);
            }

        }
    }

    private void UpdateTargetPosition()
    {
        targetPos = Game_Manager.instance.player.transform.position + anchorFromPlayer;
    }
    private void UpdateSetaPos()
    {
        Transform arrow = seta.transform;
        Transform card = transform;
        Transform player = Game_Manager.instance.player.transform;
        float radius = setaRadius;

        Vector2 directionToCard = card.position - player.position;
        Vector2 directionToArrow = arrow.position - player.position;
        float distanceToArrow = directionToArrow.magnitude;

        //if (distanceToArrow >= radius)
        //{
        Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, directionToCard);
        arrow.rotation = targetRotation;
        arrow.position = new Vector2(player.position.x, player.position.y) + directionToCard.normalized * radius;
        //}
    }

    private void UpdateSetaSize()
    {
        Transform arrow = seta.transform;
        Transform card = transform;
        Transform player = Game_Manager.instance.player.transform;
        float distance = Vector3.Distance(card.position, player.position);

        if (distance < 200)
        {
            arrow.localScale = originalSetaSize * 1.6f;
        }
        else if (distance < 400)
        {
            arrow.localScale = originalSetaSize * 1.4f;
        }
        else if (distance < 600)
        {
            arrow.localScale = originalSetaSize * 1.2f;
        }
        else
        {
            arrow.localScale = originalSetaSize;
        }
    }

    void DestroyWhenCondition(){
        if(PlayerManager.instance.isBerserkMode || !Game_Manager.instance.canOpenCardsMenu){
            Destroy(gameObject);
        }
    }

    //void Effector()
    //{
    //    if (transform.position.y >= PlayerManager.instance.maxAltitude)
    //    {
    //        float downwardForce = (transform.position.y - PlayerManager.instance.maxAltitude)/10; 
            
    //        transform.GetComponent<Rigidbody2D>().AddForce(Vector2.down * downwardForce, ForceMode2D.Force);
    //    }

    //    if (transform.position.y <= PlayerManager.instance.minAltitude)
    //    {
    //        float upwardForce = (PlayerManager.instance.minAltitude - transform.position.y)/10; 
  
    //        transform.GetComponent<Rigidbody2D>().AddForce(Vector2.up * upwardForce, ForceMode2D.Force);
    //    }
    //}
}
