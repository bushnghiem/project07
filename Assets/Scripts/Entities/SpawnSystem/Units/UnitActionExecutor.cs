using UnityEngine;

public class UnitActionExecutor : MonoBehaviour
{
    public float projectileSpawnRadius = 2f;

    public void Execute(UnitAction action)
    {
        if (action == null || action.actor == null)
            return;

        if (!action.CanAfford())
        {
            Debug.LogWarning(
                $"{action.actor.name} cannot afford {action.actionType}");
            return;
        }

        switch (action.actionType)
        {
            case ActionType.Move:
                ExecuteMove(action);
                break;

            case ActionType.Shoot:
                ExecuteShoot(action);
                break;

            case ActionType.Item:
                ExecuteItem(action);
                break;
        }
    }

    private void ExecuteMove(UnitAction action)
    {
        FaceActionDirection(action);

        Rigidbody rb =
            action.actor.GetComponent<Rigidbody>();

        float maxForce =
            action.actor.GetStat(
                ShipStatType.MoveStrength
            );

        float force =
            Mathf.Lerp(
                0f,
                maxForce,
                action.powerPercent
            );

        action.actor.BeginMovementTrail();

        rb.AddForce(
            action.direction.normalized * force,
            ForceMode.Impulse
        );

        action.actor.Moved();

        ResolveAction(action);
    }

    private void ExecuteShoot(UnitAction action)
    {
        FaceActionDirection(action);

        ActionContext context = new ActionContext();

        action.actionContext = context;

        CameraEvent.FollowAction?.Invoke(context);
        CameraEvent.LockCamera?.Invoke();

        float maxForce =
            action.actor.GetStat(
                ShipStatType.ShotStrength
            );

        float force =
            Mathf.Lerp(
                0f,
                maxForce,
                action.powerPercent
            );

        Projectile projectile =
            action.projectile;

        ShotPattern pattern =
            ShotPatternFactory.CreateBasicShot(
                projectile,
                action.direction,
                force
            );

        pattern.actionContext = action.actionContext;

        foreach (var modifier in action.actor.ShotModifiers)
        {
            modifier.Modify(
                pattern,
                action.actor
            );
        }

        ShotPatternSpawner.Spawn(
            pattern,
            action.actor
        );

        action.actor.TriggerShootEffects(action.direction, force);

        action.actor.Shot();

        ResolveAction(action);
    }

    private void ExecuteItem(UnitAction action)
    {
        if (action.activeItem == null)
            return;

        ActionContext context = new ActionContext();

        action.actionContext = context;

        action.actor.AssignActionContext(context);

        ActionContextTracker.Instance.TrackForSeconds(
            context,
            action.actor,
            0.5f);

        CameraEvent.FollowAction?.Invoke(context);
        CameraEvent.LockCamera?.Invoke();

        bool used =
            action.activeItem.Use(
                action.actor,
                action.itemTargetData,
                action.actionContext
            );

        if (!used)
            return;

        ResolveAction(action);
    }

    private void ResolveAction(UnitAction action)
    {
        action.actor.SpendAP(action.APCost);

        action.actor.ActionResolved();
    }

    private void FaceActionDirection(UnitAction action)
    {
        Vector3 dir = action.direction;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f)
            return;

        action.actor.transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, 180f, 0f);
    }
}