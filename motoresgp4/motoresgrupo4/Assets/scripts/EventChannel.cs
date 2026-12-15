using System;

public static class EventChannel
{
    public static event Action<int> OnMoedasMudou;  
    public static event Action<int> OnMoedaColetada;

    public static void MoedasMudou(int total) => OnMoedasMudou?.Invoke(total);
    public static void MoedaColetada(int id) => OnMoedaColetada?.Invoke(id);
}