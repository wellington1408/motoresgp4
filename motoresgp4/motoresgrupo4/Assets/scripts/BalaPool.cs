using UnityEngine;
using UnityEngine.Pool;

public class BalaPool : MonoBehaviour
{
    public static BalaPool Instance { get; private set; }
    public ObjectPool<Bala> Pool { get; private set; }

    [SerializeField] private Bala balaPrefab;
    [SerializeField] private int capacidadeInicial = 20;
    [SerializeField] private int tamanhoMaximo = 100;

    private void Awake()
    {
        Instance = this;
        Pool = new ObjectPool<Bala>(Criar, Obter, Devolver, Destruir,
            true, capacidadeInicial, tamanhoMaximo);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private Bala Criar() => Instantiate(balaPrefab, transform);
    private void Obter(Bala bala) => bala.gameObject.SetActive(true);
    private void Devolver(Bala bala) => bala.gameObject.SetActive(false);

    private void Destruir(Bala bala)
    {
        if (bala != null) Destroy(bala.gameObject);
    }

    public void Atirar(Vector3 posicao, Vector3 direcao)
    {
        Bala bala = Pool.Get();
        bala.Disparar(posicao, direcao);
    }
}