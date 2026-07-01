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
    class PreCombatFollowTask : ITask
    {
        private readonly ILog Log = Logger.GetLoggerInstanceForType();
        private int FollowFailCounter = 0;
        private PartyMember leaderPartyEntry => LokiPoe.InstanceInfo.PartyMembers.FirstOrDefault(x => x.MemberStatus == PartyStatus.PartyLeader);
        private Player leaderPlayerEntry => LokiPoe.ObjectManager.GetObjectsByType<Player>().FirstOrDefault(x => x.Name == leaderPartyEntry.PlayerEntry.Name);

        public string Name { get { return "PreCombatFollowTask"; } }
        public string Description { get { return "This task will keep the bot under a specific distance from the leader, in combat situation."; } }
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
            if (distance > FollowBotSettings.Instance.MaxCombatDistance)
            {
                if (distance < 40) LokiPoe.InGameState.SkillBarHud.UseAt(FollowBot.LastBoundMoveSkillSlot, false, leaderPlayerEntry.Position, true);
                else
                {
                    if (!Move.Towards(leaderPlayerEntry.Position, "moving close to leader"))
                    {
                        FollowFailCounter++;
                        if (FollowFailCounter > 3)
                        {
                            Log.DebugFormat("[{0}] Failed to follow party leader {1} times, returning true to let the combat executa and eventually clear blocking mobs.", Name, FollowFailCounter);
                            FollowFailCounter = 0;
                            return false;
                        }
                    }
                    else
                    {
                        FollowFailCounter = 0;
                    }
                }
                
                return true;
            }
            else
            {
                KeyManager.ClearAllKeyStates();
            }
            return false;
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
