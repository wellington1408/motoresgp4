using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text textoMoedas;

    private void OnEnable()
    {
        EventChannel.OnMoedasMudou += Atualizar;
        if (GameManager.Instance != null) Atualizar(GameManager.Instance.Moedas);
    }

    private void OnDisable()
    {
        EventChannel.OnMoedasMudou -= Atualizar;
    }

    private void Atualizar(int total)
    {
        textoMoedas.text = $"Moedas: {total}";
    }
}