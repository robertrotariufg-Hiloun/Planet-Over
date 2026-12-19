
using System.Collections.Generic;
using UnityEngine;

// Gestor unic de dades de la partida. Es mante entre canvis d'escena.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("TEST")]
    public bool startsExpedition = true;

    private bool timerConfigured = false;


    public GameData Data { get; private set; }
    public int CurrentDay { get; private set; } = 1;
    public float ElapsedTime { get; private set; }
    public bool ExpeditionDone { get; private set; }
    public bool ExpeditionActive { get; private set; }

    // Crafteo
    public Receta ArmaActual { get; private set; }
    public Receta ArmaduraActual { get; private set; }
    public float ExtraDamage { get; private set; }
    public float ExtraMaxLife { get; private set; }
    public bool PropulsoresCrafteados { get; private set; }

    public bool HasPlayerStats { get; private set; }
    public float PlayerLife { get; private set; }
    public float PlayerHunger { get; private set; }
    public bool IsPlayer2 { get; private set; }

    private int[] resourcesCollected;
    private readonly HashSet<string> collectedWorldObjects =
        new HashSet<string>();

    private bool resolvedThisExpedition;

    public static GameManager GetOrCreate(GameData initialData)
    {
        if (Instance != null)
        {
            Instance.EnsureData(initialData);
            return Instance;
        }

        GameObject go = new GameObject("GameManager");
        GameManager manager = go.AddComponent<GameManager>();
        manager.EnsureData(initialData);
        return manager;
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
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void EnsureData(GameData initialData)
    {
        if (Data == null && initialData != null)
        {
            Data = initialData;

            if (Data.inventarioUsuario == null)
                Data.inventarioUsuario = new List<Receta>();

            if (Data.recursos == null)
                Data.recursos = new Recursos[0];
        }

        if (Data != null &&
            (resourcesCollected == null ||
             resourcesCollected.Length != Data.recursos.Length))
        {
            resourcesCollected = new int[Data.recursos.Length];
        }
    }

    public void ConfigureExpeditionTimer(float duration)
    {
        if (!timerConfigured && duration > 0f)
        {
            DayDuration = duration;
            timerConfigured = true;

            Debug.Log("Durada del dia configurada: " + DayDuration);
        }
    }

    public float DayDuration { get; private set; } = 300f;

    public void BeginExpedition()
    {
        // No permetem una altra expedició si ja n'hi ha una activa,
        // si ja s'ha completat el dia o si s'ha resolt i falta tornar a la nau.
        if (ExpeditionDone || ExpeditionActive || resolvedThisExpedition)
            return;

        ExpeditionActive = true;
        resolvedThisExpedition = false;

        if (Data != null && Data.recursos != null)
            resourcesCollected = new int[Data.recursos.Length];

        Debug.Log("Expedició iniciada. Dia " + CurrentDay);
    }

    public void AdvanceTime(float deltaTime)
    {
        if (!ExpeditionActive || ExpeditionDone ||
            resolvedThisExpedition)
            return;

        ElapsedTime += deltaTime;

        if (ElapsedTime > DayDuration)
            ElapsedTime = DayDuration;
    }

    public bool IsTimeExpired => ElapsedTime >= DayDuration;

    public void AddResource(TipoRecurso type, int amount)
    {
        if (Data == null || Data.recursos == null)
            return;

        for (int i = 0; i < Data.recursos.Length; i++)
        {
            if (Data.recursos[i].tipo != type)
                continue;

            Data.recursos[i].cantidad =
                Mathf.Max(0, Data.recursos[i].cantidad + amount);

            if (amount > 0 && ExpeditionActive &&
                !ExpeditionDone && resourcesCollected != null &&
                i < resourcesCollected.Length)
            {
                resourcesCollected[i] += amount;
            }

            return;
        }

        Debug.LogWarning("GameManager: no s'ha trobat el recurs " + type);

 
    }

    public int GetResourceAmount(TipoRecurso type)
    {
        if (Data == null || Data.recursos == null)
            return 0;

        foreach (Recursos resource in Data.recursos)
        {
            if (resource.tipo == type)
                return resource.cantidad;
        }

        return 0;
    }

    public int GetCollectedThisExpedition(int index)
    {
        if (resourcesCollected == null ||
            index < 0 || index >= resourcesCollected.Length)
            return 0;

        return resourcesCollected[index];
    }

    // escaped=true conserva el 100%; escaped=false perd la meitat.
    public void ResolveExpedition(bool escaped)
    {
        if (resolvedThisExpedition || ExpeditionDone)
            return;

        resolvedThisExpedition = true;
        ExpeditionActive = false;

        if (!escaped && Data != null &&
            Data.recursos != null && resourcesCollected != null)
        {
            for (int i = 0;
                 i < Data.recursos.Length &&
                 i < resourcesCollected.Length; i++)
            {
                int lost = Mathf.CeilToInt(
                    resourcesCollected[i] / 2f
                );

                Data.recursos[i].cantidad =
                    Mathf.Max(0, Data.recursos[i].cantidad - lost);
            }
        }
    }

    // Es crida quan el jugador prem CONTINUAR al EndDayPanel.
    // En aquest moment queda bloquejada una nova expedició fins que dormi.
    public void ConfirmExpeditionReturned()
    {
        if (!resolvedThisExpedition)
            return;

        ExpeditionDone = true;

        // Posem el temps al final del dia.
        ElapsedTime = DayDuration;
    }

    public void SleepNextDay()
    {
        CurrentDay++;
        ElapsedTime = 0f;
        ExpeditionDone = false;
        ExpeditionActive = false;
        resolvedThisExpedition = false;

        if (Data != null && Data.recursos != null)
            resourcesCollected = new int[Data.recursos.Length];

        Debug.Log("Comença el dia " + CurrentDay + ". Hora: 08:00");
        // DEBUG PLANET OVER - DESPRÉS DE DORMIR
        DebugInventory("JUGADOR DESPERTAT - NOU DIA");
    }

    public string GetTimeString(int startHour, int endHour)
    {
        float progress = DayDuration <= 0f
            ? 0f
            : Mathf.Clamp01(ElapsedTime / DayDuration);

        float totalMinutes =
            (endHour - startHour) * 60f * progress;

        int hour = startHour +
            Mathf.FloorToInt(totalMinutes / 60f);

        int minute = Mathf.FloorToInt(totalMinutes % 60f);

        return hour.ToString("00") + ":" +
               minute.ToString("00");
    }

    public float GetTimeNormalized()
    {
        return DayDuration <= 0f
            ? 0f
            : Mathf.Clamp01(ElapsedTime / DayDuration);
    }

    public bool IsWorldObjectCollected(string id)
    {
        return !string.IsNullOrEmpty(id) &&
               collectedWorldObjects.Contains(id);
    }

    public void MarkWorldObjectCollected(string id)
    {
        if (!string.IsNullOrEmpty(id))
            collectedWorldObjects.Add(id);
    }

    public void ResetRun()
    {
        CurrentDay = 1;
        ElapsedTime = 0f;
        ExpeditionDone = false;
        ExpeditionActive = false;
        resolvedThisExpedition = false;
        collectedWorldObjects.Clear();

        if (Data != null && Data.recursos != null)
            resourcesCollected = new int[Data.recursos.Length];

        ArmaActual = null;
        ArmaduraActual = null;
        ExtraDamage = 0f;
        ExtraMaxLife = 0f;
        HasPlayerStats = false;
        IsPlayer2 = false;
        PropulsoresCrafteados = false;
    }

    public void FinishExpeditionDay()
    {
        ElapsedTime = DayDuration;
        Debug.Log("GM ID: " + GetInstanceID() +
          " | Temps guardat: " + ElapsedTime +
          " | Dia: " + CurrentDay);
    }

    public void SaveCraft(Receta receta)
    {
        switch (receta.tipo)
        {
            case TipoCrafteo.MejoraArma:
                ArmaActual = receta;
                ExtraDamage += receta.damageBonus;
                break;

            case TipoCrafteo.MejoraArmadura:
                ArmaduraActual = receta;
                break;

            case TipoCrafteo.VidaMaxima:
                ExtraMaxLife += receta.lifeBonus;
                break;

            case TipoCrafteo.Propulsores:                  
                PropulsoresCrafteados = true;
                break;
        }
    }

    public void SavePlayerStats(float life, float hunger)
    {
        PlayerLife = life;
        PlayerHunger = hunger;
        HasPlayerStats = true;
    }

    public void SetCurrentCharacter(bool player2)
    {
        IsPlayer2 = player2;
    }

    // ======================================================
    // DEBUG PLANET OVER - MOSTRAR INVENTARI
    // ES POT ELIMINAR DESPRÉS DE LES PROVES
    // ======================================================

    public void DebugInventory(string context)
    {
       /* Debug.Log("==========================================");
        Debug.Log("[DEBUG PLANET OVER] " + context);
        Debug.Log("[DEBUG] GAME MANAGER ID: " + GetInstanceID());
        Debug.Log("[DEBUG] DIA: " + CurrentDay);
        Debug.Log("[DEBUG] TEMPS: " + ElapsedTime);
        Debug.Log("[DEBUG] EXPEDICIÓ ACTIVA: " + ExpeditionActive);
        Debug.Log("[DEBUG] EXPEDICIÓ COMPLETADA: " + ExpeditionDone);

        if (Data != null && Data.recursos != null)
        {
            Debug.Log("[DEBUG] ===== INVENTARI ACTUAL =====");

            foreach (Recursos recurs in Data.recursos)
            {
                Debug.Log("[DEBUG] " + recurs.tipo + ": " + recurs.cantidad);
            }
        }

        Debug.Log("========== FINAL DEBUG PLANET OVER =========="); */
    }
}
