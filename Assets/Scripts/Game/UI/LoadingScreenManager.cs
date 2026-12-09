using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager instance;
    public GameObject loaderCanvas;
    public Image progressBar;
    public TextMeshProUGUI messageText;
    public MessageManager[] messageManagers;
    public Message_[] messages;
    private float progressBarFillAmount;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {

        progressBar.fillAmount = Mathf.MoveTowards(progressBar.fillAmount, progressBarFillAmount, 3 * Time.deltaTime);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        loaderCanvas.SetActive(true);
        progressBar.fillAmount = 0f;

        // Exibe uma mensagem opcional
        if (messageText != null)
            messageText.text = "Loading...";

        // Aguarda 1 frame para garantir que o canvas apareça
        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;
        // Atualiza barra até 90%
        while (operation.progress < 0.9f)
        {
            progressBar.fillAmount = Mathf.MoveTowards(progressBar.fillAmount, operation.progress, Time.deltaTime * 2f);
            yield return null;
        }


        yield return new WaitForSeconds(3f);

        // Ativa a cena
        operation.allowSceneActivation = true;

        //Debug.Log("D");

        // Espera até a cena realmente carregar
        while (!operation.isDone)
            yield return null;

        // Desativa o loader (pode fazer fade aqui se quiser)
        loaderCanvas.SetActive(false);
    }
    //public async void LoadScene(string sceneName)
    //{
    //    //FillRandomTextMessage();
    //    EnableLoadingScreen(true);
    //    await System.Threading.Tasks.Task.Delay(100);
    //    var scene = SceneManager.LoadSceneAsync(sceneName);
    //    scene.allowSceneActivation = false;

    //    do
    //    {
    //        await System.Threading.Tasks.Task.Delay(100);
    //        progressBarFillAmount = scene.progress;

    //    } while (scene.progress < .9f);

    //    await System.Threading.Tasks.Task.Delay(1000);
    //    scene.allowSceneActivation = true;
    //    EnableLoadingScreen(false);

    //}
    private void EnableLoadingScreen(bool enable)
    {
        loaderCanvas.SetActive(enable);
    }

    private void FillTextMessage(MessageManager messageManager)
    {
        Message message = GetARandomMessage(messageManager);
        messageText.text = GetMessageStringInCorrectLanguage(message);
        return;
    }
    private void FillRandomTextMessage()
    {
        Message_ message = SelectRandomMessage();
        messageText.text = GetMessageStringInCorrectLanguage(message);
        return;
    }

    private Message_ SelectRandomMessage()
    {
        int rdnIndex = Random.Range(0, messages.Length);
        Message_ message = messages[rdnIndex];
        float chance = (message.chance + (UndestructableGameManager.instance.qntTries*2)) / 100;
        if (chance > Random.value)
        {
            return message;
        }
        else
        {
            return SelectRandomMessage();
        }
    }
    private string SelectRandomText()
    {
        int rdnIndex = Random.Range(0, messages.Length);
        Message_ message = messages[rdnIndex];
        string resultStr = GetMessageStringInCorrectLanguage(message);
        return resultStr;
    }

    private string GetMessageStringInCorrectLanguage(Message message)
    {
        LanguageManager.Languages currentLanguage = UndestructableGameManager.instance.GetCurrentLanguage();
        if (currentLanguage == LanguageManager.Languages.English)
        {
            return message.EnglishText;
        }
        else if (currentLanguage == LanguageManager.Languages.PortugueseBr)
        {
            return message.PortugueseText;
        }
        return message.EnglishText;
    }
    private string GetMessageStringInCorrectLanguage(Message_ message)
    {
        LanguageManager.Languages currentLanguage = UndestructableGameManager.instance.GetCurrentLanguage();
        if (currentLanguage == LanguageManager.Languages.English)
        {
            return message.EnglishText;
        }
        else if (currentLanguage == LanguageManager.Languages.PortugueseBr)
        {
            return message.PortugueseText;
        }
        return message.EnglishText;
    }
    private MessageManager GetRandomMessageManager()
    {
        int randomIndex = Random.Range(0, messageManagers.Length - 1);
        return messageManagers[randomIndex];
    }
    private MessageManager GetProperMessageManager()
    {
        foreach (MessageManager messageManager in messageManagers)
        {
            if (MessageManagerIsInPlayerLevelRange(messageManager))
            {
                return messageManager;

            }

        }
        return messageManagers[0];
    }
    private Message GetARandomMessage(MessageManager messageManager)
    {
        int randomMessageIndex = Random.Range(0, messageManager.messages.Length);

        return messageManager.messages[randomMessageIndex];
    }
    private bool MessageManagerIsInPlayerLevelRange(MessageManager messageManager)
    {
        int playerLevel = UndestructableGameManager.instance.GetPlayerLevel();
        return (playerLevel >= messageManager.messageMinLevel && playerLevel <= messageManager.messageMaxLevel);
    }

    [System.Serializable]
    public struct MessageManager
    {
        public int messageMinLevel;
        public int messageMaxLevel;
        public Message[] messages;
    }

    [System.Serializable]
    public struct Message
    {
        [TextArea]
        public string EnglishText;
        [TextArea]
        public string PortugueseText;
    }

    [System.Serializable]
    public struct Message_
    {
        public float chance;
        [TextArea]
        public string EnglishText;
        [TextArea]
        public string PortugueseText;
    }
}

