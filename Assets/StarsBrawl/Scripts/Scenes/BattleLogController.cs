using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena BattleLog. Carga el historial de partidas del usuario logueado, mostrando el tipo de partida, resultado, días transcurridos y modalidad. Al hacer click en una entrada, se muestra la escena MatchDetails con los detalles de esa partida.
[DisallowMultipleComponent]
public sealed class BattleLogController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Transform listContainer;
    [SerializeField] private Button backButton;

    [Header("Prefabs")]
    [SerializeField] private BattleLogEntryUI entryPrefab;

    private string _query;

    private async void Start()
    {
        _query = DatabaseManager.Instance.LoadQuery("battle_log.sql");

        backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

        var userId = SessionManager.Instance.CurrentUserId;
        var rows = await DatabaseManager.Instance.QueryAsync(
            _query,
            new Dictionary<string, object> { { "@userId", userId } });

        ClearList();
        foreach (var row in rows)
        {
            var matchId = DbHelper.GetInt(row, "match_id");
            var modeName = DbHelper.GetString(row, "match_type_name");
            var modality = DbHelper.GetString(row, "modality");
            var result = DbHelper.GetString(row, "result");
            var daysAgo = DbHelper.GetInt(row, "days_ago");

            var entry = Instantiate(entryPrefab, listContainer);
            entry.Setup(modeName, result, daysAgo, modality, () =>
            {
                SessionManager.Instance.SetSelectedMatch(matchId);
                SceneManager.LoadScene("MatchDetails");
            });
        }
    }

    private void ClearList()
    {
        foreach (Transform child in listContainer)
        {
            Destroy(child.gameObject);
        }
    }
}