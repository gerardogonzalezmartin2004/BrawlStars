using UnityEngine;

// este script sirve para manejar la sesión del usuario en toda la aplicación. Es un singleton que se mantiene entre escenas y almacena el ID del usuario logueado, el ID del brawler seleccionado (para mostrar sus detalles), el ID de la partida seleccionada (para mostrar sus detalles) y el ID del usuario actualmente visto (que puede ser el usuario logueado o un oponente, para mostrar sus detalles). Proporciona métodos para actualizar estos datos desde las distintas escenas.
[DisallowMultipleComponent]
public sealed class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }

    public string CurrentUserId { get; private set; }

    public int SelectedBrawlerId { get; private set; }

    public int SelectedMatchId { get; private set; }

    public string ViewedUserId { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetUser(string userId)
    {
        CurrentUserId = userId;
        ViewedUserId = userId;
    }

    public void SetSelectedBrawler(int brawlerId) => SelectedBrawlerId = brawlerId;
    public void SetSelectedMatch(int matchId) => SelectedMatchId = matchId;
    public void SetViewedUser(string userId) => ViewedUserId = userId;
}