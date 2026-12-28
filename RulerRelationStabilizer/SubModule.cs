using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace RulerRelationStabilizer
{
    public class SubModule : MBSubModuleBase
    {
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            if (game.GameType is Campaign && gameStarterObject is CampaignGameStarter starter)
            {
                starter.AddBehavior(new RulerRelationBehavior());
            }
        }
    }

    internal sealed class ModConfig
    {
        public bool ApplyToAllLords = true;
        public bool EnableGameStartChange = true;
        public bool SetExactValue = true;
        public int GameStartValue = 50;
        public bool EnableDailyChange = true;
        public int DailyRelationGain = 1;
        public int DailyTargetCap = 50;

        public static ModConfig Load()
        {
            var config = new ModConfig();
            try
            {
                ReadFromMcm(config);
            }
            catch
            {
                // MCM is not installed or loaded; fall back to default values above
            }
            return config;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ReadFromMcm(ModConfig config)
        {
            var settings = Settings.Instance;
            if (settings == null)
                return;

            config.ApplyToAllLords = settings.ApplyToAllLords;
            config.EnableGameStartChange = settings.EnableGameStartChange;
            config.SetExactValue = settings.GameStartMode.SelectedIndex == 1;
            config.GameStartValue = settings.GameStartValue;
            config.EnableDailyChange = settings.EnableDailyChange;
            config.DailyRelationGain = settings.DailyRelationGain;
            config.DailyTargetCap = settings.DailyTargetCap;
        }
    }

    public class RulerRelationBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, OnNewGameCreatedEnd);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
        }

        private void OnNewGameCreatedEnd(CampaignGameStarter starter)
        {
            ModConfig config = ModConfig.Load();
            if (!config.EnableGameStartChange)
                return;

            int value = config.GameStartValue;

            foreach (var pair in GetTargetHeroPairs(config.ApplyToAllLords))
            {
                if (config.SetExactValue)
                {
                    int clamped = MBMath.ClampInt(value, -100, 100);
                    CharacterRelationManager.SetHeroRelation(pair.ruler, pair.vassal, clamped);
                }
                else if (value != 0)
                {
                    ChangeRelationAction.ApplyRelationChangeBetweenHeroes(
                        pair.ruler, pair.vassal, value, showQuickNotification: false);
                }
            }
        }

        private void OnDailyTick()
        {
            ModConfig config = ModConfig.Load();
            if (!config.EnableDailyChange || config.DailyRelationGain == 0)
                return;

            int delta = config.DailyRelationGain;
            int cap = MBMath.ClampInt(config.DailyTargetCap, -100, 100);

            foreach (var pair in GetTargetHeroPairs(config.ApplyToAllLords))
            {
                int current = pair.ruler.GetRelation(pair.vassal);

                if (delta > 0)
                {
                    if (current >= cap)
                        continue;

                    int step = Math.Min(delta, cap - current);
                    ChangeRelationAction.ApplyRelationChangeBetweenHeroes(
                        pair.ruler, pair.vassal, step, showQuickNotification: false);
                }
                else
                {
                    if (current <= cap)
                        continue;

                    int step = Math.Max(delta, cap - current);
                    ChangeRelationAction.ApplyRelationChangeBetweenHeroes(
                        pair.ruler, pair.vassal, step, showQuickNotification: false);
                }
            }
        }

        private IEnumerable<(Hero ruler, Hero vassal)> GetTargetHeroPairs(bool includeAllLords)
        {
            foreach (Kingdom kingdom in Kingdom.All)
            {
                if (kingdom.IsEliminated || kingdom.Leader == null || kingdom.Leader == Hero.MainHero)
                    continue;

                Hero ruler = kingdom.Leader;

                foreach (Clan clan in kingdom.Clans)
                {
                    if (clan.IsEliminated || clan == Clan.PlayerClan)
                        continue;

                    if (includeAllLords)
                    {
                        foreach (Hero lord in clan.AliveLords)
                        {
                            if (lord != null && lord.IsAlive && !lord.IsChild && lord != ruler && lord != Hero.MainHero)
                            {
                                yield return (ruler, lord);
                            }
                        }
                    }
                    else
                    {
                        Hero clanLeader = clan.Leader;
                        if (clanLeader != null && clanLeader.IsAlive && clanLeader != ruler && clanLeader != Hero.MainHero)
                        {
                            yield return (ruler, clanLeader);
                        }
                    }
                }
            }
        }

        public override void SyncData(IDataStore dataStore) { }
    }
}
