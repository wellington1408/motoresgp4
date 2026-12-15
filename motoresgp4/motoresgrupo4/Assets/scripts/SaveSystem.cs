using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    public const int SlotAuto = 0;
    public const int SlotManual = 1;
    private const int TotalSlots = 2;

    private SaveData[] saveDatas;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CriarSeNaoExistir()
    {
        if (Instance == null)
            new GameObject("SaveSystem").AddComponent<SaveSystem>();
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

        saveDatas = new SaveData[TotalSlots];
        for (int i = 0; i < TotalSlots; i++)
            saveDatas[i] = new SaveData();
    }

    private string Caminho(int slot) => Path.Combine(Application.persistentDataPath, $"save{slot}.dat");

    public string PastaDeSave => Application.persistentDataPath;

    public bool ExisteSave(int slot) => File.Exists(Caminho(slot));

    public SaveData GetData(int slot) => saveDatas[slot];

    public void SetData(int slot, SaveData dados)
    {
        saveDatas[slot] = dados.Clonar();
    }

    public void SaveDataInFile(int slot)
    {
        File.WriteAllText(Caminho(slot), Encryptor.Encrypt(saveDatas[slot].ToJson()));
    }

    public bool LoadDataInFile(int slot)
    {
        if (!File.Exists(Caminho(slot))) return false;

        try
        {
            string json = Encryptor.Decrypt(File.ReadAllText(Caminho(slot)));
            SaveData dados = new SaveData();
            dados.FromJson(json);
            saveDatas[slot] = dados;
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public void CopiarSlot(int origem, int destino)
    {
        saveDatas[destino] = saveDatas[origem].Clonar();
        SaveDataInFile(destino);
    }

    [Serializable]
    public class SaveData
    {
        public int fase;
        public bool temCheckpoint;
        public int moedasCheckpoint;
        public List<int> moedasColetadas = new List<int>();

        public string ToJson() => JsonUtility.ToJson(this);

        public void FromJson(string json) => JsonUtility.FromJsonOverwrite(json, this);

        public SaveData Clonar()
        {
            SaveData copia = new SaveData();
            copia.FromJson(ToJson());
            return copia;
        }
    }

    private static class Encryptor
    {
        private const string IV = "1a1a1a1a1a1a1a1a";
        private const string Key = "1a1a1a1a1a1a1a1a1a1a1a1a1a1a1a13";

        private static Aes CriarAes()
        {
            Aes aes = Aes.Create();
            aes.BlockSize = 128;
            aes.KeySize = 256;
            aes.Key = Encoding.UTF8.GetBytes(Key);
            aes.IV = Encoding.UTF8.GetBytes(IV);
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;
            return aes;
        }

        public static string Encrypt(string texto)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(texto);
            using (Aes aes = CriarAes())
            using (ICryptoTransform enc = aes.CreateEncryptor())
            {
                return Convert.ToBase64String(enc.TransformFinalBlock(bytes, 0, bytes.Length));
            }
        }

        public static string Decrypt(string cifrado)
        {
            byte[] bytes = Convert.FromBase64String(cifrado);
            using (Aes aes = CriarAes())
            using (ICryptoTransform dec = aes.CreateDecryptor())
            {
                return Encoding.UTF8.GetString(dec.TransformFinalBlock(bytes, 0, bytes.Length));
            }
        }
    }
}