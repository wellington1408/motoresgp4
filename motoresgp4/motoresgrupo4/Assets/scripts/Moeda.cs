using System.Collections.Generic;
using UnityEngine;

public class Moeda : MonoBehaviour
{
    public static readonly List<Moeda> Ativas = new List<Moeda>();

    [SerializeField] private int tirosParaColetar = 5;
    [SerializeField] private int valor = 1;
    [SerializeField] private float giroPorSegundo = 90f;
    [SerializeField] private float folgaDeAcerto = 1f;

    private int vidaAtual;
    private Renderer rend;

    public int Id => transform.GetSiblingIndex();
    public int Valor => valor;
    public bool Coletada { get; private set; }
    public Vector3 PontoDeMira => rend != null ? rend.bounds.center : transform.position;

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
    }

    private void OnEnable()
    {
        vidaAtual = tirosParaColetar;
        Coletada = false;
        Ativas.Add(this);
    }

    private void OnDisable()
    {
        Ativas.Remove(this);
    }

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.FoiColetada(Id))
            gameObject.SetActive(false);
    }

    private void Update()
    {
        transform.Rotate(0f, giroPorSegundo * Time.deltaTime, 0f, Space.World);
    }

    public bool Contem(Vector3 ponto)
    {
        if (rend == null) return (ponto - transform.position).sqrMagnitude < 0.5f;
        Bounds area = rend.bounds;
        area.Expand(folgaDeAcerto);
        return area.Contains(ponto);
    }

    [ContextMenu("Testar tiro")]
    public void ReceberTiro()
    {
        if (Coletada) return;
        vidaAtual--;
        if (vidaAtual <= 0) Coletar();
    }

    private void Coletar()
    {
        Coletada = true;
        GameManager.Instance.AdicionarMoedas(valor);
        EventChannel.MoedaColetada(Id);
        gameObject.SetActive(false);
    }
}