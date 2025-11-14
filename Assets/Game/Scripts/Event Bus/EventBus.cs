using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class EventBus
{
    private static readonly Dictionary<Type, List<Action<object>>> EventHandlers = new();
    private static readonly Dictionary<Delegate, Action<object>> HandlerWrappers = new();

    public static void Subscribe<T>(Action<T> handler) where T : class
    {
        var _eventType = typeof(T);
        if (!EventHandlers.ContainsKey(_eventType))
        {
            EventHandlers[_eventType] = new List<Action<object>>();
        }

        if (!HandlerWrappers.TryGetValue(handler, out var _wrapper))
        {
            _wrapper = (obj) => handler(obj as T);
            HandlerWrappers.Add(handler, _wrapper);
        }

        EventHandlers[_eventType].Add(_wrapper);
    }

    public static void Unsubscribe<T>(Action<T> handler) where T : class
    {
        var _eventType = typeof(T);
        if (!EventHandlers.ContainsKey(_eventType)) return;
        if (!HandlerWrappers.TryGetValue(handler, out var _wrapper)) return;

        EventHandlers[_eventType].Remove(_wrapper);
        HandlerWrappers.Remove(handler);
    }

    public static void Publish<T>(T eventData) where T : class
    {
        var _eventType = typeof(T);
        if (!EventHandlers.TryGetValue(_eventType, out var _handlers)) return;

        foreach (var _handler in _handlers.ToList())
        {
            try
            {
                _handler(eventData);
            }
            catch (MissingReferenceException)
            {
                _handlers.Remove(_handler);
            }
        }
    }
}

public class CurrencyUpdatedEvent
{
    public int CurrentCurrency { get; }
    public int PreviousCurrency { get; }

    public CurrencyUpdatedEvent(int currentCurrency, int previousCurrency)
    {
        CurrentCurrency = currentCurrency;
        PreviousCurrency = previousCurrency;
    }
}

public class EnemyKilledEvent
{
    public GameObject Enemy { get; }

    public EnemyKilledEvent(GameObject enemy)
    {
        Enemy = enemy;
    }
}

public class WaveCompletedEvent
{
    public int WaveNumber { get; private set; }

    public WaveCompletedEvent(int waveNumber)
    {
        WaveNumber = waveNumber;
    }
}

public class AllWavesCompletedEvent
{
    public AllWavesCompletedEvent()
    {
    }
}

public class BossWaveStartedEvent
{
    public int WaveNumber { get; }

    public BossWaveStartedEvent(int waveNumber)
    {
        WaveNumber = waveNumber;
    }
}

public class WaveStartedEvent
{
    public int WaveNumber { get; }

    public WaveStartedEvent(int waveNumber)
    {
        WaveNumber = waveNumber;
    }
}

public class ProfileUpdatedEvent
{
    public ProfileUpdatedEvent()
    {
    }
}

public class BaseDestroyedEvent
{
    public bool IsPlayerBase { get; }
    
    public BaseDestroyedEvent(bool isPlayerBase)
    {
        IsPlayerBase = isPlayerBase;
    }
}

public class GameOverEvent
{
    public bool IsPlayerWinner { get; }
    
    public GameOverEvent(bool isPlayerWinner)
    {
        IsPlayerWinner = isPlayerWinner;
    }
}

public class UnitUnlockedEvent
{
    public string unitId;

    public UnitUnlockedEvent(string unitId)
    {
        this.unitId = unitId;
    }
}

public class GamePausedEvent
{
    public GamePausedEvent()
    {
    }
}

public class GameResumedEvent
{
    public GameResumedEvent()
    {
    }
}

public class BaseDamageEvent
{
    public int CurrentHealth { get; }

    public BaseDamageEvent(int currentHealth)
    {
        CurrentHealth = currentHealth;
    }
}

public class GameStateChangedEvent
{
    public GameState gameState { get; }

    public GameStateChangedEvent(GameState gameState)
    {
        this.gameState = gameState;
    }
}

public class OnDeckChangedEvent
{

    public OnDeckChangedEvent()
    {
    }
}