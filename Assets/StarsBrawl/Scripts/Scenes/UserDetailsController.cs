using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena UserDetails. Carga los detalles de un usuario seleccionado (puede ser el usuario logueado o un oponente) y los muestra en tres paneles: perfil, victorias y estadísticas. El panel de perfil muestra el ID, nickname, rango (con icono), nombre del rango y trofeos totales. El panel de victorias muestra las victorias en Supervivencia, 3v3 y racha de victorias actual. El panel de estadísticas muestra el brawler favorito, el brawler con mejor win rate y la modalidad favorita. Al hacer click en el botón de volver, se regresa a la escena anterior (MainMenu si es el usuario logueado, MatchDetails si es un oponente).
[DisallowMultipleComponent]
public sealed class UserDetailsController : MonoBehaviour
{
    [Header("Panel izquierdo — Perfil")]
    [SerializeField] private TMP_Text userIdText;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private Image rankIcon;
    [SerializeField] private TMP_Text rankNameText;
    [SerializeField] private TMP_Text totalTrophiesText;

    [Header("Panel central — Victorias")]
    [SerializeField] private TMP_Text survivalWinsText;
    [SerializeField] private TMP_Text team3v3WinsText;
    [SerializeField] private TMP_Text winStreakText;

    [Header("Panel derecho — Estadísticas")]
    [SerializeField] private TMP_Text favoriteBrawlerText;
    [SerializeField] private TMP_Text bestBrawlerText;
    [SerializeField] private TMP_Text favoriteModeText;

    [Header("Navegación")]
    [SerializeField] private Button backButton;

    [Header("Providers")]
    [SerializeField] private RankIconProvider rankIconProvider;

    private string _queryProfile;
    private string _queryWins;
    private string _queryStreak;
    private string _queryStats;

    private async void Start()
    {
        _queryProfile = DatabaseManager.Instance.LoadQuery("user_details_profile.sql");
        _queryWins = DatabaseManager.Instance.LoadQuery("user_details_wins.sql");
        _queryStreak = DatabaseManager.Instance.LoadQuery("user_details_streak.sql");
        _queryStats = DatabaseManager.Instance.LoadQuery("user_details_stats.sql");

        backButton.onClick.AddListener(() => SceneManager.LoadScene(GetPreviousScene()));

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var userId = SessionManager.Instance.ViewedUserId;
        var parameters = new Dictionary<string, object> { { "@userId", userId } };

        var taskProfile = DatabaseManager.Instance.QuerySingleAsync(_queryProfile, parameters);
        var taskWins = DatabaseManager.Instance.QuerySingleAsync(_queryWins, parameters);
        var taskStreak = DatabaseManager.Instance.QuerySingleAsync(_queryStreak, parameters);
        var taskStats = DatabaseManager.Instance.QuerySingleAsync(_queryStats, parameters);
        await Task.WhenAll(taskProfile, taskWins, taskStreak, taskStats);

        var profileRow = taskProfile.Result;
        if (profileRow != null)
        {
            userIdText.text = DbHelper.GetString(profileRow, "user_id");
            nicknameText.text = DbHelper.GetString(profileRow, "nickname");
            totalTrophiesText.text = DbHelper.GetLong(profileRow, "total_trophies").ToString();

            var rankId = DbHelper.GetInt(profileRow, "rank_id");
            rankNameText.text = DbHelper.GetString(profileRow, "rank_name");

            if (rankIconProvider != null && rankId > 0 && rankIconProvider.TryGetRankIconByID(rankId, out var sprite))
            {
                rankIcon.sprite = sprite;
            }
        }

        var winsRow = taskWins.Result;
        if (winsRow != null)
        {
            survivalWinsText.text = DbHelper.GetLong(winsRow, "survival_wins").ToString();
            team3v3WinsText.text = DbHelper.GetLong(winsRow, "team_3v3_wins").ToString();
        }

        var streakRow = taskStreak.Result;
        if (streakRow != null)
        {
            winStreakText.text = DbHelper.GetLong(streakRow, "win_streak").ToString();
        }

        var statsRow = taskStats.Result;
        if (statsRow != null)
        {
            favoriteBrawlerText.text = DbHelper.GetString(statsRow, "favorite_brawler");
            bestBrawlerText.text = DbHelper.GetString(statsRow, "best_win_rate_brawler");
            favoriteModeText.text = DbHelper.GetString(statsRow, "favorite_mode");
        }
    }

    private static string GetPreviousScene()
    {
        return SessionManager.Instance.ViewedUserId == SessionManager.Instance.CurrentUserId
            ? "MainMenu"
            : "MatchDetails";
    }
}