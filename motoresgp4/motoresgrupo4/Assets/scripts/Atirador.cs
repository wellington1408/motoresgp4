using UnityEngine;
using UnityEngine.InputSystem;

public class Atirador : MonoBehaviour
{
    [SerializeField] private Transform pontoDeTiro;
    [SerializeField] private float tirosPorSegundo = 4f;
    [SerializeField] private float alcance = 30f;

    private float proximoTiro;

    private Vector3 Origem => pontoDeTiro != null ? pontoDeTiro.position : transform.position + Vector3.up;

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        bool apertou = (Keyboard.current != null && Keyboard.current.fKey.isPressed)
                       || (Mouse.current != null && Mouse.current.leftButton.isPressed);

        if (!apertou || Time.time < proximoTiro) return;

        Moeda alvo = MoedaMaisProxima();
        if (alvo == null || BalaPool.Instance == null) return;

        Vector3 direcao = (alvo.PontoDeMira - Origem).normalized;
        BalaPool.Instance.Atirar(Origem, direcao);
        proximoTiro = Time.time + 1f / tirosPorSegundo;
    }

    private Moeda MoedaMaisProxima()
    {
        Moeda maisProxima = null;
        float menor = alcance * alcance;

        foreach (Moeda moeda in Moeda.Ativas)
        {
            float d = (moeda.PontoDeMira - Origem).sqrMagnitude;
            if (d < menor)
            {
                menor = d;
                maisProxima = moeda;
            }
        }
        return maisProxima;
    }
}