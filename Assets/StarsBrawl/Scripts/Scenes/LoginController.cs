using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// este script sirve para controlar la escena Login. Permite al usuario introducir su ID de jugador para iniciar sesión. Al hacer click en el botón de confirmar, se verifica si el ID existe en la base de datos. Si es correcto, se guarda el ID en SessionManager y se carga la escena MainMenu. Si no, se muestra un mensaje de error debajo del botón. Mientras se verifica el ID, el botón queda deshabilitado y se muestra un mensaje de "Verificando...".
[DisallowMultipleComponent]
public sealed class LoginController : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private TMP_InputField playerIdInput;
    [SerializeField] private Button confirmButton;
    [SerializeField] private TMP_Text feedbackText;

    private string _loginQuery;
    private bool _isLoading;

    private void Start()
    {
        _loginQuery = DatabaseManager.Instance.LoadQuery("login_verify.sql");

        confirmButton.onClick.AddListener(OnConfirmClicked);

        if (feedbackText != null)
        {
            feedbackText.text = string.Empty;
        }
    }

    private async void OnConfirmClicked()
    {
        if (_isLoading)
        {
            return;
        }

        var userId = playerIdInput.text.Trim();
        if (string.IsNullOrEmpty(userId))
        {
            SetFeedback("Introduce un ID de jugador.");
            return;
        }

        _isLoading = true;
        confirmButton.interactable = false;
        SetFeedback("Verificando...");

        var row = await DatabaseManager.Instance.QuerySingleAsync( _loginQuery, new Dictionary<string, object> { { "@userId", userId } });

        _isLoading = false;

        if (row != null)
        {
            SessionManager.Instance.SetUser(userId);
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            SetFeedback("ID no encontrado. Inténtalo de nuevo.");
            confirmButton.interactable = true;
        }
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
        }
    }
}