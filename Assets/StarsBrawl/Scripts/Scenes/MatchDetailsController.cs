using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena MatchDetails. Carga los detalles de una partida seleccionada en BattleLog, muestra el resultado del usuario logueado y separa a los jugadores en dos paneles: ganadores y perdedores. Cada tarjeta de jugador muestra su portrait, nickname, trofeos y nivel. Al hacer click en una tarjeta, se muestra el panel de detalles del usuario.
[DisallowMultipleComponent]
public sealed class MatchDetailsController : MonoBehaviour
{
    [Header("Resultado")]
    [SerializeField] private TMP_Text resultText;

    [Header("Equipo ganador")]
    [SerializeField] private Transform winnersContainer;

    [Header("Equipo perdedor")]
    [SerializeField] private Transform losersContainer;

    [Header("Prefabs")]
    [SerializeField] private PlayerCardUI playerCardPrefab;

    [Header("Navegación")]
    [SerializeField] private Button backButton;

    [Header("Providers")]
    [SerializeField] private PortraitProvider portraitProvider;

    private string _query;

    private async void Start()
    {
        _query = DatabaseManager.Instance.LoadQuery("match_details_players.sql");

        backButton.onClick.AddListener(() => SceneManager.LoadScene("BattleLog"));

        var matchId = SessionManager.Instance.SelectedMatchId;
        var rows = await DatabaseManager.Instance.QueryAsync(
            _query,
            new Dictionary<string, object> { { "@matchId", matchId } });

        // Determinar el resultado del usuario logueado
        var currentUserId = SessionManager.Instance.CurrentUserId;
        string playerResult = null;
        foreach (var row in rows)
        {
            if (DbHelper.GetString(row, "user_id") == currentUserId)
            {
                playerResult = DbHelper.GetString(row, "result");
                break;
            }
        }
        if (resultText != null && playerResult != null)
        {
            resultText.text = playerResult.ToUpper();
        }

        const string WIN_VALUE = "Victoria";

        ClearContainers();
        foreach (var row in rows)
        {
            var userId = DbHelper.GetString(row, "user_id");
            var nickname = DbHelper.GetString(row, "nickname");
            var brawlerId = DbHelper.GetInt(row, "brawler_id");
            var trophies = DbHelper.GetInt(row, "trophies");
            var level = DbHelper.GetInt(row, "level");
            var result = DbHelper.GetString(row, "result");

            portraitProvider.TryGetPortraitByID(brawlerId, out var portrait);

            var isWinner = result.Equals(WIN_VALUE, System.StringComparison.OrdinalIgnoreCase);
            var container = isWinner ? winnersContainer : losersContainer;

            var card = Instantiate(playerCardPrefab, container);
            card.Setup(userId, nickname, trophies, level, portrait, () =>
            {
                SessionManager.Instance.SetViewedUser(userId);
                SceneManager.LoadScene("UserDetails");
            });
        }
    }

    private void ClearContainers()
    {
        foreach (Transform child in winnersContainer)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in losersContainer)
        {
            Destroy(child.gameObject);
        }
    }
}