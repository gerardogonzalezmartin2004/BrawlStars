using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// este script sirve para  cada entrada del historial de batallas en BattleLog. Concretamente, muestra el tipo de partida, el resultado, los días transcurridos y la modalidad.


[DisallowMultipleComponent]
public sealed class BattleLogEntryUI : MonoBehaviour
{
    [SerializeField] private TMP_Text matchTypeText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text daysAgoText;
    [SerializeField] private TMP_Text modalityText;
    [SerializeField] private Button detailsButton;

    public void Setup(string matchTypeName, string result, int daysAgo, string modality, Action onDetailsClicked)
    {
        if (matchTypeText != null)
        {
            matchTypeText.text = matchTypeName;
        }
        if (resultText != null)
        {
            resultText.text = result;
        }
        if (daysAgoText != null)
        {
            daysAgoText.text = "Hace " + daysAgo + " días";
        }
        if (modalityText != null)
        {
            modalityText.text = modality;
        }

        detailsButton.onClick.RemoveAllListeners();
        detailsButton.onClick.AddListener(() => onDetailsClicked?.Invoke());
    }
}