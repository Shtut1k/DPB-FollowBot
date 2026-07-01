using System.Linq;
using System.Threading.Tasks;
using DreamPoeBot.BotFramework;
using DreamPoeBot.Loki.Bot;
using DreamPoeBot.Loki.Common;
using DreamPoeBot.Loki.Game;
using DreamPoeBot.Loki.Game.GameData;
using DreamPoeBot.Loki.Game.NativeWrappers;
using DreamPoeBot.Loki.Game.Objects;
using FollowBot.SimpleEXtensions;
using log4net;


namespace FollowBot
{
    class FollowTask : ITask
    {
        private readonly ILog Log = Logger.GetLoggerInstanceForType();
        private int FollowFailCounter = 0;
        private PartyMember leaderPartyEntry => LokiPoe.InstanceInfo.PartyMembers.FirstOrDefault(x => x.MemberStatus == PartyStatus.PartyLeader);
        private Player leaderPlayerEntry => LokiPoe.ObjectManager.GetObjectsByType<Player>().FirstOrDefault(x => x.Name == leaderPartyEntry.PlayerEntry.Name);

        public string Name { get { return "FollowTask"; } }
        public string Description { get { return "This task will Follow a Leader."; } }
        public string Author { get { return "NotYourFriend, origial code from Unknown"; } }
        public string Version { get { return "0.0.0.1"; } }


        public void Start()
        {
            Log.InfoFormat("[{0}] Task Loaded.", Name);
        }
        public void Stop()
        {

        }
        public void Tick()
        {
            
        }

        public async Task<bool> Run()
        {
            if (!LokiPoe.IsInGame || LokiPoe.Me.IsDead || LokiPoe.Me.IsInTown || LokiPoe.Me.IsInHideout)
            {
                return false;
            }
            
            if (leaderPartyEntry == null || leaderPartyEntry.PlayerEntry.Name == LokiPoe.Me.Name) return false;
            
            if (leaderPlayerEntry == null) return false;
            var distance = leaderPlayerEntry.Position.Distance(LokiPoe.Me.Position);

            if (distance > FollowBotSettings.Instance.FollowDistance)
            {
                if (distance < 40) LokiPoe.InGameState.SkillBarHud.UseAt(FollowBot.LastBoundMoveSkillSlot, false, leaderPlayerEntry.Position, true);
                else
                {
                    if (!Move.Towards(leaderPlayerEntry.Position, "moving close to leader"))
                    {
                        FollowFailCounter++;
                        if (FollowFailCounter > 5)
                        {
                            Log.DebugFormat("[{0}] Failed to follow party leader {1} times, porting to Town.", Name, FollowFailCounter);
                            FollowFailCounter = 0;
                            await PlayerAction.TpToTown();
                            return true;
                        }
                        Log.DebugFormat("[{0}] Failed to follow party leader [failcounter:{1}], looking for a areatransition.", Name, FollowFailCounter);
                        AreaTransition areatransition = null;
                        //if (LokiPoe.CurrentWorldArea.Name == "The Rottin Core")
                        //{                        
                        //    areatransition = GetRottingCoreTransition(leaderPlayerEntry);                        
                        //}
                        if (areatransition == null)
                        {
                            areatransition =
                                LokiPoe.ObjectManager.GetObjectsByType<AreaTransition>()
                                    .FirstOrDefault(x => x.Position.Distance(LokiPoe.Me.Position) < 100);
                        }
                        if (areatransition == null) return false;
                        Log.DebugFormat("[{0}] Found areatransition [{1}].", Name, areatransition.Name);
                        await Move.AtOnce(areatransition.Position, "moving to area transition");
                        var trans =
                            await PlayerAction.TakeTransition(areatransition);

                        if (!trans)
                        {
                            Log.DebugFormat("[{0}] Areatransition error: [{1}].", Name, false);
                        }

                    }
                    else
                    {
                        FollowFailCounter = 0;
                    }
                }
                
            }
            else
            {
                KeyManager.ClearAllKeyStates();
            }
            return true;
        }

        private AreaTransition GetRottingCoreTransition(Player leaderPlayerEntry)
        {
            var leaderPosition = leaderPlayerEntry.Position;
            var areatransition = LokiPoe.ObjectManager.GetObjectsByType<AreaTransition>()
                .FirstOrDefault(x => x.Name == "The Black Core");
            if (areatransition == null)
                areatransition = LokiPoe.ObjectManager.GetObjectsByType<AreaTransition>()
                    .FirstOrDefault(x => x.Name == "The Black Heart" && x.Distance < 140);
            if (areatransition == null && leaderPosition.X < 900)
            {
                areatransition =
                    LokiPoe.ObjectManager.GetObjectsByType<AreaTransition>()
                        .FirstOrDefault(x => x.Name == "Shavronne's Sorrow" && x.Distance < 120);
            }
            else if (areatransition == null && leaderPosition.X < 1325)
            {
                areatransition =
                    LokiPoe.ObjectManager.GetObjectsByType<AreaTransition>()
                        .FirstOrDefault(x => x.Name == "Maligaro's Misery" && x.Distance < 140);
            }
            else if (areatransition == null && leaderPosition.X < 2103)
            {
                areatransition =
                    LokiPoe.ObjectManager.GetObjectsByType<AreaTransition>()
                        .FirstOrDefault(x => x.Name == "Doedre's Despair" && x.Distance < 140);
            }            
            return areatransition;
        }

        public async Task<LogicResult> Logic(Logic logic)
        {
            return LogicResult.Unprovided;
        }

        public MessageResult Message(Message message)
        {
            return MessageResult.Unprocessed;
        }
    }
}