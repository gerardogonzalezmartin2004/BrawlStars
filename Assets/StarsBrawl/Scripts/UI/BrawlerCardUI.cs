using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//este script sirve para cada tarjeta de brawler en la escena Brawlers. Muestra portrait del brawler, nombre, trofeos y nivel. Al hacer click, se muestra el panel de detalles del brawler.
[DisallowMultipleComponent]
public sealed class BrawlerCardUI : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text trophiesText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button cardButton;

    private int _brawlerId;
    private Action _onClickCallback;

    public void Setup(int brawlerId, string brawlerName, int trophies, int level, Sprite portrait, Action onClicked)
    {
        _brawlerId = brawlerId;
        _onClickCallback = onClicked;

        if (nameText != null)
        {
            nameText.text = brawlerName;
        }
        if (trophiesText != null)
        {
            trophiesText.text = trophies.ToString();
        }
        if (levelText != null)
        {
            levelText.text = level.ToString();
        }
        if (portrait != null && portraitImage != null)
        {
            portraitImage.sprite = portrait;
        }

        cardButton.onClick.RemoveAllListeners();
        cardButton.onClick.AddListener(() => _onClickCallback?.Invoke());
    }
}