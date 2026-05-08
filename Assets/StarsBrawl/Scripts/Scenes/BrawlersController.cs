using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena Brawlers. Carga la lista de brawlers del usuario logueado, mostrando su portrait, nombre, trofeos y nivel. Al hacer click en una tarjeta de brawler, se muestra la escena BrawlerDetails con los detalles de ese brawler. También muestra el número de brawlers desbloqueados sobre el total.
[DisallowMultipleComponent]
public sealed class BrawlersController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text brawlerCountText;
    [SerializeField] private Transform listContainer;
    [SerializeField] private Button backButton;

    [Header("Prefabs")]
    [SerializeField] private BrawlerCardUI brawlerCardPrefab;

    [Header("Providers")]
    [SerializeField] private PortraitProvider portraitProvider;

    private string _queryCount;
    private string _queryList;

    private async void Start()
    {
        _queryCount = DatabaseManager.Instance.LoadQuery("brawlers_count.sql");
        _queryList = DatabaseManager.Instance.LoadQuery("brawlers_list.sql");

        backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var userId = SessionManager.Instance.CurrentUserId;
        var parameters = new Dictionary<string, object> { { "@userId", userId } };

        var taskCount = DatabaseManager.Instance.QuerySingleAsync(_queryCount, parameters);
        var taskList = DatabaseManager.Instance.QueryAsync(_queryList, parameters);
        await Task.WhenAll(taskCount, taskList);

        var countRow = taskCount.Result;
        if (countRow != null && brawlerCountText != null)
        {
            var unlocked = DbHelper.GetInt(countRow, "unlocked_count");
            var total = DbHelper.GetInt(countRow, "total_count");
            brawlerCountText.text = unlocked + "/" + total;
        }

        ClearList();
        foreach (var row in taskList.Result)
        {
            var brawlerId = DbHelper.GetInt(row, "brawler_id");
            var brawlerName = DbHelper.GetString(row, "name");
            var trophies = DbHelper.GetInt(row, "trophies");
            var level = DbHelper.GetInt(row, "level");

            portraitProvider.TryGetPortraitByID(brawlerId, out var portrait);

            var card = Instantiate(brawlerCardPrefab, listContainer);
            card.Setup(brawlerId, brawlerName, trophies, level, portrait, () =>
            {
                SessionManager.Instance.SetSelectedBrawler(brawlerId);
                SceneManager.LoadScene("BrawlerDetails");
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