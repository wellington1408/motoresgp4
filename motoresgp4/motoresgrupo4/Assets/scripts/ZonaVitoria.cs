using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ZonaVitoria : MonoBehaviour
{
    [SerializeField] private GameObject painel;
    [SerializeField] private TMP_Text texto;
    [SerializeField] private float alturaDaZona = 3f;
    [SerializeField] private float margemLateral = 0.9f;

    private Renderer rend;
    private Jogador jogador;
    private bool concluida;

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
    }

    private void Start()
    {
        jogador = FindFirstObjectByType<Jogador>();
        if (painel != null) painel.SetActive(false);
    }

    private Bounds CalcularZona(Renderer r)
    {
        Bounds b = r.bounds;
        Vector3 tamanho = new Vector3(b.size.x * margemLateral, b.size.y + alturaDaZona, b.size.z * margemLateral);
        Vector3 centro = new Vector3(b.center.x, b.min.y + tamanho.y * 0.5f, b.center.z);
        return new Bounds(centro, tamanho);
    }

    private void Update()
    {
        if (concluida)
        {
            if (Keyboard.current != null &&
                (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame))
            {
                GameManager.Instance.IrParaProximaFase();
            }
            return;
        }

        if (jogador == null || rend == null || GameManager.Instance == null) return;

        if (CalcularZona(rend).Contains(jogador.Corpo.position))
            Concluir();
    }

    private void OnDrawGizmos()
    {
        Renderer r = rend != null ? rend : GetComponentInChildren<Renderer>();
        if (r == null) return;
        Gizmos.color = Color.yellow;
        Bounds zona = CalcularZona(r);
        Gizmos.DrawWireCube(zona.center, zona.size);
    }

    private void Concluir()
    {
        concluida = true;
        GameManager gm = GameManager.Instance;
        gm.ConcluirFase();

        int total = 0;
        foreach (Moeda moeda in FindObjectsByType<Moeda>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            total += moeda.Valor;

        string acao = gm.TemProximaFase
            ? "Pressione ENTER para ir para a próxima fase"
            : "Pressione ENTER para voltar ao menu";

        texto.text = $"Fase concluída!\nMoedas: {gm.Moedas} / {total}\n{acao}";
        painel.SetActive(true);
        Time.timeScale = 0f;
    }
}