using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// Este script representa un componente de UI para mostrar la información de un jugador en forma de tarjeta. Se utiliza en varias partes de la aplicación, como en la escena MainMenu para mostrar el último brawler usado por el usuario, o en la escena MatchDetails para mostrar a los oponentes. La tarjeta muestra el portrait del jugador, su nickname, trofeos y nivel. También tiene un botón que puede ser configurado para realizar una acción al hacer click (por ejemplo, mostrar los detalles del jugador).


[DisallowMultipleComponent]
public sealed class PlayerCardUI : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text trophiesText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private Button cardButton;

    public void Setup(string userId, string nickname, int trophies, int level, Sprite portrait, Action onClicked)
    {
        if (nicknameText != null)
        {
            nicknameText.text = nickname;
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
        cardButton.onClick.AddListener(() => onClicked?.Invoke());
    }
}