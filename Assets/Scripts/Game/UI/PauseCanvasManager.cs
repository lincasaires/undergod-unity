using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseCanvasManager : MonoBehaviour
{
    //public GameObject pauseObj;
    //public GameObject playObj;
    public GameObject menuOnPauseObj;
    public GameObject abilityControlText;
    public GameObject menuConfirmGoToMainMenuObj;
    public GameObject menuSoundSlidersObj;
    public GameObject autoSwordAttackObj;

    public bool isPaused = false;
    
    

    private void Start() {
        //gameObject.SetActive(!UndestructableGameManager.instance.isRecordingMode);
        //pauseObj.SetActive(true);
        //playObj.SetActive(false);
        menuOnPauseObj.SetActive(false);
        abilityControlText.SetActive(false);
        menuSoundSlidersObj.SetActive(false);
        menuConfirmGoToMainMenuObj.SetActive(false);
        autoSwordAttackObj.GetComponent<Toggle>().SetIsOnWithoutNotify( Game_Manager.instance.swordAutoAttack);
    }

    private void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {

            if (!isPaused)
            {
                //Debug.Break();
                PauseButtonOnPress();
            }
            else
            {
                
                PlayButtonOnPress();
            }

        }
    }

    public void PauseButtonOnPress()
    {
        if (!Input.GetKey(KeyCode.Space) && Game_Manager.instance.PauseGame())
        {
            isPaused = true;
            //pauseObj.SetActive(false);
            //playObj.SetActive(true);
            menuOnPauseObj.SetActive(true);
            abilityControlText.SetActive(true);
            menuSoundSlidersObj.SetActive(false);
            menuConfirmGoToMainMenuObj.SetActive(false);

            OldSoundManager.PauseOrPlaySounds(true);
            MouseCursor.instance.SetCursor(MouseCursor.instance.arrowCursor);

        }
    }
    public void PlayButtonOnPress()
    {
        if (Game_Manager.instance.UnPauseGame())
        {
            isPaused = false;
            //pauseObj.SetActive(true);
            //playObj.SetActive(false);
            DeactiveMenuOnPauseObj();
            
            OldSoundManager.PauseOrPlaySounds(false);

            //menuOnPauseObj.SetActive(false);
        }
    }
    private void DeactiveMenuOnPauseObj(){
        menuOnPauseObj.SetActive(false);
        abilityControlText.SetActive(false);
    }


    public void MainMenuButtonOnPress(){
        menuConfirmGoToMainMenuObj.SetActive(!menuConfirmGoToMainMenuObj.activeSelf);
        menuSoundSlidersObj.SetActive(false);
    }
    public void MainMenuConfirmButtonOnPress(){
        Game_Manager.instance.isLeavingToMainMenu = true;
        DataManager.instance.SaveGame();
        SceneManager.LoadScene("StartMenu",LoadSceneMode.Single);
    }
    public void MainMenuCancelButtonOnPress(){
        menuConfirmGoToMainMenuObj.SetActive(false);
    }
    public void SoundConfigMenuButtonOnPress(){
        menuSoundSlidersObj.SetActive(!menuSoundSlidersObj.activeSelf);
        menuConfirmGoToMainMenuObj.SetActive(false);
    }
    #region Volume Sliders
    public void GeneralVolumeSlider(Slider slider){
        OldSoundManager.ChangeVolume(OldSoundManager.Volume.GeneralVolume, slider.value);

    }
    public void EffectVolumeSlider(Slider slider){
        OldSoundManager.ChangeVolume(OldSoundManager.Volume.EffectVolume, slider.value);

    }
    public void AmbienceVolumeSlider(Slider slider){
        OldSoundManager.ChangeVolume(OldSoundManager.Volume.AmbienceVolume, slider.value);
    }
    public void MusicVolumeSlider(Slider slider){
        OldSoundManager.ChangeVolume(OldSoundManager.Volume.MusicVolume, slider.value);

    }
    #endregion
}
