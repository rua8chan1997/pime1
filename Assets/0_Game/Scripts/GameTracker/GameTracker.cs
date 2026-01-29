using System;
using System.Linq;
using Falcon.Modules.Level.Core;
using Game.Shop;

namespace Game.GameTracker
{
    public class GameTracker : SingletonObject<GameTracker>
    {
        private int _currentLevel;
        private bool _isFirstTry;
        private bool _hasFailedInCurrentLevel;

        private string GetCurrentDateString()
        {
            return DateTime.UtcNow.Date.ToString("yyyy-MM-dd");
        }

        public void OnGameLogin()
        {
        }

        public void OnSessionStart()
        {
        }

        public void OnSessionEnd(long playTimeSeconds)
        {
          
        }

        public void OnMatchStart(int levelIndex)
        {
        }


        public void OnLevelWin(bool isFirstTry = false)
        {

        }

        public void OnLevelFail()
        {
        }

        public void OnLevelRetry()
        {
        }

        public void OnInterstitialAdOpened()
        {
        }

        public void OnInterstitialAdClosed()
        {
        }

        public void OnRewardVideoOpened()
        {
        }

        public void OnRewardVideoClosed()
        {
        }

        public void OnRewardVideoWatched(int currentLevel)
        {
        }

        public void OnReviveUsed(bool isFromRewardVideo)
        {
        }

        public void OnBoosterUsed(int boosterIndex, bool isFromRewardVideo, bool isInFirstTry, bool isAfterFail)
        {
        }


        public void OnEventDisplayed()
        {
        }

        public void OnEventJoined()
        {
        }

        public void OnEventGiftClaimed()
        {
        }

        public void OnClanVisited()
        {
        }

        public void OnClanHelpProvided()
        {
        }

        public void OnClanRequestMade()
        {
        }

        public void OnLeaderboardVisited()
        {
        }

        public void OnRivalEventDisplayed()
        {
        }

        public void OnRivalEventJoined()
        {
        }

        public void OnInterstitialShown(int level)
        {
        }
    }
}

