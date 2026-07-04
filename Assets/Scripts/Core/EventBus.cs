using System;
using UnityEngine;

public static class EventBus 
{
    public static Action <int> OnHealthChanged;

    public static Action OnDied;

    public static Action OnPlayerDied;

    public static Action OnInventoryChanged;

    public static Action OnGameWon;

    public static Action OnGameLost;
}
