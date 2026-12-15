using System.Collections;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private float alturaExtra = 0.3f;
    [SerializeField] private float alturaDaZona = 3f;
    [SerializeField] private float margemLateral = 0.9f;

    private Renderer rend;
    private Jogador jogador;

    private Bounds CalcularZona(Renderer r)
    {
        Bounds b = r.bounds;
        Vector3 tamanho = new Vector3(b.size.x * margemLateral, b.size.y + alturaDaZona, b.size.z * margemLateral);
        Vector3 centro = new Vector3(b.center.x, b.min.y + tamanho.y * 0.5f, b.center.z);
        return new Bounds(centro, tamanho);
    }

    private Vector3 CalcularPonto(Renderer r)
    {
        Bounds b = r.bounds;
        return new Vector3(b.center.x, b.max.y + alturaExtra, b.center.z);
    }

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
    }

    private IEnumerator Start()
    {
        jogador = FindFirstObjectByType<Jogador>();
        if (jogador == null || GameManager.Instance == null) yield break;

        Debug.Log($"Checkpoint Start | TemCheckpoint={GameManager.Instance.TemCheckpoint} | ponto={CalcularPonto(rend)}");

        if (!GameManager.Instance.TemCheckpoint) yield break;

        jogador.Teleportar(CalcularPonto(rend));
        yield return new WaitForFixedUpdate();
        jogador.Teleportar(CalcularPonto(rend));
    }

    private void Update()
    {
        if (jogador == null || rend == null || GameManager.Instance == null) return;
        if (GameManager.Instance.TemCheckpoint) return;

        if (CalcularZona(rend).Contains(jogador.Corpo.position))
        {
            GameManager.Instance.AtivarCheckpoint();
            Debug.Log("Checkpoint salvo");
        }
    }

    private void OnDrawGizmos()
    {
        Renderer r = rend != null ? rend : GetComponentInChildren<Renderer>();
        if (r == null) return;

        Bounds zona = CalcularZona(r);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(zona.center, zona.size);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(CalcularPonto(r), 0.2f);
    }
}