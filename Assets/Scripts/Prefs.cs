using System;
using System.Collections.Generic;

namespace Games.JumpingJoe
{
    public class Prefs
    {
        public static string SELECTED_CHARACTER = "selected_character";
        public static string UNLOCKED_CHARACTERS = "unlocked_characters";
        public static string SELECTED_SHIELD = "selected_shield";
        public static string UNLOCKED_SHIELDS = "unlocked_shields";
        public static string SELECTED_TRAIL = "selected_trail";
        public static string UNLOCKED_TRAILS = "unlocked_trails";
        public static string SOUND_STATE = "sound_state";
        public static string MUSIC_STATE = "music_state";
        public static string FACEBOOK_GIFT_RECEIVED = "facebook_gift_received";
        public static string TWITTER_GIFT_RECEIVED = "twitter_gift_received";
        public static string NEXT_GIFT_TIMESTAMP = "next_gift_timestamp";

        public static string UNLOCK_HARD_MODE = "unlock_hard_mode";
        public static string UNLOCK_HARD_MODE_PROGRESS = "unlock_hard_mode_progress";
        public static string UNLOCK_HARD_MODE_SHOW = "unlock_hard_mode_show";
        public static string UNLOCK_TIME_ATTACK = "unlock_time_attack";
        public static string UNLOCK_TIME_ATTACK_PROGRESS = "unlock_time_attack_progress";
        public static string UNLOCK_TIME_ATTACK_SHOW = "unlock_time_attack_show";
        public static string DONT_ASK_FOR_LOGIN = "dont_ask_for_login";
        public static string NOTIFICATION_MESSAGES = "notification_messages";
        public static string FIRST_REWARD_RECEIVED = "first_reward_received";
        public static string PENDING_ORDER = "pending_order";
        public static string LOCAL_NOTIFICATIONS_STATE = "local_notifications_state";
        public static string INPUT_MODE = "input_mode";
        public static string ASK_FOR_CONTROL_METHOD = "ask_for_control_method";

        public static string FIRST_GAME_LAUNCH_TIME = "first_game_launch_time";
        public static string RATE_US_GAME_DELAY_COUNT = "rate_us_game_delay_count";
        public static string GAME_WITOUTH_ADS_COUNT = "game_without_ads_count";
        public static string GAME_WITOUTH_GAME_OVER_POPUP_COUNT = "game_without_game_over_count";
        public static string VISITED_MAIN_MENU = "visited_main_menu";

        public static string SKILL_LEVEL_PREFIX = "skill_level_";
        public static string SKILL_BOOST_TIMESTAMP = "skill_boost_timestamp";
        public static string HIGHSCORE_PREFIX = "highscore_";
        public static string ACHIEVEMENT_CATEGORY_PREFIX = "AchievementCategory_";
        public static string TIME_RECORDS = "time_records";
        public static string SHIELD_COUNT = "shield_count";
        public static string BOOST_COUNT = "boost_count";
        public static string DIAMONDS = "diamonds";
        public static string USER_XP = "userXp";
        public static string FIRST_RUN = "first_run";
        public static string GIVE_LEVEL_REWARD = "give_level_reward";
        public static string COLLECTED_MISSIONS = "collected_missions";
        public static string APP42_PLAYER_NAME = "app42PlayerName";
        public static string LAST_SPECIAL_OFFER_TIME = "lastSpecialOfferTime";
        public static string NEXT_AD = "next_ad";
        public static string SHOW_SPECIAL_OFFER_POPUP = "showSpecialOfferPopup";
        public static string PREMIUM = "premium";
        public static string FACEBOOK_LOGIN_STATUS = "facebook_login_status";
        public static string RATE_US_AVAILABLE = "rate_us_available";
        public static string PLAYING_TIME = "playing_time";
        public static string BOUGHT_PACK = "bought_pack";
        public static string STORE_VISITED = "store_visited";

        public static string GALAXY_BONUS_RECEIVED = "galaxy_bonus_received";

        public static bool autosave = true;

        public static void Save()
        {
            JsonPrefs.Save();
        }

        public static void Autosave()
        {
            if (autosave)
            {
                Save();
            }
        }

        public static void DeleteAll()
        {
            JsonPrefs.DeleteAll();
        }


        public static string loadUnlockedCharactersAsString()
        {
            return JsonPrefs.GetString(UNLOCKED_CHARACTERS, "");
        }

        public static void saveUnlockedCharactersAsString(string characters)
        {
            JsonPrefs.SetString(UNLOCKED_CHARACTERS, characters);
            Autosave();
        }

        public static List<int> loadUnlockedCharacters()
        {
            return new List<int>(PlayerPrefsX.GetIntArray(UNLOCKED_CHARACTERS));
        }

        public static void saveUnlockedCharacters(List<int> characters)
        {
            PlayerPrefsX.SetIntArray(UNLOCKED_CHARACTERS, characters.ToArray());
            Save();
        }

        public static void saveBoughtCharacterPack(List<string> packs)
        {
            PlayerPrefsX.SetStringArray(BOUGHT_PACK, packs.ToArray());
            Save();
        }

        public static void saveBoughtCharacterPackAsString(string packs)
        {
            JsonPrefs.SetString(BOUGHT_PACK, packs);
            Autosave();
        }

        public static List<string> loadBoughtCharacterPack()
        {
            return new List<string>(PlayerPrefsX.GetStringArray(BOUGHT_PACK));
        }

        public static string loadBoughtCharacterPackAsString()
        {
            return JsonPrefs.GetString(BOUGHT_PACK, "");
        }

        public static void saveSelectedCharacterId(int id)
        {
            JsonPrefs.SetInt(SELECTED_CHARACTER, id);
            Autosave();
        }

        public static int loadSelectedCharacterId(int defaultCharacterId)
        {
            return JsonPrefs.GetInt(SELECTED_CHARACTER, defaultCharacterId);
        }


        public static string loadUnlockedShieldsAsString()
        {
            return JsonPrefs.GetString(UNLOCKED_SHIELDS, "");
        }

        public static void saveUnlockedShieldsAsString(string shields)
        {
            JsonPrefs.SetString(UNLOCKED_SHIELDS, shields);
            Autosave();
        }

        public static List<int> loadUnlockedShieldsId()
        {
            return new List<int>(PlayerPrefsX.GetIntArray(UNLOCKED_SHIELDS));
        }

        public static void saveUnlockedShieldsId(List<int> shields)
        {
            PlayerPrefsX.SetIntArray(UNLOCKED_SHIELDS, shields.ToArray());
            Save();
        }

        public static void saveSelectedShieldId(int id)
        {
            JsonPrefs.SetInt(SELECTED_SHIELD, id);
            Autosave();
        }

        public static int loadSelectedShieldId(int defaultId)
        {
            return JsonPrefs.GetInt(SELECTED_SHIELD, defaultId);
        }


        public static string loadUnlockedTrailsAsString()
        {
            return JsonPrefs.GetString(UNLOCKED_TRAILS, "");
        }

        public static void saveUnlockedTrailsAsString(string trails)
        {
            JsonPrefs.SetString(UNLOCKED_TRAILS, trails);
            Autosave();
        }

        public static List<int> loadUnlockedTrailsId()
        {
            return new List<int>(PlayerPrefsX.GetIntArray(UNLOCKED_TRAILS));
        }

        public static void saveUnlockedTrailsId(List<int> trails)
        {
            PlayerPrefsX.SetIntArray(UNLOCKED_TRAILS, trails.ToArray());
            Save();
        }

        public static void saveSelectedTrailId(int id)
        {
            JsonPrefs.SetInt(SELECTED_TRAIL, id);
            Autosave();
        }

        public static int loadSelectedTrailId(int defaultId)
        {
            return JsonPrefs.GetInt(SELECTED_TRAIL, defaultId);
        }

        public static int loadSkillLevel(string skillName)
        {
            return JsonPrefs.GetInt(SKILL_LEVEL_PREFIX + skillName, 0);
        }

        public static void saveSkillLevel(string skillName, int level)
        {
            JsonPrefs.SetInt(SKILL_LEVEL_PREFIX + skillName, level);
            Autosave();
        }

        public static long loadSkillsBoostTimestamp()
        {
            return PlayerPrefsX.GetLong(SKILL_BOOST_TIMESTAMP, 0);
        }

        public static void saveSkillsBoostTimestamp(long timestamp)
        {
            PlayerPrefsX.SetLong(SKILL_BOOST_TIMESTAMP, timestamp);
            Autosave();
        }

        public static SoundModel.SoundState loadSoundState()
        {
            return (SoundModel.SoundState)JsonPrefs.GetInt(SOUND_STATE, (int)SoundModel.SoundState.On);
        }

        public static SoundModel.SoundState loadMusicState()
        {
            return (SoundModel.SoundState)JsonPrefs.GetInt(MUSIC_STATE, (int)SoundModel.SoundState.On);
        }

        public static void saveSoundState(SoundModel.SoundState state)
        {
            JsonPrefs.SetInt(SOUND_STATE, (int)state);
            Autosave();
        }

        public static void saveMusicState(SoundModel.SoundState state)
        {
            JsonPrefs.SetInt(MUSIC_STATE, (int)state);
            Autosave();
        }

        public static bool loadFacebookGiftReceived()
        {
            return PlayerPrefsX.GetBool(FACEBOOK_GIFT_RECEIVED, false);
        }

        public static void saveFacebookGiftReceived(bool value)
        {
            PlayerPrefsX.SetBool(FACEBOOK_GIFT_RECEIVED, value);
            Autosave();
        }

        public static bool loadTwitterGiftReceived()
        {
            return PlayerPrefsX.GetBool(TWITTER_GIFT_RECEIVED, false);
        }

        public static void saveTwitterGiftReceived(bool value)
        {
            PlayerPrefsX.SetBool(TWITTER_GIFT_RECEIVED, value);
            Autosave();
        }

        public static long loadNextGiftTimestamp()
        {
            return PlayerPrefsX.GetLong(NEXT_GIFT_TIMESTAMP, DateTime.Now.Ticks);
        }

        public static void saveNextGiftTimestamp(long ticks)
        {
            PlayerPrefsX.SetLong(NEXT_GIFT_TIMESTAMP, ticks);
            Autosave();
        }

        public static void saveUnlockHardMode(bool value)
        {
            PlayerPrefsX.SetBool(UNLOCK_HARD_MODE, value);
            Autosave();
        }

        public static bool loadUnlockHardMode()
        {
            return PlayerPrefsX.GetBool(UNLOCK_HARD_MODE, false);
        }

        public static void saveUnlockHardModeProgress(int progress)
        {
            JsonPrefs.SetInt(UNLOCK_HARD_MODE_PROGRESS, progress);
            Autosave();
        }

        public static int loadUnlockHardModeProgres()
        {
            return JsonPrefs.GetInt(UNLOCK_HARD_MODE_PROGRESS, 0);
        }

        public static void saveShowUnlockHardMode(bool show)
        {
            PlayerPrefsX.SetBool(UNLOCK_HARD_MODE_SHOW, show);
            Autosave();
        }

        public static bool loadShowUnlockHardMode()
        {
            return PlayerPrefsX.GetBool(UNLOCK_HARD_MODE_SHOW, false);
        }

        public static void saveUnlockTimeAttack(bool value)
        {
            PlayerPrefsX.SetBool(UNLOCK_TIME_ATTACK, value);
            Autosave();
        }

        public static bool loadUnlockTimeAttack()
        {
            return PlayerPrefsX.GetBool(UNLOCK_TIME_ATTACK, false);
        }

        public static void saveUnlockTimeAttackProgress(float progress)
        {
            JsonPrefs.SetFloat(UNLOCK_TIME_ATTACK_PROGRESS, progress);
            Autosave();
        }

        public static float loadUnlockTimeAttackProgres()
        {
            return JsonPrefs.GetFloat(UNLOCK_TIME_ATTACK_PROGRESS, 0);
        }

        public static void saveShowUnlockTimeAttack(bool show)
        {
            PlayerPrefsX.SetBool(UNLOCK_TIME_ATTACK_SHOW, show);
            Autosave();
        }

        public static bool loadShowUnlockTimeAttack()
        {
            return PlayerPrefsX.GetBool(UNLOCK_TIME_ATTACK_SHOW, false);
        }

        public static bool loadDontAskForLogin()
        {
            return PlayerPrefsX.GetBool(DONT_ASK_FOR_LOGIN, false);
        }

        public static void saveDontAskForLogin(bool value)
        {
            PlayerPrefsX.SetBool(DONT_ASK_FOR_LOGIN, value);
            Autosave();
        }

        public static string loadNotificationMessagesAsString()
        {
            return JsonPrefs.GetString(NOTIFICATION_MESSAGES, "");
        }

        public static void saveNotificationMessagesAsString(string messages)
        {
            JsonPrefs.SetString(Prefs.NOTIFICATION_MESSAGES, messages);
            Autosave();
        }

        public static bool[] loadNotificationMessages(int defaultSize)
        {
            return PlayerPrefsX.GetBoolArray(NOTIFICATION_MESSAGES, false, defaultSize);
        }

        public static void saveNotificationMessages(bool[] messages)
        {
            PlayerPrefsX.SetBoolArray(NOTIFICATION_MESSAGES, messages);
            Save();
        }

        public static bool loadFirstRewardReceived()
        {
            return PlayerPrefsX.GetBool(FIRST_REWARD_RECEIVED, false);
        }

        public static void saveFirstRewardReceived(bool value)
        {
            PlayerPrefsX.SetBool(FIRST_REWARD_RECEIVED, value);
            Autosave();
        }

        public static void savePendingOrder(int diamondsAmount)
        {
            JsonPrefs.SetInt(PENDING_ORDER, diamondsAmount);
            Autosave();
        }

        public static int loadPendingOrder()
        {
            return JsonPrefs.GetInt(PENDING_ORDER, 0);
        }

        public static void saveLocalNotificationsState(int state)
        {
            JsonPrefs.SetInt(LOCAL_NOTIFICATIONS_STATE, state);
            Autosave();
        }

        public static int loadLocalNotificationsState()
        {
            return JsonPrefs.GetInt(LOCAL_NOTIFICATIONS_STATE, 0);
        }

        public static int loadInputMode()
        {
            return JsonPrefs.GetInt(INPUT_MODE, 0);
        }

        public static void saveInputMode(int mode)
        {
            JsonPrefs.SetInt(INPUT_MODE, mode);
            Autosave();
        }

        public static int loadAskForControlMethod()
        {
            return JsonPrefs.GetInt(ASK_FOR_CONTROL_METHOD, 0);
        }

        public static void saveAskForControlMethod(int games)
        {
            JsonPrefs.SetInt(ASK_FOR_CONTROL_METHOD, games);
            Autosave();
        }

        public static void saveHighscore(GameModel.GameMode gameMode, int score)
        {
            string prefName = HIGHSCORE_PREFIX + (int)gameMode;
            JsonPrefs.SetInt(prefName, score);
            Autosave();
        }

        public static int loadHighscore(GameModel.GameMode gameMode)
        {
            return JsonPrefs.GetInt(HIGHSCORE_PREFIX + (int)gameMode, 0);
        }


        public static int loadGamesWithoutAds()
        {
            return JsonPrefs.GetInt(Prefs.GAME_WITOUTH_ADS_COUNT, 0);
        }

        public static void saveGamesWithoutAds(int count)
        {
            JsonPrefs.SetInt(Prefs.GAME_WITOUTH_ADS_COUNT, count);
            Autosave();
        }

        public static string loadTimeRecords()
        {
            return JsonPrefs.GetString(TIME_RECORDS, "{}");
        }

        public static void saveTimeRecords(string value)
        {
            JsonPrefs.SetString(TIME_RECORDS, value);
            Autosave();
        }

        public static int loadShieldCount()
        {
            return JsonPrefs.GetInt(SHIELD_COUNT, 0);
        }

        public static void saveShieldCount(int count)
        {
            JsonPrefs.SetInt(SHIELD_COUNT, count);
            Autosave();
        }

        public static int loadBoostCount(int startValue = 0)
        {
            return JsonPrefs.GetInt(BOOST_COUNT, startValue);
        }

        public static void saveBoostCount(int count)
        {
            JsonPrefs.SetInt(BOOST_COUNT, count);
            Autosave();
        }

        public static int loadDiamonds()
        {
            return JsonPrefs.GetInt(DIAMONDS, 0);
        }

        public static void saveDiamonds(int amount)
        {
            JsonPrefs.SetInt(DIAMONDS, amount);
            Autosave();
        }

        public static int loadXp()
        {
            return JsonPrefs.GetInt(USER_XP, 0);
        }

        public static void saveXp(int amount)
        {
            JsonPrefs.SetInt(USER_XP, amount);
            Autosave();
        }

        public static int loadFirstRun()
        {
            return JsonPrefs.GetInt(FIRST_RUN, 1);
        }

        public static void saveFirstRun(int value)
        {
            JsonPrefs.SetInt(FIRST_RUN, value);
            Autosave();
        }

        public static int loadGiveLevelReward()
        {
            return JsonPrefs.GetInt(GIVE_LEVEL_REWARD, 0);
        }

        public static void saveGiveLevelReward(int levelNo)
        {
            JsonPrefs.SetInt(GIVE_LEVEL_REWARD, levelNo);
            Autosave();
        }

        public static int loadGamesWithoutGameOverPopup()
        {
            return JsonPrefs.GetInt(GAME_WITOUTH_GAME_OVER_POPUP_COUNT, 0);
        }

        public static void saveGamesWithoutGameOverPopup(int count)
        {
            JsonPrefs.SetInt(Prefs.GAME_WITOUTH_GAME_OVER_POPUP_COUNT, count);
            Autosave();
        }

        public static string loadCollectedMissions()
        {
            return JsonPrefs.GetString(COLLECTED_MISSIONS, "");
        }

        public static void saveCollectedMissions(string value)
        {
            JsonPrefs.SetString(COLLECTED_MISSIONS, value);
            Autosave();
        }

        public static int loadRateUsGameDelayCount()
        {
            return JsonPrefs.GetInt(RATE_US_GAME_DELAY_COUNT, 0);
        }

        public static void saveRateUsGameDelayCount(int count)
        {
            JsonPrefs.SetInt(RATE_US_GAME_DELAY_COUNT, count);
            Autosave();
        }

        public static string loadApp42PlayerName()
        {
            return JsonPrefs.GetString(APP42_PLAYER_NAME, "");
        }

        public static void saveApp42PlayerName(string name)
        {
            JsonPrefs.SetString(APP42_PLAYER_NAME, name);
            Autosave();
        }

        public static int loadMissionProgress(string missionId)
        {
            return JsonPrefs.GetInt(missionId, 0);
        }

        public static void saveMissionProgress(string missionId, int progress)
        {
            JsonPrefs.SetInt(missionId, progress);
            Autosave();
        }


        public static long loadNextAdTime()
        {
            return PlayerPrefsX.GetLong(NEXT_AD, 0);
        }

        public static void saveNextAdTime(long ticks)
        {
            PlayerPrefsX.SetLong(NEXT_AD, ticks);
            Autosave();
        }


        public static bool loadVisitedMainMenu()
        {
            return PlayerPrefsX.GetBool(VISITED_MAIN_MENU, false);
        }


        public static bool loadRateUsAvailable()
        {
            return PlayerPrefsX.GetBool(RATE_US_AVAILABLE, true);
        }


        public static string loadPlayingTime()
        {
            return JsonPrefs.GetString(PLAYING_TIME, "0");
        }

        public static void savePlayingTime(string milis)
        {
            JsonPrefs.SetString(PLAYING_TIME, milis);
            Autosave();
        }

        public static bool loadVisitedStore()
        {
            return PlayerPrefsX.GetBool(STORE_VISITED, false);
        }

        public static void saveVisitedStore(bool isVisited)
        {
            PlayerPrefsX.SetBool(STORE_VISITED, isVisited);
            Autosave();
        }

        public static bool loadGalaxyBonusReceived()
        {
            return PlayerPrefsX.GetBool(GALAXY_BONUS_RECEIVED, false);
        }

        public static void saveGalaxyBonusReceived(bool isReceived)
        {
            PlayerPrefsX.SetBool(GALAXY_BONUS_RECEIVED, isReceived);
            Autosave();
        }
    }
}