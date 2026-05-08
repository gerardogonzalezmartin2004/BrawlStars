using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena MainMenu. Carga los datos del usuario logueado, mostrando su nickname, trofeos totales, recursos (bling, coins y gems) y su último brawler usado (con portrait, trofeos y nivel). Al hacer click en el nickname se muestra la escena UserDetails con los detalles del usuario logueado. Al hacer click en el último brawler usado se muestra la escena BrawlerDetails con los detalles de ese brawler. También tiene botones para navegar a las escenas Brawlers y BattleLog.
[DisallowMultipleComponent]
public sealed class MainMenuController : MonoBehaviour
{
    [Header("Panel superior izquierdo — Usuario")]
    [SerializeField] private Button nicknameButton;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private TMP_Text totalTrophiesText;

    [Header("Panel superior derecho — Recursos")]
    [SerializeField] private TMP_Text blingText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text gemsText;

    [Header("Brawler central — Último brawler usado")]
    [SerializeField] private Button lastBrawlerButton;
    [SerializeField] private Image lastBrawlerPortrait;
    [SerializeField] private TMP_Text lastBrawlerTrophiesText;
    [SerializeField] private TMP_Text lastBrawlerLevelText;

    [Header("Botones de navegación")]
    [SerializeField] private Button brawlersButton;
    [SerializeField] private Button battleLogButton;

    [Header("Providers")]
    [SerializeField] private PortraitProvider portraitProvider;

    private string _queryUser;
    private string _queryLastBrawler;
    private int _lastBrawlerId;

    private async void Start()
    {
        _queryUser = DatabaseManager.Instance.LoadQuery("main_menu_user.sql");
        _queryLastBrawler = DatabaseManager.Instance.LoadQuery("main_menu_last_brawler.sql");

        nicknameButton.onClick.AddListener(() =>
        {
            SessionManager.Instance.SetViewedUser(SessionManager.Instance.CurrentUserId);
            SceneManager.LoadScene("UserDetails");
        });

        if (lastBrawlerButton != null)
        {
            lastBrawlerButton.onClick.AddListener(OnLastBrawlerClicked);
        }
        brawlersButton.onClick.AddListener(() => SceneManager.LoadScene("Brawlers"));
        battleLogButton.onClick.AddListener(() => SceneManager.LoadScene("BattleLog"));

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var userId = SessionManager.Instance.CurrentUserId;
        var parameters = new Dictionary<string, object> { { "@userId", userId } };

        var taskUser = DatabaseManager.Instance.QuerySingleAsync(_queryUser, parameters);
        var taskLastBrawler = DatabaseManager.Instance.QuerySingleAsync(_queryLastBrawler, parameters);
        await Task.WhenAll(taskUser, taskLastBrawler);

        var userRow = taskUser.Result;
        if (userRow != null)
        {
            nicknameText.text = DbHelper.GetString(userRow, "nickname");
            totalTrophiesText.text = DbHelper.GetLong(userRow, "total_trophies").ToString();
            blingText.text = DbHelper.GetInt(userRow, "bling").ToString();
            coinsText.text = DbHelper.GetInt(userRow, "coins").ToString();
            gemsText.text = DbHelper.GetInt(userRow, "gems").ToString();
        }

        var brawlerRow = taskLastBrawler.Result;
        if (brawlerRow != null)
        {
            _lastBrawlerId = DbHelper.GetInt(brawlerRow, "brawler_id");
            lastBrawlerTrophiesText.text = DbHelper.GetInt(brawlerRow, "trophies").ToString();
            lastBrawlerLevelText.text = DbHelper.GetInt(brawlerRow, "level").ToString();

            if (portraitProvider != null && portraitProvider.TryGetPortraitByID(_lastBrawlerId, out var sprite))
            {
                lastBrawlerPortrait.sprite = sprite;
            }
        }
    }

    private void OnLastBrawlerClicked()
    {
        if (_lastBrawlerId <= 0)
        {
            return;
        }
        SessionManager.Instance.SetSelectedBrawler(_lastBrawlerId);
        SceneManager.LoadScene("BrawlerDetails");
    }
}