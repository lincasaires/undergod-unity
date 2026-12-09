using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityCardActivator : MonoBehaviour
{
    public float moveSpeed = 50f;
    public bool followPlayer = true;
    public bool updatePosition = true;
    public Collider2D itemCollider;
    public GameObject seta;
    public float setaRadius = 20;
    public Vector3 originalSetaSize;


    private void Awake()
    {
        originalSetaSize = seta.transform.localScale;
    }

    private void OnEnable()
    {
        seta.transform.localScale = originalSetaSize;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (itemCollider.isActiveAndEnabled && other.CompareTag("Player"))
        {
            itemCollider.enabled = false;
            //PlayerManager.instance.cardsBonus += 1;
            //CardUIAnimation.instance.qntCardsText.text = "x" + (PlayerManager.instance.cardsBonus + 1).ToString();
            OldSoundManager.PlaySound(OldSoundManager.Sound.ItemTaken, OldSoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position);
            AllPlayerSkills.instance.EnableRandomSkillOnce();

            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (followPlayer)
            Move();
    }
    private void Update()
    {
        UpdateSetaPos();
        UpdateSetaSize();
    }
    private void LateUpdate()
    {
        //DestroyWhenCondition();
        if (updatePosition)
        {
            UpdatePositionX();

        }
    }

    void Move()
    {
        Vector2 direction;

        direction = Game_Manager.instance.player.transform.position - transform.position;
        direction += Random.insideUnitCircle * 200f; // Adiciona variação aleatória ao vetor direção
        direction.Normalize();
        GetComponent<Rigidbody2D>().AddForce(direction * moveSpeed);
        //Effector();


    }
    public void UpdatePositionX()
    {
        float distanceXFromPlayer;
        distanceXFromPlayer = transform.position.x - Game_Manager.instance.player.transform.position.x;
        if (Mathf.Abs(distanceXFromPlayer) >= 415)
        {
            if (distanceXFromPlayer >= 0)
            {
                transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + 280f, transform.position.y);
            }
            else
            {
                transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + -280f, transform.position.y);
            }

        }
    }
    public void UpdatePosition()
    {
        float distanceFromPlayer = Vector2.Distance(transform.position, Game_Manager.instance.player.transform.position);
        //distanceYFromPlayer = transform.position.x - Game_Manager.instance.player.transform.position.x;
        if (Mathf.Abs(distanceFromPlayer) >= 415)
        {
            if (distanceFromPlayer >= 0)
            {
                transform.position = Game_Manager.instance.player.transform.position + (transform.position - Game_Manager.instance.player.transform.position) / 2;//ponto entre player e carta
            }
            else
            {
                transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + -280f, transform.position.y);
            }

        }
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

    void DestroyWhenCondition()
    {
        if (PlayerManager.instance.isBerserkMode || !Game_Manager.instance.canOpenCardsMenu)
        {
            Destroy(gameObject);
        }
    }

    //void Effector()
    //{
    //    if (transform.position.y >= PlayerManager.instance.maxAltitude)
    //    {
    //        float downwardForce = (transform.position.y - PlayerManager.instance.maxAltitude) / 10;

    //        transform.GetComponent<Rigidbody2D>().AddForce(Vector2.down * downwardForce, ForceMode2D.Force);
    //    }

    //    if (transform.position.y <= PlayerManager.instance.minAltitude)
    //    {
    //        float upwardForce = (PlayerManager.instance.minAltitude - transform.position.y) / 10;

    //        transform.GetComponent<Rigidbody2D>().AddForce(Vector2.up * upwardForce, ForceMode2D.Force);
    //    }
    //}
}
