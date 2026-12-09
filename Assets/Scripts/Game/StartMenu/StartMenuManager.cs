using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuManager : MonoBehaviour
{
    public static StartMenuManager instance;
//    public string sceneToUnload;
    [HideInInspector]public bool isChangingKeys = false;
    public GameObject gameTitle;
    public GameObject principalMenu;
    public GameObject configMenu;
    public GameObject demoTxt;
    public GameObject steamLink;
    public GameObject discordLinkObj;
    public string discordLink = "https://discord.gg/jc6pZEYE";
    public Animator bgAnim;
    public Canvas bgCanvas;

    public float delayToEnablePrincipalMenu = 2f;


    private void Awake() {
        if (instance == null){
            instance = this;
        }
        Time.timeScale = 1f;
        demoTxt.SetActive(UndestructableGameManager.IsDemoMode);
        //steamLink.SetActive(UndestructableGameManager.IsDemoMode);
        principalMenu.SetActive(false);
    }
    private void Start()
    {

        StartCoroutine(OpenPrincipalMenuDelayed(delayToEnablePrincipalMenu));
        if (UndestructableGameManager.IsUltraWide())
        {
            gameTitle.GetComponent<RectTransform>().anchoredPosition = new(0, -174);
            principalMenu.GetComponent<RectTransform>().anchoredPosition = new(0, -22);
        }

    }
    void LateUpdate()
    {
        // Verifica se a tecla ESC foi pressionada
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseConfigMenu();
            OpenPrincipalMenu();
        }
    }


    public void OpenPrincipalMenu(){
        principalMenu.SetActive(true);

    }
    IEnumerator OpenPrincipalMenuDelayed(float delay)
    {
        if (Application.isEditor || UndestructableGameManager.instance.isWebGL)
        {
            delay = 0;
        }
        yield return new WaitForSeconds(delay);
        OpenPrincipalMenu();
    }
    public void ClosePrincipalMenu(){
        LeanTween.scale(configMenu, Vector3.zero, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true).setOnComplete(DeactivePrincipalMenu);
    }
    private void DeactivePrincipalMenu(){
        principalMenu.SetActive(false);
    }


    public void OpenConfigMenu(){
        configMenu.SetActive(true);
    }
    public void CloseConfigMenu(){
        LeanTween.scale(configMenu, Vector3.zero, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true).setOnComplete(DeactiveConfigMenu);
        
    }
    private void DeactiveConfigMenu(){
        configMenu.SetActive(false);
    }

    public void OpenSteamLink()
    {
        Application.OpenURL("https://store.steampowered.com/app/2682600/Undergod/");
    }
    public void OpenDiscordLink()
    {
        Application.OpenURL(discordLink);
    }
    public void ExitGame()
    {
        // Saia da aplicação quando o botão for clicado
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
