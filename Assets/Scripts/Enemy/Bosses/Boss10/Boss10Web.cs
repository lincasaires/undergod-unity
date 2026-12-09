using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss10Web : MonoBehaviour
{
    [SerializeField] float webDuration = 10f;
    [SerializeField] float desiredScale;
    [SerializeField] float minDistanceFromPlayer;
    GameObject player;
    RigidbodyConstraints2D originalPlayerConstraints;
    
    private void OnEnable() {
        player = Game_Manager.instance.player;
        originalPlayerConstraints = player.GetComponent<Rigidbody2D>().constraints;
        
        InitializeWeb();
        //FreezePlayerPositionXY();
        StartScaleAnimation();
    }

    private bool playerIsFree = true;
    private bool canFreezePlayer = true;
    private void LateUpdate() {
        if(PlayerIsInRange() && canFreezePlayer){
            playerIsFree = false;
            FreezePlayerPositionXY();
        }
        else{
            if(!playerIsFree){
                UnfreezePlayerPositionXY();
                Invoke("StartUnscaleAnimation", webDuration);

            }
                playerIsFree = true;
        }
    }
    bool PlayerIsInRange(){
        float distance = Vector2.Distance(transform.position, player.transform.position);
        if(distance <= minDistanceFromPlayer){
            return true;
        }
        return false;
    }
     

    private void InitializeWeb()
    {
        transform.localScale = Vector2.zero;
        transform.position = player.transform.position;
        // Gera um valor aleatório entre 0 e 360
        float randomRotation = Random.Range(0f, 360f);

        // Rotaciona o objeto ao redor do eixo Z
        transform.rotation = Quaternion.Euler(0f, 0f, randomRotation);
    }
    private void FreezePlayerPositionXY()
    {
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
        //Invoke("UnfreezePlayerPositionXY", webDuration);
    }
    private void UnfreezePlayerPositionXY()
    {
        player.GetComponent<Rigidbody2D>().constraints &= ~RigidbodyConstraints2D.FreezePositionX;
        player.GetComponent<Rigidbody2D>().constraints &= ~RigidbodyConstraints2D.FreezePositionX;
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        
    }

    private void StartScaleAnimation()
    {
        // Define o alvo final da escala (o dobro da escala inicial)
        Vector3 targetScale = new Vector2(desiredScale,desiredScale);

        // Inicia a animação de escala com o LeanTween
        LeanTween.scale(transform.gameObject, targetScale, .8f)
            .setEase(LeanTweenType.easeOutQuad); // Define a curva de easing para a animação
            //.setOnComplete(OnScaleComplete); // Chama o método OnScaleComplete quando a animação terminar
    }
    private void StartUnscaleAnimation()
    {
        canFreezePlayer = false;
        if(PlayerIsInRange()){
            UnfreezePlayerPositionXY();
        }
        
        // Define o alvo final da escala (o dobro da escala inicial)
        Vector3 targetScale = new Vector2(0f,0f);

        // Inicia a animação de escala com o LeanTween
        LeanTween.scale(transform.gameObject, targetScale, .4f)
            .setEase(LeanTweenType.easeOutQuad) // Define a curva de easing para a animação
            .setOnComplete(DestroyWeb); // Chama o método OnScaleComplete quando a animação terminar
    }
    void DestroyWeb(){
        Destroy(gameObject);

    }

    
}
