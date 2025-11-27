using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TurnManager : MonoBehaviour
{
    public List<MonoBehaviour> turnQueue = new List<MonoBehaviour>();
    private int currentIndex = 0;

    void Start()
    {
        InitTurnOrder();
    }

    public void InitTurnOrder()
    {
        turnQueue.Clear();

        // Ambil semua karakter pemain
        PlayerMover[] allPlayers = FindObjectsByType<PlayerMover>(FindObjectsSortMode.None);
        foreach (PlayerMover p in allPlayers)
            turnQueue.Add(p);

        // Ambil semua musuh
        EnemyTarget[] allEnemies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
        foreach (EnemyTarget e in allEnemies)
            turnQueue.Add(e);

        currentIndex = 0;
        StartTurn();
    }

    public void StartTurn()
    {
        CleanupTurnQueue();
        if (turnQueue.Count == 0)
        {
            Debug.Log("Tidak ada karakter tersisa dalam antrian giliran.");
            return;
        }

        if (currentIndex >= turnQueue.Count)
            currentIndex = 0;

        Debug.Log($"Giliran: {turnQueue[currentIndex].name}");

        if (turnQueue[currentIndex] is PlayerMover currentPlayer)
        {
            TurnOrderUI ui = FindAnyObjectByType<TurnOrderUI>();
            if (ui != null)
            {
                List<PlayerMover> playerList = new List<PlayerMover>();
                foreach (MonoBehaviour m in turnQueue)
                {
                    if (m is PlayerMover p && p.gameObject.activeSelf) // tambahkan pengecekan
                        playerList.Add(p);
                }

                ui.UpdateTurnOrder(playerList, currentPlayer);
            }

            currentPlayer.StartTurn();
        }
        else if (turnQueue[currentIndex] is EnemyTarget enemy)
        {
            enemy.StartTurn();
        }
    }

    public void EndTurn()
    {
        if (turnQueue.Count == 0) return;

        if (turnQueue[currentIndex] is PlayerMover player)
            player.EndTurn();

        currentIndex++;
        if (currentIndex >= turnQueue.Count)
            currentIndex = 0;

        CleanupTurnQueue();

        StartTurn();
    }

    private void CleanupTurnQueue()
    {
        turnQueue.RemoveAll(unit => unit == null || !unit.gameObject.activeSelf);
    }

    public PlayerMover GetCurrentPlayer()
    {
        if (turnQueue[currentIndex] is PlayerMover player)
            return player;
        else
            return null;
    }
}