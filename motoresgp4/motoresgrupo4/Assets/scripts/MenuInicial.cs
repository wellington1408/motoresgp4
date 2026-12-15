using TMPro;
using UnityEngine;

public class MenuInicial : MonoBehaviour
{
    [SerializeField] private GameObject botaoContinuar;
    [SerializeField] private TMP_Text mensagem;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (mensagem != null) mensagem.text = "";

        bool temAutosave = SaveSystem.Instance != null && SaveSystem.Instance.ExisteSave(SaveSystem.SlotAuto);
        botaoContinuar.SetActive(temAutosave);
    }

    public void Continuar()
    {
        if (!GameManager.Instance.CarregarDoSlot(SaveSystem.SlotAuto))
            Avisar("Não foi possível carregar o autosave.");
    }

    public void NovoJogo()
    {
        GameManager.Instance.NovoJogo();
    }

    public void Carregar()
    {
        if (!GameManager.Instance.CarregarDoSlot(SaveSystem.SlotManual))
            Avisar("Nenhum jogo salvo no slot 1.");
    }

    public void Sair()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void Avisar(string texto)
    {
        if (mensagem != null) mensagem.text = texto;
    }
}