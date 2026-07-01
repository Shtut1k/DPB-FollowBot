using System.ComponentModel;
using DreamPoeBot.Loki;
using DreamPoeBot.Loki.Common;
using Newtonsoft.Json;

namespace FollowBot
{
    public class FollowBotSettings : JsonSettings
    {
        private static FollowBotSettings _instance;
        public static FollowBotSettings Instance => _instance ?? (_instance = new FollowBotSettings());

        private FollowBotSettings()
            : base(GetSettingsFilePath(Configuration.Instance.Name, "FollowBot.json"))
        {

        }

        private bool _ignoreHiddenAuras;

        [DefaultValue(false)]
        public bool IgnoreHiddenAuras
        {
            get { return _ignoreHiddenAuras; }
            set
            { _ignoreHiddenAuras = value; NotifyPropertyChanged(() => IgnoreHiddenAuras); }
        }
        
        private string _acceptedManualInviteNames;
        private int _followDistance;
        private int _maxCombatDistance;

        #region Party Role
        private bool _shouldKill;
        #endregion
        
        [DefaultValue("")]
        public string InviteWhiteList
        {
            get { return _acceptedManualInviteNames; }
            set
            { _acceptedManualInviteNames = value; NotifyPropertyChanged(() => InviteWhiteList); }
        }
        [DefaultValue(25)]
        public int FollowDistance
        {
            get { return _followDistance; }
            set
            { _followDistance = value; NotifyPropertyChanged(() => FollowDistance); }
        }
        [DefaultValue(40)]
        public int MaxCombatDistance
        {
            get { return _maxCombatDistance; }
            set
            { _maxCombatDistance = value; NotifyPropertyChanged(() => MaxCombatDistance); }
        }
        #region Party Role
        [DefaultValue(true)]
        public bool ShouldKill
        {
            get { return _shouldKill; }
            set
            { _shouldKill = value; NotifyPropertyChanged(() => ShouldKill); }
        }


        #endregion

    }
}

    