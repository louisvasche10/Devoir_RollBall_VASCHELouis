using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Boutique en carrousel : un skin à la fois, flèches gauche/droite pour passer au suivant,
// bouton central pour acheter ou équiper. La liste des skins se règle dans l'inspecteur.
public class ShopMenu : MonoBehaviour
{
    [Serializable]
    public class SkinInfo
    {
        [Tooltip("Nom du modèle dans Assets/Resources/Skins (vide = Boulie de base).")]
        public string id;
        public string displayName;
        public int price;
        public Sprite preview;
    }

    [Header("Skins")]
    [SerializeField] private SkinInfo[] skins;

    [Header("Ouverture / fermeture")]
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject shopPanel;

    [Header("Carrousel")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionLabel;
    [SerializeField] private Image previewImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text coinsText;

    [Header("Son (optionnel)")]
    [SerializeField] private AudioSource clickSound;
    [SerializeField] private AudioClip buySound;

    private int current;
    private bool showingWarning;
    private int openedFrame = -1;

    private void Awake()
    {
        openButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
        previousButton.onClick.AddListener(Previous);
        nextButton.onClick.AddListener(Next);
        actionButton.onClick.AddListener(BuyOrEquip);
        shopPanel.SetActive(false);
    }

    private void Update()
    {
        // Ignore la frame d'ouverture : la touche Entrée qui a ouvert la boutique ne doit pas acheter.
        if (!shopPanel.activeSelf || Time.frameCount == openedFrame)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.A))
        {
            Previous();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            Next();
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            BuyOrEquip();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
        }
    }

    public void Open()
    {
        PlayClick();

        // Commence sur le skin équipé.
        current = Mathf.Max(0, Array.FindIndex(skins, s => s.id == SkinWallet.SelectedSkin));

        openedFrame = Time.frameCount;
        shopPanel.SetActive(true);
        Refresh();
    }

    public void Close()
    {
        PlayClick();
        shopPanel.SetActive(false);
    }

    private void Previous()
    {
        PlayClick();
        current = (current - 1 + skins.Length) % skins.Length;
        Refresh();
    }

    private void Next()
    {
        PlayClick();
        current = (current + 1) % skins.Length;
        Refresh();
    }

    // Équipe le skin s'il est possédé, sinon tente de l'acheter.
    private void BuyOrEquip()
    {
        PlayClick();
        SkinInfo skin = skins[current];

        bool owned = SkinWallet.IsOwned(skin.id);
        if (SkinWallet.TryBuy(skin.id, skin.price))
        {
            if (!owned && clickSound != null && buySound != null)
            {
                clickSound.PlayOneShot(buySound);
            }
            SkinWallet.SelectedSkin = skin.id;
            Refresh();
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(NotEnoughCoins());
        }
    }

    private void Refresh()
    {
        SkinInfo skin = skins[current];
        bool owned = SkinWallet.IsOwned(skin.id);
        bool equipped = SkinWallet.SelectedSkin == skin.id;

        coinsText.text = Lang.T("Pièces : ", "Coins: ") + "<color=#FFD54A>" + SkinWallet.Coins + "</color>";
        counterText.text = (current + 1) + " / " + skins.Length;
        previewImage.sprite = skin.preview;
        nameText.text = Lang.SkinName(skin.displayName);

        if (!showingWarning)
        {
            priceText.text = owned ? Lang.T("Possédé", "Owned") : "<color=#FFD54A>" + skin.price + Lang.T(" pièces", " coins") + "</color>";
        }

        actionLabel.text = equipped ? Lang.T("ÉQUIPÉ", "EQUIPPED") : owned ? Lang.T("ÉQUIPER", "EQUIP") : Lang.T("ACHETER", "BUY");
        actionButton.interactable = !equipped;
    }

    private IEnumerator NotEnoughCoins()
    {
        showingWarning = true;
        priceText.text = "<color=#FF6B6B>" + Lang.T("Pas assez de pièces !", "Not enough coins!") + "</color>";
        yield return new WaitForSeconds(1.5f);
        showingWarning = false;
        Refresh();
    }

    private void PlayClick()
    {
        if (clickSound != null)
        {
            clickSound.Play();
        }
    }
}
