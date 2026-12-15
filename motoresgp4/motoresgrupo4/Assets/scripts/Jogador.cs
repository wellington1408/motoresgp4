using UnityEngine;

public class Jogador : MonoBehaviour
{
    [SerializeField] private Transform corpo;
    [SerializeField] private float limiteDeQueda = -10f;

    private bool reiniciando;

    public Transform Corpo => corpo != null ? corpo : transform;

    private void Awake()
    {
        if (corpo != null) return;

        CharacterController controle = GetComponentInChildren<CharacterController>();
        if (controle != null)
        {
            corpo = controle.transform;
            return;
        }

        Rigidbody rb = GetComponentInChildren<Rigidbody>();
        if (rb != null) corpo = rb.transform;
    }

    private void Update()
    {
        if (reiniciando) return;

        if (Corpo.position.y < limiteDeQueda)
        {
            reiniciando = true;
            GameManager.Instance.RecarregarFase();
        }
    }

    public void Teleportar(Vector3 posicao)
    {
        Debug.Log($"Teleportando {Corpo.name} para {posicao}");

        CharacterController controle = Corpo.GetComponent<CharacterController>();
        if (controle != null) controle.enabled = false;

        Corpo.position = posicao;

        Rigidbody rb = Corpo.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.position = posicao;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (controle != null) controle.enabled = true;
        Physics.SyncTransforms();
    }
}