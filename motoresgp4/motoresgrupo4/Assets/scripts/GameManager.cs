using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static readonly string[] Fases = { "Fase1", "Fase2" };
    public const string CenaMenu = "MenuInicial";

    public int FaseAtual { get; private set; }
    public int Moedas { get; private set; }
    public bool TemCheckpoint { get; private set; }
    public int MoedasCheckpoint { get; private set; }
    public bool TemProximaFase => FaseAtual + 1 < Fases.Length;

    private List<int> coletadasAtuais = new List<int>();
    private List<int> coletadasCheckpoint = new List<int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CriarSeNaoExistir()
    {
        if (Instance == null)
            new GameObject("GameManager").AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        EventChannel.OnMoedaColetada += RegistrarMoedaColetada;
    }

    private void OnDestroy()
    {
        if (Instance == this) EventChannel.OnMoedaColetada -= RegistrarMoedaColetada;
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "_Boot")
            SceneManager.LoadScene(CenaMenu);
    }

    private void RegistrarMoedaColetada(int id)
    {
        if (!coletadasAtuais.Contains(id)) coletadasAtuais.Add(id);
    }

    public bool FoiColetada(int id) => coletadasAtuais.Contains(id);

    public void IrParaMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(CenaMenu);
    }

    public void NovoJogo() => CarregarFase(0);

    public void CarregarFase(int indice)
    {
        FaseAtual = indice;
        TemCheckpoint = false;
        MoedasCheckpoint = 0;
        coletadasCheckpoint.Clear();
        coletadasAtuais.Clear();
        DefinirMoedas(0);
        Time.timeScale = 1f;
        SceneManager.LoadScene(Fases[indice]);
    }

    public void RecarregarFase()
    {
        coletadasAtuais = TemCheckpoint ? new List<int>(coletadasCheckpoint) : new List<int>();
        DefinirMoedas(TemCheckpoint ? MoedasCheckpoint : 0);
        Time.timeScale = 1f;
        SceneManager.LoadScene(Fases[FaseAtual]);
    }

    public void ConcluirFase()
    {
        if (!TemProximaFase) return;

        SaveSystem.SaveData dados = new SaveSystem.SaveData();
        dados.fase = FaseAtual + 1;
        SaveSystem.Instance.SetData(SaveSystem.SlotAuto, dados);
        SaveSystem.Instance.SaveDataInFile(SaveSystem.SlotAuto);
    }

    public void IrParaProximaFase()
    {
        if (TemProximaFase) CarregarFase(FaseAtual + 1);
        else IrParaMenu();
    }

    public void AdicionarMoedas(int valor)
    {
        Moedas += valor;
        EventChannel.MoedasMudou(Moedas);
    }

    public void DefinirMoedas(int valor)
    {
        Moedas = valor;
        EventChannel.MoedasMudou(Moedas);
    }

    public void AtivarCheckpoint()
    {
        TemCheckpoint = true;
        MoedasCheckpoint = Moedas;
        coletadasCheckpoint = new List<int>(coletadasAtuais);
        Autosave();
    }

    private SaveSystem.SaveData GerarDados()
    {
        SaveSystem.SaveData dados = new SaveSystem.SaveData();
        dados.fase = FaseAtual;
        dados.temCheckpoint = TemCheckpoint;
        dados.moedasCheckpoint = MoedasCheckpoint;
        dados.moedasColetadas = new List<int>(coletadasCheckpoint);
        return dados;
    }

    public void Autosave()
    {
        SaveSystem.Instance.SetData(SaveSystem.SlotAuto, GerarDados());
        SaveSystem.Instance.SaveDataInFile(SaveSystem.SlotAuto);
    }

    public void SalvarJogo()
    {
        SaveSystem.Instance.SetData(SaveSystem.SlotManual, GerarDados());
        SaveSystem.Instance.SaveDataInFile(SaveSystem.SlotManual);
        SaveSystem.Instance.CopiarSlot(SaveSystem.SlotManual, SaveSystem.SlotAuto);
    }

    public bool CarregarDoSlot(int slot)
    {
        SaveSystem save = SaveSystem.Instance;
        if (!save.LoadDataInFile(slot)) return false;

        SaveSystem.SaveData dados = save.GetData(slot);
        if (slot != SaveSystem.SlotAuto) save.CopiarSlot(slot, SaveSystem.SlotAuto);

        FaseAtual = Mathf.Clamp(dados.fase, 0, Fases.Length - 1);
        TemCheckpoint = dados.temCheckpoint;
        MoedasCheckpoint = dados.moedasCheckpoint;
        coletadasCheckpoint = new List<int>(dados.moedasColetadas);
        RecarregarFase();
        return true;
    }
}