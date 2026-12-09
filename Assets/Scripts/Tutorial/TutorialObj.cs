using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialObj : MonoBehaviour
{
    [TextArea]
    public string tutorialText;
    [TextArea]
    public string tutorialTextBr;
    public bool isTheLastOne = false;
    public bool playAnimation = false;
    public bool requireDash = false;
    public bool requireBlink = false;
    public GameObject seta;
    public GameObject nextCard;
    public float setaRadius = 10f;
    

    private void Update() {
        UpdateSetaPos();
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player"){
            if(!requireDash && !requireBlink)
            {
                TakeItem();
            }
            else if(requireDash && PlayerManager.instance.isDashing)
            {
                TakeItem();
            }else if(requireBlink && PlayerManager.instance.isBlinking)
            {
                TakeItem();
            }
        }
    }

    private void TakeItem()
    {
        TutorialManager.instance.tutorialTextField.text = GetText();
        OldSoundManager.PlaySound(OldSoundManager.Sound.ItemTaken, OldSoundManager.Volume.EffectVolume, transform.position);
        if (playAnimation)
        {
            PlayAnimation();
        }
        if (nextCard != null)
        {
            nextCard.SetActive(true);
        }
        Destroy(this.gameObject);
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
    private void PlayAnimation(){
        TutorialManager.instance.tutorialTextBg.GetComponent<MoveFromAtoB>().enabled = false;
        TutorialManager.instance.tutorialTextBg.GetComponent<MoveFromAtoB>().enabled = true;
    }

    private void OnDestroy() {
        if(isTheLastOne){
            //UndestructableGameManager.instance.isRecordingMode = false;
            PlayerManager.instance.playerAttributes.playerLvl += 9;
            LevelUpPool.instance.BurstPlayerLevelPopup();
            TutorialManager.instance.FinishTutorial();
        }
    }

    public virtual string GetText()
    {
        LanguageManager.Languages currentLanguage = UndestructableGameManager.instance.GetCurrentLanguage();

        switch (currentLanguage)
        {
            case LanguageManager.Languages.English:
                return tutorialText;
            case LanguageManager.Languages.PortugueseBr:
                return tutorialTextBr;
            default:
                return tutorialText;
        }

    }

}
