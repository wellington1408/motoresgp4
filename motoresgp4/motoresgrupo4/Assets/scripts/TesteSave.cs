using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TesteSave : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current == null || SaveSystem.Instance == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SaveSystem.SaveData dados = SaveSystem.Instance.GetData(SaveSystem.SlotManual);
            dados.fase = 1;
            dados.temCheckpoint = true;
            dados.moedasCheckpoint = 7;
            dados.moedasColetadas = new List<int> { 0, 2 };
            SaveSystem.Instance.SaveDataInFile(SaveSystem.SlotManual);
            Debug.Log("Salvou no slot 1 em: " + SaveSystem.Instance.PastaDeSave);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            bool ok = SaveSystem.Instance.LoadDataInFile(SaveSystem.SlotManual);
            SaveSystem.SaveData dados = SaveSystem.Instance.GetData(SaveSystem.SlotManual);
            Debug.Log($"Carregou: {ok} | fase {dados.fase} | checkpoint {dados.temCheckpoint} | moedas {dados.moedasCheckpoint} | coletadas {dados.moedasColetadas.Count}");
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SaveSystem.Instance.CopiarSlot(SaveSystem.SlotManual, SaveSystem.SlotAuto);
            Debug.Log("Copiou slot 1 para o slot 0. Existe slot 0: " + SaveSystem.Instance.ExisteSave(SaveSystem.SlotAuto));
        }
    }
}