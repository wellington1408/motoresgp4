using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bala : MonoBehaviour
{
    [SerializeField] private float velocidade = 15f;
    [SerializeField] private float tempoDeVida = 3f;

    private Rigidbody rb;
    private float tempoRestante;
    private bool noPool;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Disparar(Vector3 posicao, Vector3 direcao)
    {
        transform.SetPositionAndRotation(posicao, Quaternion.LookRotation(direcao));
        rb.linearVelocity = direcao * velocidade;
        tempoRestante = tempoDeVida;
        noPool = false;
    }

    private void Update()
    {
        tempoRestante -= Time.deltaTime;
        if (tempoRestante <= 0f) Liberar();
    }

    private void FixedUpdate()
    {
        if (noPool) return;

        for (int i = Moeda.Ativas.Count - 1; i >= 0; i--)
        {
            Moeda moeda = Moeda.Ativas[i];
            if (moeda.Contem(transform.position))
            {
                moeda.ReceberTiro();
                Liberar();
                return;
            }
        }
    }

    private void Liberar()
    {
        if (noPool) return;
        noPool = true;
        rb.linearVelocity = Vector3.zero;

        if (BalaPool.Instance == null)
        {
            Destroy(gameObject);
            return;
        }
        BalaPool.Instance.Pool.Release(this);
    }
}