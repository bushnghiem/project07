using UnityEngine;
using UnityEngine.SceneManagement;

public class WinState : BattleState
{
    public WinState(BattleManager manager) : base(manager) { }

    public override void Enter()
    {
        var floor = RunManager.Instance.CurrentRun.currentFloorData;
        EncounterData fightData = floor.currentEncounter;

        RewardManager.Instance.AddRunCurrency(fightData.runCurrencyReward);
        RewardManager.Instance.AddMetaCurrency(fightData.metaCurrencyReward);

        switch (fightData.encounterType)
        {
            case EncounterType.Normal:

                if (floor.currentEncounterIsCorrupted)
                {
                    Debug.Log("Corruption encounter cleared.");
                }
                else
                {
                    Debug.Log("Normal encounter cleared.");
                }

                break;

            case EncounterType.Elite:

                if (floor.currentEncounterIsCorrupted)
                {
                    Debug.Log("Corruption elite cleared.");
                }
                else
                {
                    Debug.Log("Elite encounter cleared.");
                }

                break;

            case EncounterType.Boss:

                floor.bossDefeated = true;

                Debug.Log("Boss defeated!");

                break;
        }

        TileOverrideUtility.ClearEncounter(floor.currentGridPosition);

        SaveManager.Instance.SaveRun();
        SaveManager.Instance.SaveMeta();

        EndScreenManager.Instance.ShowBattleVictoryScreen();

        Debug.Log("You Win!");
    }
}

public class LoseState : BattleState
{
    public LoseState(BattleManager manager) : base(manager) { }

    public override void Enter()
    {
        //TurnEvent.OnFightLost?.Invoke();
        SaveManager.Instance.DeleteRun();
        SaveManager.Instance.SaveMeta();
        EndScreenManager.Instance.ShowLossScreen();
        Debug.Log("You Lose!");
    }
}

