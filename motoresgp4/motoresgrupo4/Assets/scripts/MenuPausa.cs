using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject painel;
    [SerializeField] private Button botaoSalvar;
    [SerializeField] private Button botaoCarregar;
    [SerializeField] private Button botaoMenu;
    [SerializeField] private TMP_Text mensagem;

    private bool pausado;
    private CursorLockMode travaAnterior;
    private bool cursorVisivelAnterior;

    private void Start()
    {
        painel.SetActive(false);
        botaoSalvar.onClick.AddListener(Salvar);
        botaoCarregar.onClick.AddListener(Carregar);
        botaoMenu.onClick.AddListener(VoltarAoMenu);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.pKey.wasPressedThisFrame) return;

        if (pausado) Retomar();
        else if (Time.timeScale != 0f) Pausar();
    }

    private void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;

        travaAnterior = Cursor.lockState;
        cursorVisivelAnterior = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (mensagem != null) mensagem.text = "";
        painel.SetActive(true);
    }

    private void Retomar()
    {
        pausado = false;
        Time.timeScale = 1f;
        RestaurarCursor();
        painel.SetActive(false);
    }

    private void RestaurarCursor()
    {
        Cursor.lockState = travaAnterior;
        Cursor.visible = cursorVisivelAnterior;
    }

    private void Salvar()
    {
        GameManager.Instance.SalvarJogo();
        Avisar("Jogo salvo!");
    }

    private void Carregar()
    {
        if (GameManager.Instance.CarregarDoSlot(SaveSystem.SlotManual))
            RestaurarCursor();
        else
            Avisar("Nenhum jogo salvo no slot 1.");
    }

    private void VoltarAoMenu()
    {
        GameManager.Instance.IrParaMenu();
    }

    private void Avisar(string texto)
    {
        if (mensagem != null) mensagem.text = texto;
    }
}