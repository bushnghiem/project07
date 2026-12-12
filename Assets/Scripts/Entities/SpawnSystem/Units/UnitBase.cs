using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class UnitBase : MonoBehaviour, Unit, IInspectable
{
    [SerializeField] private ShipTemplateDatabase shipDatabase;
    public void SetShipDatabase(ShipTemplateDatabase db) => shipDatabase = db;

    [Header("Debug Items")]
    [SerializeField] private List<DebugStatEntry> debugStats = new();
    [SerializeField] private List<DebugItemEntry> debugItems = new();

    protected ShipRunData runData;
    protected ShipTemplate template;

    private readonly Dictionary<ShipStatType, StatBreakdown>
    statBreakdowns = new();

    protected Dictionary<ShipStatType, float> cachedStats = new();
    protected bool statsDirty = true;

    protected Rigidbody rb;
    protected HealthComponent healthComp;
    protected ChargeComponent chargeComp;
    protected DamageOnCollision collisionDamageComp;
    protected EffectController effectController;
    protected StatusEffectController statusController;

    protected ActiveItemInstance activeItem;
    protected Projectile projectile;
    protected ProjectileItem projectileItem;
    protected List<PassiveItemInstance> passiveItems = new List<PassiveItemInstance>();

    protected List<Effect> onShootEffectsFromProjectile = new();
    protected List<Effect> projectileEffectModifiers = new();
    public IReadOnlyList<Effect> ProjectileEffectModifiers => projectileEffectModifiers;

    protected List<AppliedStatusEffect> projectileCollisionStatusModifiers = new();
    public IReadOnlyList<AppliedStatusEffect> ProjectileCollisionStatusModifiers
        => projectileCollisionStatusModifiers;

    protected ItemDatabase itemDatabaseRef;

    public GameObject GameObject => gameObject;

    public abstract bool IsPlayerControllable { get; }

    public virtual int Initiative =>
        Mathf.RoundToInt(GetStat(ShipStatType.Initiative));

    public Vector3 Position => transform.position;
    public bool isDead => healthComp != null && healthComp.isDead;

    protected int currentAP;
    public int CurrentAP => currentAP;
    public int MaxAP =>
        Mathf.Max(0, Mathf.RoundToInt(
            GetStat(ShipStatType.ActionPoints)
        ));


    public ActiveItemInstance ActiveItem => activeItem;

    public Projectile Projectile => projectile;

    public ProjectileItem ProjectileItem => projectileItem;

    public IReadOnlyList<PassiveItemInstance> PassiveItems => passiveItems;

    public ShipRunData RunData => runData;

    public float CurrentHealth => healthComp.GetCurrentHealth();
    public float MaxHealth => healthComp.GetMaxHealth();

    public int CurrentCharges => chargeComp.GetCurrentCharges();
    public int MaxCharges => chargeComp.GetMaxCharges();

    public int CurrentShield => healthComp.GetShield();

    public ShipTemplate Template => template;

    public string DisplayName => RunData.uniqueID;

    protected ShipAudioComponent audioComp;

    protected List<ShotModifier> shotModifiers = new();

    public IReadOnlyList<ShotModifier> ShotModifiers => shotModifiers;

    private ActionContext actionContext;

    public ActionContext ActionContext => actionContext;

    protected MovementTrailController movementTrail;

    private bool deathAudioPlayed;

    public void AssignActionContext(ActionContext context)
    {
        actionContext = context;

        if (context != null)
        {
            context.OnContextFinished += ClearActionContext;
        }
    }

    private void ClearActionContext()
    {
        actionContext = null;
    }

    public UnitBase Instigator => this;

    protected CollisionVFXProfile collisionVFXProfile;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        healthComp = GetComponent<HealthComponent>();
        if (healthComp != null)
        {
            healthComp.OnDeath += HandleAudioDeath;
        }

        chargeComp = GetComponent<ChargeComponent>();
        collisionDamageComp = GetComponent<DamageOnCollision>();
        effectController = GetComponent<EffectController>();
        statusController = GetComponent<StatusEffectController>();
        audioComp = GetComponent<ShipAudioComponent>();
        statusController = GetComponent<StatusEffectController>();
        movementTrail = GetComponent<MovementTrailController>();

        if (statusController != null)
        {
            statusController.OnEffectsChanged += OnStatusEffectsChanged;
        }

        collisionVFXProfile = GetComponent<CollisionVFXProfile>();
        Debug.Log(
        $"{gameObject.name} Awake | " +
        $"Item Database: {itemDatabaseRef}"
        );
    }

    protected virtual void OnDestroy()
    {
        if (statusController != null)
        {
            statusController.OnEffectsChanged -= OnStatusEffectsChanged;
        }

        if (healthComp != null)
        {
            healthComp.OnDeath -= HandleAudioDeath;
        }
    }

    public virtual void Initialize(ShipRunData data)
    {
        runData = data;

        template = shipDatabase.GetTemplate(runData.templateID);

        collisionVFXProfile?.SetMaterial(template.CollisionMaterial);

        audioComp.SetUp();

        ApplyStats();

        // Restore items after the ship's base stats are initialized.
        RestoreItemsFromRunData();
    }

    protected virtual void ApplyStats()
    {
        float maxHealth =
            GetStat(ShipStatType.MaxHealth);

        int maxCharges =
            Mathf.RoundToInt(
                GetStat(ShipStatType.MaxCharges)
            );

        int shield =
            Mathf.RoundToInt(
                GetStat(ShipStatType.StartingShield)
            );

        healthComp.SetMaxHealth(maxHealth);

        healthComp.SetShield(shield);

        chargeComp.SetMaxCharges(maxCharges);

        healthComp.SetCurrentHealth(runData.currentHealth);

        chargeComp.SetCurrentCharges(
            runData.currentCharges
        );

        RefreshDerivedStats();
    }


    protected virtual void RefreshDerivedStats()
    {
        if (rb != null)
            rb.mass = GetStat(ShipStatType.Mass);

        if (collisionDamageComp != null)
        {
            collisionDamageComp.SetCollisionStats(
                GetStat(ShipStatType.CollisionDamage),
                GetStat(ShipStatType.CollisionKnockback)
            );
        }

        if (healthComp != null)
        {
            healthComp.SetMaxHealth(
                GetStat(ShipStatType.MaxHealth)
            );
        }
    }


    private void OnStatusEffectsChanged()
    {
        statsDirty = true;

        RefreshDerivedStats();

        // Max health may have changed because of a status effect.
        if (healthComp != null)
        {
            healthComp.SetMaxHealth(
                GetStat(ShipStatType.MaxHealth)
            );
        }
    }

    public float GetStat(ShipStatType statType)
    {
        if (statsDirty)
            RecalculateStats();

        return cachedStats[statType];
    }

    private void RecalculateStats()
    {
        cachedStats.Clear();
        debugStats.Clear();
        statBreakdowns.Clear();

        foreach (ShipStatType statType in
                 System.Enum.GetValues(typeof(ShipStatType)))
        {
            StatBreakdown breakdown =
                CalculateStat(statType);

            cachedStats[statType] =
                breakdown.finalValue;

            statBreakdowns[statType] =
                breakdown;

            debugStats.Add(new DebugStatEntry
            {
                statType = statType,
                value = breakdown.finalValue
            });
        }

        statsDirty = false;
    }

    private StatBreakdown CalculateStat(
    ShipStatType statType)
    {
        float baseValue =
            template.GetBaseStat(statType);

        StatBreakdown breakdown =
            new StatBreakdown
            {
                statType = statType,
                baseValue = baseValue
            };

        // Base value
        breakdown.entries.Add(
            new StatBreakdownEntry(
                "Base",
                StatModifierOperation.Flat,
                baseValue
            )
        );

        List<StatModifier> modifiers =
            GetAllModifiersForStat(statType);

        float value = baseValue;

        // --------------------------------------------------
        // 1. Flat modifiers
        // --------------------------------------------------

        foreach (var modifier in modifiers)
        {
            if (modifier.operation !=
                StatModifierOperation.Flat)
                continue;

            value += modifier.value;

            breakdown.entries.Add(
                new StatBreakdownEntry(
                    modifier.sourceName,
                    modifier.operation,
                    modifier.value
                )
            );
        }

        // --------------------------------------------------
        // 2. Additive percentage modifiers
        // --------------------------------------------------

        float percentAdd = 0f;

        foreach (var modifier in modifiers)
        {
            if (modifier.operation !=
                StatModifierOperation.PercentAdd)
                continue;

            percentAdd += modifier.value;

            breakdown.entries.Add(
                new StatBreakdownEntry(
                    modifier.sourceName,
                    modifier.operation,
                    modifier.value
                )
            );
        }

        value *= 1f + percentAdd;

        // --------------------------------------------------
        // 3. Multiplicative percentage modifiers
        // --------------------------------------------------

        foreach (var modifier in modifiers)
        {
            if (modifier.operation !=
                StatModifierOperation.PercentMultiply)
                continue;

            value *= modifier.value;

            breakdown.entries.Add(
                new StatBreakdownEntry(
                    modifier.sourceName,
                    modifier.operation,
                    modifier.value
                )
            );
        }

        // --------------------------------------------------
        // 4. Overrides
        // --------------------------------------------------

        foreach (var modifier in modifiers)
        {
            if (modifier.operation !=
                StatModifierOperation.Override)
                continue;

            value = modifier.value;

            breakdown.entries.Add(
                new StatBreakdownEntry(
                    modifier.sourceName,
                    modifier.operation,
                    modifier.value
                )
            );
        }

        breakdown.finalValue = value;

        return breakdown;
    }

    private List<StatModifier> GetAllModifiersForStat(
    ShipStatType statType)
    {
        List<StatModifier> modifiers = new();

        // Run / item modifiers
        if (runData != null &&
            runData.statModifiers != null)
        {
            foreach (var modifier in runData.statModifiers)
            {
                if (modifier.statType == statType)
                    modifiers.Add(modifier);
            }
        }

        // Status effect modifiers
        if (statusController != null)
        {
            foreach (var modifier in
                     statusController.GetStatModifiers())
            {
                if (modifier.statType == statType)
                    modifiers.Add(modifier);
            }
        }

        return modifiers;
    }

    public StatBreakdown GetStatBreakdown(
    ShipStatType statType)
    {
        if (statsDirty)
            RecalculateStats();

        if (statBreakdowns.TryGetValue(
            statType,
            out StatBreakdown breakdown))
        {
            return breakdown;
        }

        // This should normally never happen because
        // RecalculateStats creates every stat.
        return CreateStatBreakdown(statType);
    }

    private StatBreakdown CreateStatBreakdown(
    ShipStatType statType)
    {
        float baseValue =
            template.GetBaseStat(statType);

        StatBreakdown breakdown =
            new StatBreakdown
            {
                statType = statType,
                baseValue = baseValue
            };

        breakdown.entries.Add(
            new StatBreakdownEntry(
                "Base",
                StatModifierOperation.Flat,
                baseValue
            )
        );

        return breakdown;
    }

    public void AddStatModifier(StatModifier modifier)
    {
        if (modifier == null)
            return;

        if (runData == null)
        {
            Debug.LogError("Cannot add stat modifier: runData is null.");
            return;
        }

        if (runData.statModifiers == null)
            runData.statModifiers = new List<StatModifier>();

        runData.statModifiers.Add(modifier);

        statsDirty = true;

        RefreshDerivedStats();
    }

    public void RemoveStatModifier(StatModifier modifier)
    {
        runData.statModifiers.Remove(modifier);
        statsDirty = true;
        RefreshDerivedStats();
    }


    public void RemoveModifiersFromSource(string sourceID)
    {
        if (runData == null ||
            runData.statModifiers == null)
            return;

        runData.statModifiers.RemoveAll(
            m => m.sourceID == sourceID
        );

        statsDirty = true;

        RecalculateStats();
        RefreshDerivedStats();

        if (healthComp != null)
        {
            healthComp.SetMaxHealth(
                GetStat(ShipStatType.MaxHealth)
            );
        }
    }


    public void SetCollisionStatusEffects(List<AppliedStatusEffect> newStatusEffects)
    {
        collisionDamageComp.statusEffects = newStatusEffects;
    }

    public void AddCollisionStatusEffects(List<AppliedStatusEffect> newStatusEffects)
    {
        foreach (var status in newStatusEffects)
        {
            collisionDamageComp.statusEffects.Add(status);
        }
    }

    public void RemoveCollisionStatusEffects(List<AppliedStatusEffect> toRemove)
    {
        foreach (var remove in toRemove)
        {
            collisionDamageComp.statusEffects.RemoveAll(s =>
                s.sourceID == remove.sourceID
            );
        }
    }

    public bool RemoveItemFromRunData(Item item)
    {
        if (runData.items == null || item == null)
            return false;

        int index = runData.items.FindIndex(i => i.itemID == item.itemID);

        if (index < 0)
            return false;

        runData.items.RemoveAt(index);
        return true;
    }

    public virtual void EquipPassive(PassiveItem passive)
    {
        var instance = new PassiveItemInstance(passive);
        instance.Apply(this);
        passiveItems.Add(instance);
    }

    public virtual bool RemovePassive(PassiveItem passive)
    {
        var instance = passiveItems.Find(p => p.itemData == passive);

        if (instance == null)
            return false;

        instance.Remove(this);
        passiveItems.Remove(instance);

        RemoveItemFromRunData(passive);

        return true;
    }

    public virtual void EquipActive(ActiveItem item)
    {
        activeItem = new ActiveItemInstance(item);
    }

    public virtual bool RemoveActive(ActiveItem item)
    {
        if (activeItem == null)
            return false;

        if (activeItem.itemData != item)
            return false;

        activeItem = null;

        RemoveItemFromRunData(item);

        return true;
    }

    public virtual void EquipProjectile(ProjectileItem projectileItem)
    {
        RemoveOnShootProjectileInjectedEffects(effectController);

        this.projectile = projectileItem.projectile;
        this.projectileItem = projectileItem;

        if (effectController == null)
            return;

        if (this.projectile.effects != null)
        {
            foreach (var effect in this.projectile.effects)
            {
                if (effect.trigger == EffectTrigger.OnShoot)
                {
                    Effect runtimeEffect = Instantiate(effect);
                    effectController.effects.Add(runtimeEffect);
                    onShootEffectsFromProjectile.Add(runtimeEffect);
                }
            }
        }
    }


    public virtual bool RemoveProjectile(ProjectileItem item)
    {
        if (projectileItem == null)
            return false;

        if (projectileItem != item)
            return false;

        RemoveOnShootProjectileInjectedEffects(effectController);

        projectile = null;
        projectileItem = null;

        RemoveItemFromRunData(item);

        return true;
    }

    protected void RemoveOnShootProjectileInjectedEffects(
    EffectController effectController)
    {
        foreach (var effect in onShootEffectsFromProjectile)
        {
            if (effectController != null)
                effectController.effects.Remove(effect);

            Destroy(effect);
        }

        onShootEffectsFromProjectile.Clear();
    }



    public void AddProjectileRuntimeEffect(Effect effect)
    {
        projectileEffectModifiers.Add(effect);
    }

    public void RemoveProjectileRuntimeEffect(Effect effect)
    {
        projectileEffectModifiers.Remove(effect);
    }

    public void AddProjectileCollisionStatus(AppliedStatusEffect effect)
    {
        projectileCollisionStatusModifiers.Add(effect);
    }

    public void RemoveProjectileCollisionStatus(AppliedStatusEffect effect)
    {
        projectileCollisionStatusModifiers.Remove(effect);
    }

    public void AddShotModifier(ShotModifier modifier)
    {
        shotModifiers.Add(modifier);
    }

    public void RemoveShotModifier(ShotModifier modifier)
    {
        shotModifiers.Remove(modifier);
    }

    public void SetItemDataBaseRef(ItemDatabase database)
    {
        itemDatabaseRef = database;
    }

    public void AddItemToRunData(Item item)
    {
        if (item == null)
            return;

        if (runData.items == null)
            runData.items = new List<ItemSaveData>();

        runData.items.Add(new ItemSaveData
        {
            itemID = item.itemID
        });
    }

    private Item GetItemFromID(string id)
    {
        if (itemDatabaseRef == null)
        {
            Debug.LogError("ItemDatabase reference is null!");
            return null;
        }

        return itemDatabaseRef.GetItem(id);
    }

    public bool HasItem(Item item)
    {
        return GetItemCount(item) > 0;
    }

    public bool HasItem(string itemID)
    {
        if (string.IsNullOrEmpty(itemID))
            return false;

        Item item = GetItemFromID(itemID);

        return item != null && HasItem(item);
    }


    public int GetItemCount(Item item)
    {
        if (item == null)
            return 0;

        switch (item.slotType)
        {
            case ItemSlotType.Passive:
                int count = 0;

                foreach (var instance in passiveItems)
                {
                    if (instance.itemData == item)
                        count++;
                }

                return count;

            case ItemSlotType.Active:
                return activeItem != null &&
                       activeItem.itemData == item
                    ? 1
                    : 0;

            case ItemSlotType.Projectile:
                return projectileItem == item
                    ? 1
                    : 0;

            default:
                return 0;
        }
    }

    public int GetItemCount(string itemID)
    {
        if (string.IsNullOrEmpty(itemID))
            return 0;

        Item item = GetItemFromID(itemID);

        return item != null ? GetItemCount(item) : 0;
    }

    public virtual bool AcquireItem(Item item)
    {
        if (item == null)
            return false;

        if (item.slotType != ItemSlotType.Passive)
        {
            Item existingItem = GetItem(item.slotType);

            if (existingItem != null)
{
    Debug.Log("Not Passive Remove old Item");
    RemoveItem(existingItem);
}
        }

        item.OnAcquire(this);
        AddItemToRunData(item);

        return true;
    }

    public Item GetItem(ItemSlotType slotType)
    {
        switch (slotType)
        {
            case ItemSlotType.Active:
                return activeItem?.itemData;

            case ItemSlotType.Projectile:
                return projectileItem;

            default:
                return null;
        }
    }

    public virtual bool RemoveItem(Item item)
    {
        if (item == null)
            return false;

        switch (item)
        {
            case PassiveItem passive:
                return RemovePassive(passive);

            case ActiveItem active:
                return RemoveActive(active);

            case ProjectileItem projectile:
                return RemoveProjectile(projectile);

            default:
                return false;
        }
    }


    public void RefreshItemDebug()
    {
        debugItems.Clear();

        // Active Item
        if (activeItem != null)
        {
            debugItems.Add(new DebugItemEntry
            {
                itemType = "Active",
                itemID = activeItem.itemData.itemID,
                itemName = activeItem.itemData.itemName,
                description = activeItem.itemData.description
            });
        }

        // Projectile
        if (projectile != null)
        {
            debugItems.Add(new DebugItemEntry
            {
                itemType = "Projectile",
                itemID = projectile.ProjectileID,
                itemName = projectile.projectileName,
                description = "Projectile stats and effects"
            });
        }

        // Passive Items
        foreach (var p in passiveItems)
        {
            debugItems.Add(new DebugItemEntry
            {
                itemType = "Passive",
                itemID = p.itemData.itemID,
                itemName = p.itemData.itemName,
                description = p.itemData.description
            });
        }
    }

    public void CleanInventory()
    {
        if (runData.items == null) return;

        HashSet<ItemSlotType> occupiedSlots = new HashSet<ItemSlotType>();

        runData.items.RemoveAll(i =>
        {
            Item item = GetItemFromID(i.itemID);
            if (item == null) return true;

            if (item.slotType == ItemSlotType.Passive)
                return false;

            if (occupiedSlots.Contains(item.slotType))
                return true;

            occupiedSlots.Add(item.slotType);
            return false;
        });
    }

    protected virtual void RestoreItemsFromRunData()
    {
        if (runData.items == null)
            return;

        if (itemDatabaseRef == null)
        {
            Debug.LogError("ItemDatabase reference is missing!");
            return;
        }

        foreach (ItemSaveData itemData in runData.items)
        {
            if (itemData == null ||
                string.IsNullOrEmpty(itemData.itemID))
                continue;

            Item item = itemDatabaseRef.GetItem(itemData.itemID);

            if (item == null)
            {
                Debug.LogWarning(
                    $"Could not restore item: {itemData.itemID}"
                );

                continue;
            }

            // Apply the item without adding another save entry.
            Debug.Log(
                $"Aquired Item: {item.itemName}"
            );

            item.OnAcquire(this);
        }

        statsDirty = true;
        RefreshDerivedStats();

        RefreshItemDebug();
    }

    public void ClearAllStatModifiers()
    {
        if (runData.statModifiers == null)
            runData.statModifiers = new List<StatModifier>();

        runData.statModifiers.Clear();
        statsDirty = true;
    }

    public virtual void TriggerShootEffects(
    Vector3 direction,
    float force)
    {
        if (effectController == null)
            return;

        var context =
            new EffectContext(
                transform.position,
                gameObject,
                this,
                this
            );

        context.direction = direction;
        context.force = force;

        effectController.TriggerEffects(
            EffectTrigger.OnShoot,
            context
        );
    }

    public ActiveItemInstance GetActiveItem() => activeItem;
    public Projectile GetProjectile() => projectile;
    public float GetCurrentHealth() => healthComp.GetCurrentHealth();

    public virtual void Hurt(DamageInfo damageInfo)
    {
        float finalDamage = damageInfo.Amount;
        //Debug.Log($"Initial Damage: {damageInfo.Amount}");

        // Category Res
        ShipStatType? categoryStat = DamageStatUtility.GetResistanceStat(damageInfo.Category);
        if (categoryStat.HasValue)
        {
            float resist = GetStat(categoryStat.Value);
            //Debug.Log($"Category Resistance ({categoryStat.Value}): {resist}");

            finalDamage *= Mathf.Max(0f, 1f - resist);
           // Debug.Log($"Damage after Category Resistance: {finalDamage}");
        }

        // Element Res
        ShipStatType? elementStat = DamageStatUtility.GetResistanceStat(damageInfo.Element);
        if (elementStat.HasValue)
        {
            float resist = GetStat(elementStat.Value);
            //Debug.Log($"Element Resistance ({elementStat.Value}): {resist}");

            finalDamage *= Mathf.Max(0f, 1f - resist);
            //Debug.Log($"Damage after Element Resistance: {finalDamage}");
        }

        // Status effects
        if (statusController != null)
        {
            finalDamage = statusController.ModifyIncomingDamage(
                damageInfo,
                finalDamage
            );
        }

        DamageInfo resolvedDamage = damageInfo;
        resolvedDamage.Amount = finalDamage;

        //Debug.Log($"Final Damage to Apply: {finalDamage}");
        healthComp.Hurt(resolvedDamage);

        EventBus.Raise(new UnitEvent
        {
            source = damageInfo.Instigator,
            damageSource = damageInfo.Source,
            target = this,
            type = UnitEventType.Hurt,
            value = finalDamage
        });
    }

    public virtual void Heal(float amount)
    {
        healthComp.Heal(amount);

        EventBus.Raise(new UnitEvent
        {
            source = this,
            target = this,
            type = UnitEventType.Heal,
            value = amount
        });
    }

    public void AddShield(int amount)
    {
        healthComp.addShield(amount);
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.Shield,
            value = amount
        });
        //Debug.Log($"{gameObject.name} gained {amount} shield");
    }

    public virtual void Moved()
    {
        audioComp?.PlayMove();
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.Move
        });

        effectController?.TriggerEffects(
            EffectTrigger.OnMove,
            transform.position,
            this
        );
    }

    public void Shot()
    {
        audioComp?.PlayShoot();
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.Shoot
        });
    }

    public void Death()
    {
        EventBus.Raise(new UnitEvent
        {
            source = this,
            target = this,
            type = UnitEventType.Death
        });
    }

    public virtual void Kill()
    {
        runData.isDead = true;
        //Destroy(gameObject);
    }

    public abstract void Move();

    public abstract void Shoot();

    public virtual void Item()
    {
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.ItemUse
        });
    }

    public virtual void StartTurn()
    {
        currentAP = MaxAP;
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.TurnStart
        });
        statusController?.OnTurnStart();
    }

    public virtual void ContinueTurn()
    {
        TurnEvent.OnUnitContinueTurn?.Invoke(this);
    }

    public virtual void EndTurn()
    {
        statusController?.OnTurnEnd();
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.TurnEnd
        });
    }

    public virtual void ActionResolved()
    {
        TurnEvent.OnUnitActionResolved?.Invoke(this);
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.ActionResolved
        });

        ClearAPPreview();
    }

    public virtual bool SpendAP(int amount)
    {
        if (amount < 0) return false;

        if (currentAP >= amount)
        {
            currentAP -= amount;
            return true;
        }
        return false;
    }

    public bool SpendCharges(int amount)
    {
        return chargeComp.Spend(amount);
    }

    public void GainCharges(int amount)
    {
        chargeComp.Gain(amount);
    }

    public int GetMoveCost()
    {
        int cost = Mathf.RoundToInt(GetStat(ShipStatType.MoveAPCost));

        return Mathf.Max(1, cost);
    }

    public int GetShootCost()
    {
        if (Projectile == null)
            return int.MaxValue;

        int cost =
            Mathf.RoundToInt(
                Projectile.GetBaseStat(
                    ProjectileStatType.APCost))
            + Mathf.RoundToInt(
                GetStat(
                    ShipStatType.ShootAPCostModifier));

        return Mathf.Max(1, cost);
    }

    public int GetItemCost()
    {
        if (activeItem == null ||
            activeItem.itemData == null)
            return int.MaxValue;

        return Mathf.Max(
            1,
            activeItem.itemData.apCost);
    }

    public bool CanAffordAP(int cost)
    {
        return cost > 0 && currentAP >= cost;
    }

    public void NotEnoughAP(int cost)
    {
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.NotEnoughAP,
            value = cost
        });
    }

    public void NotEnoughAPForAction(int cost, string actionName)
    {
        NotEnoughAP(cost);

        CombatTextManager.Instance?.ShowActionFailed(
            transform.position,
            "NOT ENOUGH AP TO " + actionName.ToUpper()
        );
    }

    public void PreviewAPCost(int cost)
    {
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.APPreview,
            value = cost
        });
    }

    public void ClearAPPreview()
    {
        EventBus.Raise(new UnitEvent
        {
            source = this,
            type = UnitEventType.APClearPreview
        });
    }

    public virtual bool CanTeleportTo(Vector3 position)
    {
        position.y = Position.y;

        float radius = GetApproximateCollisionRadius();

        Collider[] hits = Physics.OverlapSphere(
            position,
            radius,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            // Ignore our own colliders.
            if (hit.transform.IsChildOf(transform))
                continue;

            // Don't allow teleporting into another unit.
            UnitBase otherUnit =
                hit.GetComponentInParent<UnitBase>();

            if (otherUnit != null)
                return false;

            // Don't allow teleporting into obstacles.
            if (hit.CompareTag("Environment"))
                return false;
        }

        return true;
    }

    public virtual bool TeleportTo(Vector3 position)
    {
        position.y = Position.y;

        if (!CanTeleportTo(position))
        {
            Debug.Log(
                $"{gameObject.name} cannot teleport to {position}"
            );

            return false;
        }

        if (rb != null)
        {
            rb.position = position;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            transform.position = position;
        }

        Moved();

        return true;
    }

    public float GetApproximateCollisionRadius()
    {
        if (template != null)
            return template.CollisionRadius;

        return 0.5f;
    }

    public virtual InspectionData GetInspectionData()
    {
        return new InspectionData
        {
            Name = RunData.uniqueID,

            CurrentHP = CurrentHealth,
            MaxHP = MaxHealth,

            Shield = CurrentShield,

            CollisionDamage = GetStat(ShipStatType.CollisionDamage),

            ExtraInfo =
                IsPlayerControllable
                ? "Player Ship"
                : "Enemy Ship"
        };
    }

    public void BeginMovementTrail()
    {
        movementTrail?.BeginMovement();
    }

    public void EndMovementTrail()
    {
        movementTrail?.EndMovement();
    }

    private void HandleAudioDeath()
    {
        if (deathAudioPlayed)
            return;

        deathAudioPlayed = true;

        audioComp?.PlayDeath();
    }
}