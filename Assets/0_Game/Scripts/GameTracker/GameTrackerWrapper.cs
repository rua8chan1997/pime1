namespace Game.GameTracker
{
    public class GameTrackerWrapper : SingletonObject<GameTrackerWrapper>
    {
        public void OnGameLogin()
        {
            GameTracker.Instance.OnGameLogin();
        }

        public void OnSessionStart()
        {
            GameTracker.Instance.OnSessionStart();
        }

        public void OnSessionEnd(long playTimeSeconds)
        {
            GameTracker.Instance.OnSessionEnd(playTimeSeconds);
        }

        public void OnMatchStart(int levelIndex)
        {
            GameTracker.Instance.OnMatchStart(levelIndex);
        }

        public void OnLevelWin(bool isFirstTry = false)
        {
            GameTracker.Instance.OnLevelWin(isFirstTry);
        }

        public void OnLevelFail()
        {
            GameTracker.Instance.OnLevelFail();
        }

        public void OnLevelRetry()
        {
            GameTracker.Instance.OnLevelRetry();
        }

        public void OnInterstitialAdOpened()
        {
            GameTracker.Instance.OnInterstitialAdOpened();
        }

        public void OnInterstitialAdClosed()
        {
            GameTracker.Instance.OnInterstitialAdClosed();
        }

        public void OnRewardVideoOpened()
        {
            GameTracker.Instance.OnRewardVideoOpened();
        }

        public void OnRewardVideoClosed()
        {
            GameTracker.Instance.OnRewardVideoClosed();
        }

        public void OnRewardVideoWatched(int currentLevel)
        {
            GameTracker.Instance.OnRewardVideoWatched(currentLevel);
        }

        public void OnReviveUsed(bool isFromRewardVideo)
        {
            GameTracker.Instance.OnReviveUsed(isFromRewardVideo);
        }

        public void OnBoosterUsed(int boosterIndex, bool isFromRewardVideo, bool isInFirstTry, bool isAfterFail)
        {
            GameTracker.Instance.OnBoosterUsed(boosterIndex, isFromRewardVideo, isInFirstTry, isAfterFail);
        }


        public void OnEventDisplayed()
        {
            GameTracker.Instance.OnEventDisplayed();
        }

        public void OnEventJoined()
        {
            GameTracker.Instance.OnEventJoined();
        }

        public void OnEventGiftClaimed()
        {
            GameTracker.Instance.OnEventGiftClaimed();
        }

        public void OnClanVisited()
        {
            GameTracker.Instance.OnClanVisited();
        }

        public void OnClanHelpProvided()
        {
            GameTracker.Instance.OnClanHelpProvided();
        }

        public void OnClanRequestMade()
        {
            GameTracker.Instance.OnClanRequestMade();
        }

        public void OnLeaderboardVisited()
        {
            GameTracker.Instance.OnLeaderboardVisited();
        }

        public void OnRivalEventDisplayed()
        {
            GameTracker.Instance.OnRivalEventDisplayed();
        }

        public void OnRivalEventJoined()
        {
            GameTracker.Instance.OnRivalEventJoined();
        }

        public void OnInterstitialShown(int level)
        {
            GameTracker.Instance.OnInterstitialShown(level);
        }
    }
}

