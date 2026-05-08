using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena BrawlerDetails. Carga los detalles de un brawler seleccionado en Brawlers, mostrando su portrait, nombre, clase, rareza, descripción, estadísticas escaladas por nivel y descripción de su habilidad estelar (si tiene). Al hacer click en el botón de volver, se regresa a la escena Brawlers.
[DisallowMultipleComponent]
public sealed class BrawlerDetailsController : MonoBehaviour
{
    [Header("Cabecera")]
    [SerializeField] private TMP_Text brawlerNameText;
    [SerializeField] private TMP_Text classNameText;
    [SerializeField] private TMP_Text rarityNameText;
    [SerializeField] private TMP_Text trophiesText;
    [SerializeField] private Image portraitImage;

    [Header("Descripción")]
    [SerializeField] private TMP_Text brawlerDescriptionText;
    [SerializeField] private TMP_Text traitDescriptionText;

    [Header("Stats (escalados por nivel)")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text projectilesText;
    [SerializeField] private TMP_Text superNameText;

    [Header("Navegación")]
    [SerializeField] private Button backButton;

    [Header("Providers")]
    [SerializeField] private PortraitProvider portraitProvider;

    private string _query;

    private async void Start()
    {
        _query = DatabaseManager.Instance.LoadQuery("brawler_details.sql");

        backButton.onClick.AddListener(() => SceneManager.LoadScene("Brawlers"));

        var brawlerId = SessionManager.Instance.SelectedBrawlerId;
        var userId = SessionManager.Instance.CurrentUserId;

        var row = await DatabaseManager.Instance.QuerySingleAsync(
            _query,
            new Dictionary<string, object>
            {
                { "@brawlerId", brawlerId },
                { "@userId",    userId    }
            });

        if (row == null)
        {
            return;
        }
        PopulateUI(row);
    }

    private void PopulateUI(Dictionary<string, object> row)
    {
        var id = DbHelper.GetInt(row, "brawler_id");
        var level = DbHelper.GetInt(row, "level");
        var projectiles = DbHelper.GetInt(row, "projectiles_per_attack");
        var trait = DbHelper.GetString(row, "trait_description", null);

        brawlerNameText.text = DbHelper.GetString(row, "brawler_name");
        classNameText.text = DbHelper.GetString(row, "class_name");
        rarityNameText.text = DbHelper.GetString(row, "rarity_name");
        trophiesText.text = DbHelper.GetInt(row, "trophies").ToString();
        brawlerDescriptionText.text = DbHelper.GetString(row, "brawler_description");
        levelText.text = level.ToString();
        superNameText.text = DbHelper.GetString(row, "super_name");

        healthText.text = DbHelper.GetLong(row, "scaled_health").ToString();
        damageText.text = DbHelper.GetLong(row, "scaled_damage").ToString();

        if (projectilesText != null)
        {
            var showProjectiles = projectiles > 1;
            projectilesText.gameObject.SetActive(showProjectiles);
            if (showProjectiles)
            {
                projectilesText.text = "x" + projectiles;
            }
        }

        if (traitDescriptionText != null)
        {
            var hasTrait = !string.IsNullOrEmpty(trait) && trait != "-";
            traitDescriptionText.gameObject.SetActive(hasTrait);
            traitDescriptionText.text = trait ?? string.Empty;
        }

        if (portraitProvider != null && portraitProvider.TryGetPortraitByID(id, out var sprite))
        {
            portraitImage.sprite = sprite;
        }
    }
}