using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Linq;
using UnityEngine.UI;

public class SoulReaperStore : MonoBehaviour
{
    public GameObject openStoreButton;
    public GameObject cardsPanel;
    public GameObject rerollBtn;
    public GameObject title;
    public float showOpenStoreButtonCooldown = 0f;
    public SoulReaperCard[] soulReaperCards;
    private Dictionary<SoulReaperCard, CardActivationData> cardActivationDictionary;

    public CardButtonData[] cardButtonData;
    public TextMeshProUGUI rerollCostText;
    public TextMeshProUGUI remainingSoulsText;
    public int rerollCost = 100;
    private SoulReaperCard[] availableCards;
    public AudioSource cardBoughtAudio;
    private void Awake()
    {
        availableCards = new SoulReaperCard[cardButtonData.Length];
        InitCardActivationDictionary();

        PopulateWithCurrentCards();
        //}
        transform.localScale = Vector3.zero;
        //openStoreButton.transform.localScale = Vector3.zero;
        ShowOpenStoreBtn(showOpenStoreButtonCooldown);
        UpdateRemainingSoulsText();
        if (UndestructableGameManager.IsUltraWide())
        {
            FitToUltraWide();
        }
    }
   

    private void InitCardActivationDictionary()
    {
        cardActivationDictionary = new Dictionary<SoulReaperCard, CardActivationData>();

        foreach (var card in soulReaperCards)
        {
            // Inicializa cada carta com valores padrão
            cardActivationDictionary[card] = new CardActivationData
            {
                maxActivations = card.GetMaxActivations(),
                currentActivations = card.GetCurrentActivations(),

            };
        }
    }
    public void RegisterCardActivation(SoulReaperCard card)
    {
        if (cardActivationDictionary.ContainsKey(card))
        {
            var data = cardActivationDictionary[card];

            if (CanActivateCard(card))
            {
                data.currentActivations++;
                Debug.Log($"Carta {card.name} ativada! ({data.currentActivations}/{data.maxActivations})");
            }
            else
            {
                Debug.Log($"Carta {card.name} já atingiu o limite de ativações!");
            }
        }
        else
        {
            Debug.LogWarning("Carta não encontrada no dicionário!");
        }
    }

    private  bool CanActivateCard(SoulReaperCard card)
    {
        var data = cardActivationDictionary[card];
        return data.currentActivations < data.maxActivations && card.PreRequisite();
    }

    private void FitToUltraWide()
    {
        cardsPanel.transform.localScale = new(0.8f, 0.8f, 0.8f);
        rerollBtn.transform.localScale = new(0.8f, 0.8f, 0.8f);
        rerollBtn.GetComponent<RectTransform>().anchoredPosition = new(0, 51);
        title.transform.localScale = new(0.8f, 0.8f, 0.8f);
        title.GetComponent<RectTransform>().anchoredPosition = new(0, -84);
    }

    private void LateUpdate()
    {
        if ((IsClickOutside() || Input.GetKeyDown(KeyCode.Escape)) && transform.localScale.x > 0)
        {
            HideStore();

        }
    }



    void PopulateWithRandomCards()
    {
        // Criar uma lista de índices disponíveis
        List<int> indices = new();
        for (int i = 0; i < soulReaperCards.Length; i++)
        {
            if (soulReaperCards[i].PreRequisite() && CanActivateCard(soulReaperCards[i]))
            {
                indices.Add(i);

            }
        }

        // Sortear 3 índices diferentes
        for (int i = 0; i < availableCards.Length; i++)
        {
            int randomIndex = Random.Range(0, indices.Count); // UnityEngine.Random
            int chosenIndex = indices[randomIndex];
            availableCards[i] = soulReaperCards[chosenIndex];
            indices.RemoveAt(randomIndex); // remove para não repetir
        }


        UpdateCardData();
    }
    void PopulateWithCurrentCards()
    {
        for (int i = 0; i < availableCards.Length; i++)
        {

            availableCards[i] = soulReaperCards[DataManager.instance.srStoreCurrentCards[i]];
        }

        UpdateCardData();
    }

    void PopulateOneCard(int index)
    {
        // Criar uma lista de índices disponíveis
        List<int> indices = new();
        for (int i = 0; i < soulReaperCards.Length; i++)
        {
            if (soulReaperCards[i].PreRequisite() && !availableCards.Contains(soulReaperCards[i]))
            {
                indices.Add(i);

            }
        }

        int randomIndex = Random.Range(0, indices.Count);
        int chosenIndex = indices[randomIndex];
        availableCards[index] = soulReaperCards[chosenIndex];

        UpdateCardData();
    }
    void UpdateCardData()
    {
        for (int i = 0; i < availableCards.Length; i++)
        {
            cardButtonData[i].name.text = availableCards[i].cardName;
            cardButtonData[i].description.text = availableCards[i].GetCardDescription();
            cardButtonData[i].cardEffect.material = new Material(availableCards[i].cardMaterial);
            cardButtonData[i].buildImage.sprite = availableCards[i].cardImage;
            cardButtonData[i].name.color = Color.white;
            cardButtonData[i].description.color = Color.white;

            DataManager.instance.srStoreCurrentCards[i] = System.Array.IndexOf(soulReaperCards, availableCards[i]);

            if (DataManager.instance._playerAttributes.souls < availableCards[i].GetSoulCost())
            {
                cardButtonData[i].name.color = Color.red;
                cardButtonData[i].description.color = Color.red;
            }
        }

        rerollCostText.text = rerollCost + "\n SOULS";
        if (DataManager.instance._playerAttributes.souls < rerollCost) rerollCostText.color = Color.red;

    }
    void UpdateRemainingSoulsText()
    {
        remainingSoulsText.text = DataManager.instance._playerAttributes.souls.ToString();
    }
    public void RerollCards()
    {
        if (UndestructableGameManager.instance.GetPlayerSouls() >= rerollCost)
        {
            SpendSouls(rerollCost);
            PopulateWithRandomCards();
            UpdateRemainingSoulsText();

        }
    }
    public virtual void SpendSouls(int value)
    {
        UndestructableGameManager.instance.AddPlayerSouls(-value);
        DataManager.instance._playerAttributes.souls = UndestructableGameManager.instance.GetPlayerSouls();
    }

    public void ShowStore()
    {
        LeanTween.scale(gameObject, Vector2.one, .5f).setEaseOutExpo();
        HideOpenStoreBtn();
    }
    public void HideStore()
    {
        LeanTween.scale(gameObject, Vector2.zero, .1f);
        ShowOpenStoreBtn(0.15f);

    }
    public void ShowOpenStoreBtn(float delay)
    {
        // Escala
        LeanTween.scale(openStoreButton, Vector2.one, 0.1f)
            .setDelay(delay)
            .setEaseOutExpo();

        RectTransform rect = openStoreButton.GetComponent<RectTransform>();

        // Movimento no eixo Y usando anchoredPosition
        LeanTween.value(openStoreButton, -140f, 0f, 1f)
            .setDelay(delay)
            .setEaseOutExpo()
            .setOnUpdate((float val) =>
            {
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, val);
            });


    }

    public void HideOpenStoreBtn()
    {
        LeanTween.scale(openStoreButton, Vector2.zero, .5f).setEaseOutExpo();
    }

    public void ActivateCard(int index)
    {
        if (UndestructableGameManager.instance.GetPlayerSouls() >= availableCards[index].GetSoulCost())
        {
            availableCards[index].Activate();
            RegisterCardActivation(availableCards[index]);
            cardButtonData[index].particleSystem.Play();
            cardBoughtAudio.Play();

            Color32 colorToBecome = new(255, 246, 0, 255);
            if (!CanActivateCard(availableCards[index]))
            {
                colorToBecome = new(0, 248, 255, 255);
                PopulateOneCard(index);
            }
            else
            {
                UpdateCardData();
            }

            PlayColorTween(cardButtonData[index].bgImage, colorToBecome);
            UpdateRemainingSoulsText();
        }

        // Limpa imediatamente o objeto selecionado para não travar Highlighted
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }
    void ClearSelection()
    {
        EventSystem.current.SetSelectedGameObject(null);

    }

    public bool IsClickOutside()
    {
        // Verifica se houve clique do mouse
        if (Input.GetMouseButtonDown(0))
        {
            // Cria um PointerEventData com a posição do mouse
            PointerEventData pointerData = new(EventSystem.current)
            {
                position = Input.mousePosition
            };

            // Faz um raycast para detectar objetos sob o clique
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            // Se o objeto atual NÃO estiver nos resultados, significa que o clique foi fora
            foreach (var result in results)
            {
                if (result.gameObject == gameObject)
                {
                    return false; // clique dentro do objeto
                }
            }

            return true; // clique fora do objeto
        }

        return false; // nenhum clique
    }
    public void PlayColorTween(Image bgImage, Color32 colorToGo)
    {
        // Primeiro: de preto para amarelo (rgba(255,246,0,255)) em 0.2s

        LeanTween.color(bgImage.rectTransform, colorToGo, 0.1f)
            .setOnComplete(() =>
            {
                // Depois: retornar ao preto em 0.5s
                LeanTween.color(bgImage.rectTransform, Color.black, 0.2f).setDelay(0.1f);
            });
    }






}
[System.Serializable]
public struct CardButtonData
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI description;
    public ParticleSystem particleSystem;
    public Image cardEffect;
    public Image buildImage;
    public Image bgImage;
    public Button button;
}
[System.Serializable]
public class CardActivationData
{
    public int maxActivations;
    public int currentActivations;
}
