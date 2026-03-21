using UnityEngine;

public static class BattleTopHUDPowerCalculator
{
    public static int CalculateTeamPower(Team team, BattleTopHUDSettingsData settings)
    {
        if (settings == null)
            settings = BattleTopHUDSettingsData.CreateDefault();

        CombatHealth[] all = Object.FindObjectsByType<CombatHealth>(FindObjectsSortMode.None);
        int total = 0;

        for (int i = 0; i < all.Length; i++)
        {
            CombatHealth health = all[i];
            if (health == null || health.IsDead) continue;
            if (health.ownerTeam != team) continue;

            if (!TryClassify(health, settings, out float hpValue, out float attackValue, out float defenseValue, out float bonusValue))
                continue;

            float score =
                (hpValue * settings.hpWeight) +
                (attackValue * settings.attackWeight) +
                (defenseValue * settings.defenseWeight) +
                bonusValue;

            total += Mathf.Max(0, Mathf.RoundToInt(score));
        }

        return total;
    }

    public static Team ResolveTimeoutWinner(BattleTopHUDSettingsData settings)
    {
        if (settings == null)
            settings = BattleTopHUDSettingsData.CreateDefault();

        Team playerTeam = settings.playerTeam;
        Team enemyTeam = settings.enemyTeam;

        CombatHealth playerBase = FindMainBase(playerTeam);
        CombatHealth enemyBase = FindMainBase(enemyTeam);

        bool playerBaseAlive = playerBase != null && !playerBase.IsDead;
        bool enemyBaseAlive = enemyBase != null && !enemyBase.IsDead;

        if (playerBaseAlive && !enemyBaseAlive) return playerTeam;
        if (!playerBaseAlive && enemyBaseAlive) return enemyTeam;

        if (settings.compareMainBaseHpFirst)
        {
            int compareBase = CompareMainBaseHealth(playerBase, enemyBase);
            if (compareBase > 0) return playerTeam;
            if (compareBase < 0) return enemyTeam;
        }

        int playerPower = CalculateTeamPower(playerTeam, settings);
        int enemyPower = CalculateTeamPower(enemyTeam, settings);
        if (playerPower > enemyPower) return playerTeam;
        if (enemyPower > playerPower) return enemyTeam;

        int playerGold = GetTeamGold(playerTeam);
        int enemyGold = GetTeamGold(enemyTeam);
        if (playerGold > enemyGold) return playerTeam;
        if (enemyGold > playerGold) return enemyTeam;

        return settings.tiesFavorPlayer ? playerTeam : enemyTeam;
    }

    public static int GetTeamGold(Team team)
    {
        if (GameManager.Instance == null) return 0;
        if (team == Team.A) return GameManager.Instance.teamAGold;
        if (team == Team.B) return GameManager.Instance.teamBGold;
        return 0;
    }

    public static CombatHealth FindMainBase(Team team)
    {
        MainBaseDefense[] bases = Object.FindObjectsByType<MainBaseDefense>(FindObjectsSortMode.None);
        for (int i = 0; i < bases.Length; i++)
        {
            MainBaseDefense mb = bases[i];
            if (mb == null || mb.ownerTeam != team) continue;
            CombatHealth health = mb.GetComponent<CombatHealth>();
            if (health != null) return health;
        }

        string fallbackName = team == Team.A ? "MainBase_A" : (team == Team.B ? "MainBase_B" : string.Empty);
        if (!string.IsNullOrEmpty(fallbackName))
        {
            GameObject go = GameObject.Find(fallbackName);
            if (go != null)
                return go.GetComponent<CombatHealth>();
        }

        return null;
    }

    private static int CompareMainBaseHealth(CombatHealth a, CombatHealth b)
    {
        float aNormalized = a != null && a.maxHP > 0 ? (float)a.currentHP / a.maxHP : 0f;
        float bNormalized = b != null && b.maxHP > 0 ? (float)b.currentHP / b.maxHP : 0f;

        if (!Mathf.Approximately(aNormalized, bNormalized))
            return aNormalized > bNormalized ? 1 : -1;

        int aCurrent = a != null ? a.currentHP : 0;
        int bCurrent = b != null ? b.currentHP : 0;
        if (aCurrent == bCurrent) return 0;
        return aCurrent > bCurrent ? 1 : -1;
    }

    private static bool TryClassify(
        CombatHealth health,
        BattleTopHUDSettingsData settings,
        out float hpValue,
        out float attackValue,
        out float defenseValue,
        out float bonusValue)
    {
        hpValue = settings.useCurrentHpForPower ? health.currentHP : health.maxHP;
        defenseValue = health.defense;
        attackValue = 0f;
        bonusValue = 0f;

        UnitController unit = health.GetComponent<UnitController>();
        if (unit != null)
        {
            if (!settings.includeUnitsInPower) return false;
            attackValue = unit.attack;
            defenseValue = unit.defense;
            hpValue = settings.useCurrentHpForPower ? health.currentHP : unit.hp;
            return true;
        }

        HeroController hero = health.GetComponent<HeroController>();
        if (hero != null)
        {
            if (!settings.includeHeroesInPower) return false;
            if (hero.heroCard != null)
            {
                attackValue = hero.heroCard.attack;
                defenseValue = hero.heroCard.defense;
                hpValue = settings.useCurrentHpForPower ? health.currentHP : hero.heroCard.hp;
                bonusValue = hero.heroCard.abilityDamage * settings.heroAbilityWeight;
            }
            return true;
        }

        MainBaseDefense mainBase = health.GetComponent<MainBaseDefense>();
        if (mainBase != null)
        {
            if (!settings.includeMainBasesInPower) return false;
            attackValue = mainBase.attackDamage;
            defenseValue = mainBase.baseDefense;
            hpValue = settings.useCurrentHpForPower ? health.currentHP : mainBase.baseHP;
            return true;
        }

        GoldMineBuilding goldMine = health.GetComponent<GoldMineBuilding>();
        if (goldMine != null)
        {
            if (!settings.includeBuildingsInPower) return false;
            attackValue = 0f;
            return true;
        }

        BarracksBuilding barracks = health.GetComponent<BarracksBuilding>();
        if (barracks != null)
        {
            if (!settings.includeBuildingsInPower) return false;
            attackValue = 0f;
            return true;
        }

        if (!settings.includeBuildingsInPower) return false;
        return true;
    }
}
