using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowObject : MonoBehaviour
{
   [Header("References")]
   [SerializeField] private Transform _playerTransform;

   [Header("Flip Rotation Stats")]
   [SerializeField] private float _flipRotationtime = 0.5f;
   [SerializeField] private float distanceOffset = 60f;

   private Coroutine _turnCoroutine;
   private PlayerController _player;
   private bool _isFacingRight;

   private float _startOrthoSize;
    



   private void Awake(){
        _player = _playerTransform.gameObject.GetComponent<PlayerController>();
        _isFacingRight = true;
        _startOrthoSize = CameraManager.instance._currentCamera.m_Lens.OrthographicSize;

   }
   void Start()
    {


        //LeanTween.value(gameObject, CameraManager.instance.inicialOrthoSize, CameraManager.instance.GetMidOrthoSize(), 5)
        //    .setOnUpdate(UpdateCameraSize)
        //    .setEase(LeanTweenType.easeInOutCubic).setOnComplete(CameraSizeByTime);
        LeanTween.value(gameObject, CameraManager.instance.inicialOrthoSize, CameraManager.instance.midOrthoSize, 5)
            .setOnUpdate(UpdateCameraSize)
            .setEase(LeanTweenType.easeInOutCubic).setOnComplete(CameraSizeByTime);
    }

   private void Update(){
        MoveObject();
   }

   private void MoveObject(){
     float _lerpSpeed = 0.8f;
    //float groundNewY = Mathf.Lerp(transform.position.y, (_playerTransform.position.y + PlayerManager.instance.rb.velocity.y*1.2f), _lerpSpeed * Time.deltaTime);
    float airNewY = Mathf.Lerp(transform.position.y, (_playerTransform.position.y - distanceOffset + PlayerManager.instance.rb.velocity.y*1.2f), _lerpSpeed * Time.deltaTime);
    //float airNewY = Mathf.Lerp(transform.position.y, (_playerTransform.position.y - 30 + PlayerManager.instance.rb.velocity.y*1.2f), _lerpSpeed * Time.deltaTime);
        //float newY = _playerTransform.position.y < 20 ? groundNewY : airNewY;
    float newY = airNewY;
    transform.position = new Vector2(_playerTransform.position.x, newY);

   }
   private void CameraSizeByTime()
    {
        //LeanTween.value(gameObject, CameraManager.instance.GetMidOrthoSize(), CameraManager.instance.finalOrthoSize, (CameraManager.instance.finalOrthoSizeTime/UndestructableGameManager.instance.matchSpeed))
        //    .setOnUpdate(UpdateCameraSize)
        //    .setEase(LeanTweenType.easeInOutCubic);
        LeanTween.value(gameObject, CameraManager.instance.midOrthoSize, CameraManager.instance.finalOrthoSize, (CameraManager.instance.finalOrthoSizeTime))
            .setOnUpdate(UpdateCameraSize)
            .setEase(LeanTweenType.easeInOutCubic);
    }
   private void UpdateCameraSize(float value){
     CameraManager.instance._currentCamera.m_Lens.OrthographicSize = value;

   }

   public void CallTurn()
   {
        _turnCoroutine = StartCoroutine(FlipYLerp());
        
   }

   private IEnumerator FlipYLerp(){
        float startRotation = transform.localEulerAngles.y;
        float endRotationAmount = DetermineEndRotation();
        float yRotation = 0f;

        float elapsedTime = 0f;
        while (elapsedTime < _flipRotationtime){
            elapsedTime += Time.deltaTime;

            //lerp the y rotation
            yRotation = Mathf.Lerp(startRotation, endRotationAmount, (elapsedTime/_flipRotationtime));
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

            yield return null;
            
        }

   }

   private float DetermineEndRotation(){
        _isFacingRight = !_isFacingRight;

        if (_isFacingRight)
        {
            return 0f;
        }

        else{
            return 180f;
        }
   }
}
