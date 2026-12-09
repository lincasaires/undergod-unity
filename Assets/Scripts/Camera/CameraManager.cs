using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;//

public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;

    public float inicialOrthoSize = 20f;
    public float midOrthoSize = 90f; //110f
    public float finalOrthoSize = 150f; //110f
    public float finalOrthoSizeTime = 600f; //110f
    [SerializeField] private CinemachineVirtualCamera[] _allVirtualCameras;

    [Header("Controls for lerping the Y Damping during player's jump / fall")]
    [SerializeField] private float _fallPanAmount = 0.25f;
    [SerializeField] private float _fallYPanTime = 0.35f;
    public float _fallSpeedYDampingChangeThreshhold = -15f;

    public bool IsLerpingYDamping { get; private set; }
    public bool LerpedFromPlayerFalling { get; set; }

    private Coroutine _lerpYPanCoroutine;

    public CinemachineVirtualCamera _currentCamera;
    private CinemachineFramingTransposer _framingTransposer;

    [Header("Controls for shake camera")]
    //[SerializeField]private float _shakeCameraTime = 1f;
    public float _shakeCameraTimer = 1f;
    public CinemachineBasicMultiChannelPerlin _cinemachineBasicMultiChannelPerlin { get; private set; }
    private Coroutine _shakeCameraCoroutine;

    private float _normYPanAmount;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        for (int i = 0; i < _allVirtualCameras.Length; i++)
        {
            if (_allVirtualCameras[i].enabled)
            {
                _currentCamera = _allVirtualCameras[i];

                //set framing transposer
                _framingTransposer = _currentCamera.GetCinemachineComponent<CinemachineFramingTransposer>();

                //camera shaker
                _cinemachineBasicMultiChannelPerlin = _currentCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            }
        }

        _normYPanAmount = _framingTransposer.m_YDamping;
    }
    public Vector2 GetCameraDimensions()
    {
        float x = 2 * _currentCamera.m_Lens.OrthographicSize;
        float y = x * _currentCamera.m_Lens.Aspect;
        return new Vector2(x, y);
    }
    public float GetMidOrthoSize()
    {
        float resultSize = (midOrthoSize + Game_Manager.instance.gameLevel);
        resultSize = resultSize > 100 ? 100 : resultSize;
        return resultSize;
    }


    #region Lerp the Y Damping

    public void LerpYDamping(bool isPlayerFalling)
    {
        _lerpYPanCoroutine = StartCoroutine(LerpYAction(isPlayerFalling));
    }

    private IEnumerator LerpYAction(bool isPlayerFalling)
    {
        IsLerpingYDamping = true;

        //grab the starting dump amount
        float startDampAmount = _framingTransposer.m_YDamping;
        float endDampAmount = 0f;

        //determine the ending dump amount
        if (isPlayerFalling)
        {
            endDampAmount = _fallPanAmount;
        }
        else
        {
            endDampAmount = _normYPanAmount;
        }

        //lerp the pan amount
        float elapsedTime = 0;
        while (elapsedTime < _fallYPanTime)
        {
            elapsedTime += Time.deltaTime;

            float lerpedPanAmount = Mathf.Lerp(startDampAmount, endDampAmount, (elapsedTime / _fallYPanTime));
            _framingTransposer.m_YDamping = lerpedPanAmount;

            yield return null;
        }

        IsLerpingYDamping = false;
    }



    #endregion

    #region Shake Camera
    public void ShakeCamera(float intensity, float time, bool forceToShake)
    {
        if (_cinemachineBasicMultiChannelPerlin.m_AmplitudeGain <= 0 ||  forceToShake)
        {
            _shakeCameraCoroutine = StartCoroutine(ShakeCameraAction(intensity, time));

        }
    }

    private IEnumerator ShakeCameraAction(float intensity, float time)
    {
        //if (_cinemachineBasicMultiChannelPerlin.m_AmplitudeGain < intensity)
        //{

            _cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = intensity;
        //}
        //if (_shakeCameraTimer < time)
       // {

            _shakeCameraTimer = time;
       // }
        yield return null;
    }
    #endregion

}
