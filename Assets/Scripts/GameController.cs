using System;
using System.Collections;
using System.Collections.Generic;
using GO4.SDK;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace Games.JumpingJoe
{
    public class GameController : MonoBehaviour
    {
        [Inject] private GO4SDK _sdk;

        public static GameController i;
        public bool IsInitialized { get; private set; }

        public enum Pickups
        {
            none,
            diamond,
            zoom,
            bomb,
            magnet,
            diamondRush,
            hat
        }

        public enum PlayerState
        {
            Waiting,
            Moving,
        }

        [Serializable]
        public class LevelConfig
        {
            public int colorChangeFrequency = 10;
            public int duration = 100;
            public float cameraRotationMin = -0.08f;
            public float cameraRotationMax = 0.08f;
            public float cameraRotationSpeed = 1f;
            public float lavaSpeed = 3f;
            public int colorSetIndex;
            public int brickSetIndex;
            public int borderSetIndex;
            public GameObject spikesPrefab;
            public float spikesProbability;
            public GameObject movingSpikesPrefab;
            public float movingSpikesProbability;
            public GameObject[] floaterPrefab;
            public float floaterProbability;
            public GameObject batPrefab;
            public float batProbability;
            public int batsCount = 1;
            public GameObject crusherBlockPrefab;
            public float crusherBlockProbability;
            public GameObject cannonPrefab;
            public float cannonProbability;
            public float cannonSleepMin = 2f;
            public float cannonSleepMax = 2f;
            public GameObject volcanoPrefab;
            public float volcanoProbability;
            public float volcanoSleepMin = 2f;
            public float volcanoSleepMax = 2f;
            public float zoomProbability;
            public int diamondValue = 1;
        }

        [Serializable]
        public class ColorSet
        {
            public ColorPalette[] colors;
        }

        [Serializable]
        public class BrickSet
        {
            public GameObject[] bricks;
        }

        [Serializable]
        public class BorderSet
        {
            public GameObject[] borders;
        }

        [Serializable]
        public class ColorPalette
        {
            public Color32 background;
            public Color32 backgroundObjects;
            public Color32 foreground;
            public Color32 foregroundShadow;
            public Color32 foregroundAccent;
            public Color32 foregroundDetails;

            public ColorPalette Clone()
            {
                ColorPalette clone = new ColorPalette();
                clone.background = new Color32(background.r, background.g, background.b, background.a);
                clone.backgroundObjects = new Color32(backgroundObjects.r, backgroundObjects.g, backgroundObjects.b,
                    backgroundObjects.a);
                clone.foreground = new Color32(foreground.r, foreground.g, foreground.b, foreground.a);
                clone.foregroundShadow = new Color32(foregroundShadow.r, foregroundShadow.g, foregroundShadow.b,
                    foregroundShadow.a);
                clone.foregroundAccent = new Color32(foregroundAccent.r, foregroundAccent.g, foregroundAccent.b,
                    foregroundAccent.a);
                clone.foregroundDetails = new Color32(foregroundDetails.r, foregroundDetails.g, foregroundDetails.b,
                    foregroundDetails.a);
                return clone;
            }
        }

        public class LineConfig
        {
            public int[] bricks = new int[4];
            public Pickups[] pickups = new Pickups[4];
            public int lineNumber;
        }

        public PlayerInactivityDetector inactivityDetector;
        public bool deletePrefs;
        public bool devBuild;
        [Space(10)] public GameObject Select_control_Method;
        public bool isControlSelection;

        [Header("Controllers")] public GameMenuController menuController;
        public MainMenuController mainMenuController;
        public GameOverController gameOverController;
        public SquareController square;
        public BoostButton boostButton;
        public DiamondsController diamondsController;
        public HelmetsCounter helmetsCounter;
        public IndicatorsController indicatorsController;
        [Header("Models")] public ShieldModel shieldModel;
        public DiamondsModel diamondsModel;
        public ScoreModel scoreModel;
        public TimeModel timeModel;
        public SkillsModel skillsModel;
        public CharactersModel charactersModel;
        public ShieldVisualModel shieldVisualModel;
        public TrailsModel trailsModel;
        public SoundModel soundModel;
        [Header("Prefabs")] public GameObject diamondPrefab;
        public GameObject bombPrefab;
        public GameObject bombExplosionPrefab;
        public GameObject zoomPrefab;
        public GameObject magnetPrefab;
        public GameObject diamondRushPrefab;
        public GameObject hatPickup;
        public GameObject scoreMark;
        public GameObject highscoreLine;
        public GameObject timeCheckpointLinePrefab;
        public GameObject timeMainCheckpointLinePrefab;
        public GameObject spikesPrefab;
        public GameObject movingSpikesPrefab;
        public GameObject explosionParticlesPrefab;
        public GameObject diamondFloatingTextPrefab;
        public GameObject timeFloatingTextPrefab;
        public GameObject deathFloatingTextPrefab;
        public GameObject helmetPrefab;
        [Header("Anchors")] public Camera cameraGameObject;
        public GameObject controllers;
        public GameObject instructionsGameObject;
        public GameObject tapInstructionsGameObject;
        public GameObject swipeInstructionsGameObject;
        public GameObject joystickInstructionsGameObject;
        public GameObject KioskInstructionsGameObject;
        public FlashBang flashBang;
        public ParticleSystem speedParticles;
        public ParticleSystem confettiParticles;
        public GameObject quickBuyGameObject;
        public GameObject selectControlMethod;
        public GameObject squareGameObject;
        [Header("Materials")] public Material foregroundMaterial;
        public Material maskedForegroundMaterial;
        public Material foregroundShadowMaterial;
        public Material foregroundAccentMaterial;
        public Material foregroundDetailsMaterial;
        public Material backgroundMaterial;
        public Material backgroundObjectsMaterial1;
        public Material backgroundObjectsMaterial2;
        public Material backgroundObjectsMaterial3;
        [Header("Config")] public int linesAhead = 6;

        // Floor on the opening difficulty. levels[0..4] are the easy ramp -- no obstacles at all
        // for the first 20 lines, and no bats/crushers/cannons until well past line 100. A run
        // must never open below this, so the value is clamped rather than trusted.
        public const int MIN_START_LEVEL_INDEX = 5;

        [Tooltip("Index into levels[] that a run begins at. Clamped to MIN_START_LEVEL_INDEX (5) " +
                 "at the low end, so the easy opening ramp can never be selected. The difficulty " +
                 "still climbs from here and clamps at the last entry.")]
        public int startLevelIndex = 7;

        // The difficulty this particular run opens at, drawn in InitializeGame. -1 means the draw
        // has not happened yet, in which case the generator falls back to startLevelIndex.
        private int runStartLevelIndex = -1;

        public Sprite[] diamondSprites;
        public BrickSet[] brickSets;
        public ColorSet[] colorSets;
        public BorderSet[] borderSets;
        public LevelConfig[] levels;
        public int gameWithoutGameOverPopup = 3;
        public bool isFirstGame = true;
        [HideInInspector] public BackViewBehaviour currentBackView;
        public Popup currentPopup;
        private CameraController cameraController;
        private List<LineConfig> lines = new();
        private int currentLine = -1;
        private int currentColorLine = -1;
        private int lastColorLine;
        private int lastLineNumber;
        private int currentX = 1;
        private int lastX = 1;
        private float cameraFollowTimer;
        private float lastZoomLine;
        private bool pauseGameState;
        private bool gameOverState;
        private bool gameStarted;
        public bool moved;
        private bool gameStartedFirstTime;
        private bool muteInGameSound = true;
        private float colorTimer = 1;
        private float runTimer;
        private bool isExitDialogShown;
        private bool lastLineNarrow;
        private int boostToLine;
        private LevelConfig currentLevel;
        private ColorPalette lastColorPalette;
        private ColorPalette targetColorPalette;
        public int currentLevelIndex;
        public int currentPaletteIndex;
        public ColorPalette currentPalette;
        private int clearLinesCounter;
        private int useBombCountInSingleGame;
        private int useMagnetInSingleGame;
        private int collectDiamondUsingMagnet;
        public int NoOfSafeTilesNumberAtStart = 3;
        public int randomInt = 1;
        public Image cloudSaveIcon;
        public Button pauseBtn;

        public PlayerState CurrentPlayerState { get; set; } = PlayerState.Waiting;

        public void clickSound()
        {
            AudioManager.i.PlaySound("click");
        }

        void Start()
        {
            _sdk.Init(() => scoreModel.JumpingJoePlayerScore, () => Timer.instance.timeRemaining);

            IsInitialized = false;
            StartCoroutine(InitializeGame());
            inactivityDetector.OnPlayerInactive += ShowInactivityWarning;
        }

        public void stopTutorial()
        {
            if (instructionsGameObject != null)
            {
                instructionsGameObject.SetActive(false);
            }
        }

        public void showInstructionTutorial()
        {
            if (pauseBtn.transform.localScale == Vector3.one)
            {
                if (instructionsGameObject != null)
                {
                    instructionsGameObject.SetActive(true);
                    updateControlInstructions();
                    updateInstructionsColor();
                }
            }
        }

        void ShowInactivityWarning()
        {
            {
                if (!ContinueGameController.i.transform.GetChild(0).gameObject.activeSelf &&
                    !selectControlMethod.gameObject.activeSelf &&
                    !mainMenuController.transform.parent.gameObject.activeSelf && !i.isGamePaused())
                {
                    if (i.instructionsGameObject != null &&
                        i.instructionsGameObject.activeInHierarchy)
                    {
                        return;
                    }

                    InputController.i.ShowTutorialForInputMode(InputController.i.inputMode);
                }
            }
        }

        private IEnumerator InitializeGame()
        {
            yield return null;
            Application.targetFrameRate = 60;
            AutoRandom.RandomizeSeed();
            AutoRandom.ResetSeed();
            // The level draw below consumes one value from the stream; rewinding afterwards puts
            // the generator back at the start of the seed, so line generation is unaffected by it.
            // A tournament run holds one difficulty for its whole length, drawn fresh each session
            // from [MIN_START_LEVEL_INDEX, last] so the easy opening ramp can never be selected --
            // that draw, not startLevelIndex, is what a run off the PLAY button actually uses.
            // The previous pick is persisted in "Level" only to avoid handing out the same
            // difficulty twice in a row.
            int pickedLevel = PickRandomLevelIndex(JsonPrefs.GetInt("Level", -1));
            AutoRandom.ResetSeed();
            JsonPrefs.SetInt("Level", pickedLevel);

            randomInt = pickedLevel;
            // Free play uses the same draw as its opening difficulty and then ramps forward from
            // there, so neither mode replays the levels in a fixed order.
            runStartLevelIndex = pickedLevel;
            cameraController = cameraGameObject.GetComponent<CameraController>();
            cameraController.ZoomEnabled = false;
            helmetsCounter.hideAllHudElements();
            // Both branches resolve the opening difficulty through the same path the generator
            // uses, so startLevelIndex is honoured whether or not the tutorial is finished.
            startLevel(getLineLevelNumber(0));

            // Without this the opening palette was always index 0, so every run of a given level
            // started on the same tile colours and walked the set in the same order. Rewound after
            // the draw for the same reason the difficulty pick above is: line generation should
            // start at the head of the seed regardless of what the opening palette consumed.
            currentPaletteIndex = PickRandomPaletteIndex(currentLevel.colorSetIndex, -1);
            AutoRandom.ResetSeed();
            lastColorPalette = targetColorPalette = colorSets[currentLevel.colorSetIndex].colors[currentPaletteIndex];
            currentPalette = lastColorPalette.Clone();
            updateMaterialsColors();
            charactersModel.initSelectedItem();
            shieldVisualModel.initSelectedItem();

#if GO4_CORE_APP
            GameModel.gameMode = GameModel.GameMode.Undefined;
#endif
            if (GameModel.isUndefinedGame())
            {
                diamondsController.hideScoreCounter();
                AudioManager.i.PlayMusicWithDelay(GameModel.GameMode.Undefined, 0.1f);
                menuController.showMainMenu();
            }
            else
            {
                fastForwardMenu();
                menuController.startGame(GameModel.gameMode);
            }

            useBombCountInSingleGame = 0;
            useMagnetInSingleGame = 0;
            collectDiamondUsingMagnet = 0;
            SkillsModel.i.SetMaxLevelsForRandomThreeSkills();
            IsInitialized = true;
        }

        // Draws a difficulty uniformly from [MIN_START_LEVEL_INDEX, last], re-rolling once if the
        // draw repeats the previous session's level. Callers must ResetSeed afterwards: the values
        // taken here advance the same AutoRandom stream that line generation reads from.
        private int PickRandomLevelIndex(int previousLevel)
        {
            int lowest = MIN_START_LEVEL_INDEX;
            int highest = levels.Length - 1;
            if (highest <= lowest)
            {
                return Mathf.Clamp(lowest, 0, highest < 0 ? 0 : highest);
            }

            // Range remaps rather than truncating, so the upper bound is reachable -- clamp it back
            // into the array instead of relying on exclusive-max behaviour.
            int picked = Mathf.Clamp(AutoRandom.Range(lowest, highest + 1), lowest, highest);
            if (picked == previousLevel)
            {
                picked = Mathf.Clamp(AutoRandom.Range(lowest, highest + 1), lowest, highest);
            }

            return picked;
        }

        private void fastForwardMenu()
        {
            Vector3 target = squareGameObject.transform.position + Vector3.up * 5;
            cameraGameObject.transform.position =
                new Vector3(target.x, target.y, cameraGameObject.transform.position.z);
            menuController.gameObject.SetActive(false);
        }

        private void OnValidate()
        {
            // Reflect the clamp in the Inspector so a value below the floor doesn't look accepted.
            if (startLevelIndex < MIN_START_LEVEL_INDEX)
            {
                startLevelIndex = MIN_START_LEVEL_INDEX;
            }
        }

        private void startLevel(int levelIndex)
        {
            levelIndex = Mathf.Clamp(levelIndex, 0, levels.Length - 1);

            currentLevelIndex = levelIndex;
            currentLevel = levels[levelIndex];
            cameraController.setAutoRoatate(currentLevel.cameraRotationMin, currentLevel.cameraRotationMax,
                currentLevel.cameraRotationSpeed);
        }

        public void fall()
        {
            GameStats.i.runDeathCause = GameStats.DEATH_CAUSE_FALL;
            gameOver();
            square.fall();
        }

        public void updateSafePosition()
        {
            if (isHarmlessBrick(currentLine, currentX))
            {
                square.resetLastPosition();
                lastX = currentX;
                lastLineNumber = currentLine;
                lastColorLine = currentColorLine;
            }
        }

        private bool isBrick(int lineIndex, int brickIndex)
        {
            int[] line = lines[lineIndex].bricks;
            return brickIndex >= 0 && brickIndex < line.Length && line[brickIndex] != GameModel.BRICK_NONE;
        }

        public bool isHarmlessBrick(int lineIndex, int brickIndex)
        {
            int[] line = lines[lineIndex].bricks;
            return brickIndex >= 0
                   && brickIndex < line.Length
                   && (line[brickIndex] == GameModel.BRICK_NORMAL || line[brickIndex] == GameModel.BRICK_MOVING_SPIKE);
        }

        void Update()
        {
            if (isGameOver() || isGamePaused())
            {
                return;
            }

            InputController.i.handleInput();
            if (i == null || !i.IsInitialized) return;

            updateCurrentPalete();
            updateZoom();
            updateRunTimer();
        }

        private void updateZoom()
        {
            if (cameraController.ZoomEnabled && isPlaying())
            {
                cameraFollowTimer += Time.deltaTime;
                if ((skillsModel.getZoomDuration() - cameraFollowTimer) <
                    IndicatorsController.START_BLINK_ANIMATION_TIME)
                {
                    indicatorsController.StartHideAnimation(IndicatorsController.IndicatorType.Zoom);
                }

                if (cameraFollowTimer >= skillsModel.getZoomDuration())
                {
                    cameraController.ZoomEnabled = false;
                    square.endCloud();
                    indicatorsController.HideIndicator(IndicatorsController.IndicatorType.Zoom);
                }
            }
        }

        private void updateRunTimer()
        {
            if (isPlaying())
            {
                runTimer += Time.deltaTime;
            }
        }

        public float getRunTimer()
        {
            return runTimer;
        }

        public string getRunTimerText()
        {
            return GameModel.formatTimer(getRunTimer());
        }

        private void updateCurrentPalete()
        {
            float colorChangeDuration = 1.5f;
            if (colorTimer < colorChangeDuration)
            {
                colorTimer += Time.deltaTime;
                float percent = colorTimer / colorChangeDuration;
                currentPalette.foreground =
                    Color32.Lerp(lastColorPalette.foreground, targetColorPalette.foreground, percent);
                currentPalette.foregroundShadow = Color32.Lerp(lastColorPalette.foregroundShadow,
                    targetColorPalette.foregroundShadow, percent);
                currentPalette.background =
                    Color32.Lerp(lastColorPalette.background, targetColorPalette.background, percent);
                currentPalette.backgroundObjects = Color32.Lerp(lastColorPalette.backgroundObjects,
                    targetColorPalette.backgroundObjects, percent);
                currentPalette.foregroundAccent = Color32.Lerp(lastColorPalette.foregroundAccent,
                    targetColorPalette.foregroundAccent, percent);
                currentPalette.foregroundDetails = Color32.Lerp(lastColorPalette.foregroundDetails,
                    targetColorPalette.foregroundDetails, percent);
                updateMaterialsColors();
            }
        }

        private void updateMaterialsColors()
        {
            foregroundMaterial.color = currentPalette.foreground;
            backgroundMaterial.color = currentPalette.background;
            maskedForegroundMaterial.color = currentPalette.foreground;
            foregroundShadowMaterial.color = currentPalette.foregroundShadow;
            foregroundAccentMaterial.color = currentPalette.foregroundAccent;
            foregroundDetailsMaterial.color = currentPalette.foregroundDetails;
            int redDiff = currentPalette.background.r - currentPalette.backgroundObjects.r;
            int greenDiff = currentPalette.background.g - currentPalette.backgroundObjects.g;
            int blueDiff = currentPalette.background.b - currentPalette.backgroundObjects.b;
            backgroundObjectsMaterial1.color = currentPalette.backgroundObjects;
            backgroundObjectsMaterial2.color = new Color32(
                (byte)(currentPalette.backgroundObjects.r + redDiff * 0.33f),
                (byte)(currentPalette.backgroundObjects.g + greenDiff * 0.33f),
                (byte)(currentPalette.backgroundObjects.b + blueDiff * 0.33f),
                (byte)(currentPalette.backgroundObjects.a));
            backgroundObjectsMaterial3.color = new Color32(
                (byte)(currentPalette.backgroundObjects.r + redDiff * 0.66f),
                (byte)(currentPalette.backgroundObjects.g + greenDiff * 0.66f),
                (byte)(currentPalette.backgroundObjects.b + blueDiff * 0.66f),
                (byte)(currentPalette.backgroundObjects.a));
            // Must run after the shared materials are written: the mesh tints are derived from
            // those colours, so re-applying them earlier would shade against the previous frame.
            updateTintedMeshRenderers();
        }

        private void updateInstructionsColor()
        {
            Color instructionColor = currentPalette.foregroundAccent;

            if (instructionsGameObject != null && instructionsGameObject.activeInHierarchy)
            {
                SpriteRenderer[] images = instructionsGameObject.GetComponentsInChildren<SpriteRenderer>(true);
                if (images != null && images.Length > 0)
                {
                    foreach (SpriteRenderer img in images)
                    {
                        if (img != null)
                        {
                            img.color = instructionColor;
                        }
                    }
                }

                TextMesh[] texts = instructionsGameObject.GetComponentsInChildren<TextMesh>(true);
                foreach (TextMesh t in texts)
                {
                    if (t != null && t.gameObject.activeInHierarchy)
                    {
                        t.color = instructionColor;
                        break;
                    }
                }
            }
        }

        public void moveLeft()
        {
            if (!InputController.i.isInputReceiver) return;

            TutorialManager.i.StopTutorialLoop();
            if (square.canMove())
            {
                TutorialManager.i.ShowNextTutorialManually();
                square.moveLeft();
                i.stopTutorial();
                if ((currentLine + 1) % 2 == 0)
                {
                    currentX--;
                }

                nextLine();
                updateSafePosition();

                CurrentPlayerState = PlayerState.Moving;
            }
            else if (!InputController.i.isBufferFull() && gameStarted)
            {
                InputController.i.addToBuffer(0);
            }
        }

        public void moveRight()
        {
            if (!InputController.i.isInputReceiver) return;

            TutorialManager.i.StopTutorialLoop();
            if (square.canMove())
            {
                square.moveRight();
                TutorialManager.i.ShowNextTutorialManually();
                if ((currentLine + 1) % 2 != 0)
                {
                    currentX++;
                }

                nextLine();
                updateSafePosition();
                i.stopTutorial();

                CurrentPlayerState = PlayerState.Moving;
            }
            else if (!InputController.i.isBufferFull() && gameStarted)
            {
                InputController.i.addToBuffer(1);
            }
        }

        public void moveLeftJoystick()
        {
            TutorialManager.i.StopTutorialLoop();
            if (square.canMove())
            {
                TutorialManager.i.ShowNextTutorialManually();
                square.moveLeft();
                i.stopTutorial();
                if ((currentLine + 1) % 2 == 0)
                {
                    currentX--;
                }

                nextLine();
                updateSafePosition();

                CurrentPlayerState = PlayerState.Moving;
            }
        }

        public void moveRightJoystick()
        {
            TutorialManager.i.StopTutorialLoop();
            if (square.canMove())
            {
                square.moveRight();
                TutorialManager.i.ShowNextTutorialManually();
                if ((currentLine + 1) % 2 != 0)
                {
                    currentX++;
                }

                nextLine();
                updateSafePosition();
                i.stopTutorial();

                CurrentPlayerState = PlayerState.Moving;
            }
        }

        public void nextLine()
        {
            if (currentLine > -1)
            {
                onFirstLine();
            }

            currentLine++;
            int lineLevelIndex = getLineLevelNumber(currentLine);
            bool isNewLevel = lineLevelIndex > currentLevelIndex;
            if (isNewLevel)
            {
                startLevel(lineLevelIndex);
            }

            nextLineColors(isNewLevel);
            if (currentLine > 0)
            {
                addNewLine(currentLine + linesAhead);
            }

            checkGameOver();
            if (!isGameOver())
            {
                if (isScoreLine(currentLine))
                {
                    increaseScore();
                }

                if (isCheckpointLine(currentLine))
                {
                    square.playScoreSound();
                }

                if (isMainCheckpointLine(currentLine))
                {
                    square.playMainCheckpointSound();
                }

                if (currentLine > 0)
                {
                }
            }
        }

        private void onFirstLine()
        {
            if (!gameStarted)
            {
                menuController.gameObject.SetActive(false);
                gameStarted = true;
                gameStartedFirstTime = true;
            }
        }

        private void nextLineColors(bool isNewLevel)
        {
            currentColorLine++;
            if (isNewLevel || currentColorLine >= currentLevel.colorChangeFrequency)
            {
                currentColorLine = 0;
                lastColorPalette = targetColorPalette;
                // A new level swaps to a different colour set, so the previous index means nothing
                // there and any palette is a fresh one. Within a set, avoid repeating the palette
                // we are already showing, otherwise the cross-fade would be invisible.
                currentPaletteIndex = PickRandomPaletteIndex(currentLevel.colorSetIndex,
                    isNewLevel ? -1 : currentPaletteIndex);
                targetColorPalette = colorSets[currentLevel.colorSetIndex].colors[currentPaletteIndex];
                colorTimer = 0;
            }
        }

        // How far apart in perceived brightness (0-1) the background has to be from the tiles and
        // obstacles drawn on top of it. Below this the two read as the same colour and the player
        // cannot see what they are jumping onto. Exposed because it is a judgement call about the
        // authored art: measured against the shipped palettes, 0.2 rejects 57 of 110 and leaves
        // levels 6, 9 and 10 with no usable palette at all, while 0.15 rejects 48 and leaves only
        // level 9 stranded. Raising it past 0.2 throws away whole colour sets faster than it
        // improves readability.
        [Header("Colours")] public float minPaletteContrast = 0.15f;

        // Everything in the foreground shares Foreground.mat, so without these two the platforms,
        // the hazards riding on them and the hazards drifting past them all arrive in one flat
        // colour. Both are multiplied into the renderer rather than written to the material, which
        // keeps them per-instance and leaves them following the palette cross-fade instead of
        // pinning objects to a fixed colour some palettes would clash with. A multiply can only
        // darken, so both work by pulling shades out of the palette colour rather than replacing it.

        // Applied to everything that moves under its own power, so a hazard drifting into the
        // player's path never reads as another static platform.
        public Color movingObstacleTint = new Color(1f, 0.62f, 0.55f, 1f);

        // How far individual platforms may drift from the palette colour, as a fraction. Each one
        // is shaded by a fixed amount derived from its position, so neighbouring platforms differ
        // from each other without any single one straying far enough to lose contrast against the
        // background the palette filter above already guarantees.
        [Range(0f, 0.6f)] public float platformShadeVariation = 0.22f;

        // The side walls are scenery, not something the player lands on, so they sit further back
        // than the platforms do. Cooler and darker rather than warmer, to push them away from the
        // movingObstacleTint above -- the two must not converge or a wall segment starts reading
        // like an approaching hazard.
        public Color sideWallTint = new Color(0.7f, 0.76f, 0.85f, 1f);

        // Drawn from AutoRandom so the colour progression belongs to the run's seed: the same seed
        // replays the same colours, and a seeded (tournament) run shows every player the same
        // palette at the same line. Exactly one value is consumed from the stream no matter how
        // many palettes are rejected below, so the draw count stays independent of the colour data.
        private int PickRandomPaletteIndex(int colorSetIndex, int excludedIndex)
        {
            ColorPalette[] palettes = colorSets[colorSetIndex].colors;
            if (palettes.Length <= 1)
            {
                return 0;
            }

            List<int> candidates = new List<int>();
            int mostReadable = -1;
            for (int i = 0; i < palettes.Length; i++)
            {
                if (i == excludedIndex)
                {
                    continue;
                }

                if (getPaletteContrast(palettes[i]) >= minPaletteContrast)
                {
                    candidates.Add(i);
                }

                if (mostReadable < 0 || getPaletteContrast(palettes[i]) > getPaletteContrast(palettes[mostReadable]))
                {
                    mostReadable = i;
                }
            }

            // Some authored sets have no palette that clears the threshold. Falling back to the
            // clearest one there beats picking blind, and never returns the excluded index unless
            // it is the only palette left.
            if (candidates.Count == 0)
            {
                return mostReadable < 0 ? 0 : mostReadable;
            }

            // AutoRandom.Range remaps through a float lerp, so the upper bound can land exactly on
            // Count; clamp rather than trust it to be exclusive.
            int picked = Mathf.Clamp(AutoRandom.Range(0, candidates.Count), 0, candidates.Count - 1);
            // TEMPORARY: remove once the colour randomization is confirmed working.
            Debug.Log($"[palette] set={colorSetIndex} level={currentLevelIndex} " +
                      $"candidates=[{string.Join(",", candidates)}] excluded={excludedIndex} " +
                      $"-> index={candidates[picked]} platform={(Color)palettes[candidates[picked]].foreground} " +
                      $"seed={AutoRandom.initialSeed}");
            return candidates[picked];
        }

        // Platforms and obstacles both render in foreground -- Spikes, Floater, CrusherBlock and
        // Volcano all tint their particles with it -- while foregroundAccent carries their detail
        // work. Both have to stay clear of the flat background AND of backgroundObjects, the
        // decorative tiles drifting behind the level: a palette can sit well against the background
        // and still lose the platforms against those tiles. updateMaterialsColors() derives the
        // other two background tile shades by interpolating between background and
        // backgroundObjects, so guarding both ends covers everything in between.
        // Weighted for how the eye actually perceives brightness rather than a flat RGB distance,
        // which would call yellow and blue similar.
        private float getPaletteContrast(ColorPalette palette)
        {
            float foreground = getPerceivedBrightness(palette.foreground);
            float accent = getPerceivedBrightness(palette.foregroundAccent);
            float background = getPerceivedBrightness(palette.background);
            float backgroundObjects = getPerceivedBrightness(palette.backgroundObjects);
            return Mathf.Min(
                Mathf.Min(Mathf.Abs(background - foreground), Mathf.Abs(background - accent)),
                Mathf.Min(Mathf.Abs(backgroundObjects - foreground), Mathf.Abs(backgroundObjects - accent)));
        }

        private float getPerceivedBrightness(Color32 color)
        {
            return (0.299f * color.r + 0.587f * color.g + 0.114f * color.b) / 255f;
        }

        // A MeshRenderer has no per-instance colour the way a SpriteRenderer does, so the only way
        // to shade one without cloning its material is a property block -- and a property block
        // overrides the shared material outright, which would freeze the renderer at whatever
        // colour the palette happened to be on when it spawned. Keeping the renderer and its tint
        // here lets updateMaterialsColors() re-apply the block every time the palette moves, so
        // these follow the cross-fade exactly like the sprites do.
        private class TintedMeshRenderer
        {
            public Renderer renderer;
            public Material baseMaterial;
            public Color tint;
        }

        private readonly List<TintedMeshRenderer> tintedMeshRenderers = new List<TintedMeshRenderer>();
        private MaterialPropertyBlock tintPropertyBlock;

        // Only the renderers the palette actually drives are tinted. The prefabs also carry shadow
        // and detail sprites on their own materials, and shading those alongside the body would
        // just muddy the silhouette.
        private void tintForegroundRenderers(GameObject target, Color tint)
        {
            // Inactive renderers included: several obstacle prefabs keep their destroyed or opened
            // halves disabled until they explode, and those have to match when they appear.
            // Renderer rather than SpriteRenderer because the borders are built entirely from
            // MeshRenderers and the crusher blocks mix both, so looking only for sprites silently
            // skipped them.
            foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>(true))
            {
                Material material = renderer.sharedMaterial;
                if (material != foregroundMaterial && material != maskedForegroundMaterial &&
                    material != foregroundAccentMaterial)
                {
                    continue;
                }

                if (renderer is SpriteRenderer spriteRenderer)
                {
                    // Multiplied into whatever the prefab already carries so per-sprite shading the
                    // artist baked in survives. Sprites/Default multiplies this into _Color, so the
                    // palette keeps driving the base colour underneath.
                    spriteRenderer.color *= tint;
                    continue;
                }

                TintedMeshRenderer tinted = new TintedMeshRenderer
                {
                    renderer = renderer,
                    baseMaterial = material,
                    tint = tint
                };
                tintedMeshRenderers.Add(tinted);
                applyMeshTint(tinted);
            }
        }

        private void applyMeshTint(TintedMeshRenderer tinted)
        {
            if (tintPropertyBlock == null)
            {
                tintPropertyBlock = new MaterialPropertyBlock();
            }

            tinted.renderer.GetPropertyBlock(tintPropertyBlock);
            tintPropertyBlock.SetColor("_Color", tinted.baseMaterial.color * tinted.tint);
            tinted.renderer.SetPropertyBlock(tintPropertyBlock);
        }

        // Called on every palette update. Destroyed renderers are dropped here rather than tracked
        // by the objects themselves -- lines are culled behind the camera constantly, and asking
        // each one to unregister would mean touching every obstacle prefab.
        private void updateTintedMeshRenderers()
        {
            for (int i = tintedMeshRenderers.Count - 1; i >= 0; i--)
            {
                if (tintedMeshRenderers[i].renderer == null)
                {
                    tintedMeshRenderers.RemoveAt(i);
                    continue;
                }

                applyMeshTint(tintedMeshRenderers[i]);
            }
        }

        public void tintMovingObstacle(GameObject obstacle)
        {
            tintForegroundRenderers(obstacle, movingObstacleTint);
        }

        // The walls run the full height of the screen behind everything the player interacts with,
        // so they get one flat shade rather than the per-instance variation the platforms use --
        // varying them segment by segment would band the wall into visible stripes as it scrolls.
        private void tintSideWall(GameObject wall)
        {
            tintForegroundRenderers(wall, sideWallTint);
        }

        // Derived from the platform's own position rather than drawn from AutoRandom, so the shading
        // costs the generator no random values at all: the layout for a given seed is byte for byte
        // what it would be without any of this, and a platform keeps its shade if the line is ever
        // rebuilt. Deliberately not tied to the run seed -- this is texture, not something that
        // should differ between two players racing the same tournament layout.
        private void tintPlatform(GameObject platform, int lineNumber, int brickPosition)
        {
            uint hash = (uint)(lineNumber * 73856093) ^ (uint)(brickPosition * 19349663);
            hash ^= hash << 13;
            hash ^= hash >> 17;
            hash ^= hash << 5;
            float shade = 1f - platformShadeVariation * (hash % 1000) / 999f;
            tintForegroundRenderers(platform, new Color(shade, shade, shade, 1f));
        }

        private void addNewLine(int lineNumber)
        {
            if (lines.Count == lineNumber)
            {
                LineConfig lineConfig;
                if (boostToLine == lineNumber)
                {
                    lineConfig = generateLine(lineNumber, new int[4]
                    {
                        ((destinationPositionX <= -6) ? GameModel.BRICK_NORMAL : GameModel.BRICK_NONE),
                        ((destinationPositionX <= 0 && destinationPositionX >= -3)
                            ? GameModel.BRICK_NORMAL
                            : GameModel.BRICK_NONE),
                        ((destinationPositionX >= 3 && destinationPositionX <= 6)
                            ? GameModel.BRICK_NORMAL
                            : GameModel.BRICK_NONE),
                        ((destinationPositionX >= 9) ? GameModel.BRICK_NORMAL : GameModel.BRICK_NONE)
                    });
                }
                else
                {
                    lineConfig = generateLine(lineNumber, null);
                }

                lines.Add(lineConfig);
                if (clearLinesCounter > 0)
                {
                    clearLinesCounter--;
                }
            }
        }

        private void increaseScore()
        {
            scoreModel.addScore(1);
            diamondsController.ScoreText.text = scoreModel.getScore().ToString();
            if (scoreModel.getScore() % GameModel.TIME_ADD_PER_SCORE == 0)
            {
                pickupTimerAndDestroy();
            }

            if (!square.isBoosting() && currentLine % GameModel.LINES_PER_SCORE == 0)
            {
                square.playScoreSound();
            }

            int magnetScore = Mathf.RoundToInt(GameStats.i.runPickupMagnet * 2f);
            int diamondScore = Mathf.RoundToInt(GameStats.i.runPickupDiamond * 2f);
            int bombScore = Mathf.RoundToInt(GameStats.i.runPickupBomb * 5f);
            int boostScore = 0;
            if (GameStats.i.runUseBoost)
            {
                boostScore = (int)(200 * 2);
            }

            ScoreModel.i.JumpingJoePlayerScore =
                ScoreModel.i.score + magnetScore + diamondScore + bombScore + boostScore;
        }

        private bool isCheckpointLine(int lineNumber)
        {
            return false;
        }

        private bool isScoreLine(int lineNumber)
        {
            return lineNumber > 0 && GameModel.isTournamentGame();
        }

        private bool isMainCheckpointLine(int lineNumber)
        {
            return false;
        }

        private void checkGameOver()
        {
            if (!square.isBoosting())
            {
                int[] line = lines[currentLine].bricks;
                if (currentX < 0 || currentX >= line.Length || line[currentX] == GameModel.BRICK_NONE)
                {
                    fall();
                }
            }
        }

        private bool lineHasNormalBrick(int[] line)
        {
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == GameModel.BRICK_NORMAL)
                {
                    return true;
                }
            }

            return false;
        }

        private int[] getNormalBrickPositions(int[] line)
        {
            List<int> normalBricks = new List<int>();
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == GameModel.BRICK_NORMAL)
                {
                    normalBricks.Add(i);
                }
            }

            return normalBricks.ToArray();
        }

        private int[] getBrickPositions(int[] line)
        {
            List<int> bricks = new List<int>();
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] != GameModel.BRICK_NONE)
                {
                    bricks.Add(i);
                }
            }

            return bricks.ToArray();
        }

        private float getLineStartX(int lineNumber)
        {
            return lineNumber % 2 == 0 ? -6 : -9;
        }

        private Pickups getRandomPickup(int lineNumber)
        {
            int lineLevelNumber = getLineLevelNumber(lineNumber);
            float diamondProbability = skillsModel.getDiamondProbability();
            float zoomProbability = (lineNumber - lastZoomLine >= GameModel.ZOOM_MINIMUM_DISTANCE)
                ? levels[lineLevelNumber].zoomProbability
                : 0;
            float bombProbability = GameModel.isTournamentGame()
                ? skillsModel.getBombProbability()
                : 0;
            float magnetProbability = skillsModel.getMagnetProbability();
            float diamondRushProbability = skillsModel.getDiamondRushProbability();
            float hatProbability = skillsModel.getHelmetProbability();
            Pickups[] pickups =
                { Pickups.diamond, Pickups.zoom, Pickups.bomb, Pickups.magnet, Pickups.diamondRush, Pickups.hat };
            float[] distribution =
            {
                diamondProbability,
                zoomProbability,
                bombProbability,
                magnetProbability,
                diamondRushProbability,
                hatProbability
            };
            float sum = 0;
            float random = AutoRandom.Range(0f, 1f);
            for (int i = 0; i < distribution.Length; i++)
            {
                sum += distribution[i];
                if (distribution[i] > 0 && sum > random)
                {
                    return pickups[i];
                }
            }

            return Pickups.none;
        }

        private Pickups getRandomDiamondPickup()
        {
            return AutoRandom.Range(0f, 1f) <= skillsModel.getDiamondProbability() ? Pickups.diamond : Pickups.none;
        }

        private Pickups tryGeneratePickup(int lineNumber, int brickPosition, bool onlyDiamonds)
        {
            Pickups pickupType;
            if (square.isBoosting())
            {
                pickupType = Pickups.none;
            }
            else if (DiamondRushModel.i.isEffectActive())
            {
                pickupType = Pickups.diamond;
            }
            else if (onlyDiamonds)
            {
                pickupType = getRandomDiamondPickup();
            }
            else
            {
                pickupType = getRandomPickup(lineNumber);
            }

            GameObject pickupPrefab = getPickupPrefab(pickupType, lineNumber);
            if (pickupType == Pickups.diamond)
            {
            }

            if (pickupPrefab != null)
            {
                generatePickup(pickupPrefab, brickPosition, lineNumber);
            }

            return pickupType;
        }

        private bool isObstacle(GameObject obj)
        {
            string[] obstacleNames =
                { "Dragon", "Floater", "Spikes", "Crusher Blocks", "Bat", "Cannon", "Cannonball", "Volcano" };
            foreach (string name in obstacleNames)
            {
                if (obj.name.Contains(name))
                {
                    return true;
                }
            }

            return false;
        }

        private GameObject getPickupPrefab(Pickups type, int lineNumber)
        {
            GameObject pickupPrefab = null;
            switch (type)
            {
                case Pickups.diamond:
                    pickupPrefab = diamondPrefab;
                    int diamondValue = levels[getLineLevelNumber(lineNumber)].diamondValue;
                    pickupPrefab.GetComponentInChildren<SpriteRenderer>().sprite = getDiamondSprite(diamondValue);
                    break;
                case Pickups.zoom:
                    lastZoomLine = lineNumber;
                    pickupPrefab = zoomPrefab;
                    break;
                case Pickups.bomb:
                    pickupPrefab = bombPrefab;
                    break;
                case Pickups.magnet:
                    pickupPrefab = magnetPrefab;
                    break;
                case Pickups.diamondRush:
                    pickupPrefab = diamondRushPrefab;
                    break;
                case Pickups.hat:
                    pickupPrefab = hatPickup;
                    break;
            }

            return pickupPrefab;
        }

        private Sprite getDiamondSprite(int diamondValue)
        {
            return diamondSprites[diamondValue - 1];
        }

        private void generatePickup(GameObject prefab, int brickPosition, int lineNumber)
        {
            Vector3 brickVector = getBrickVector(lineNumber, brickPosition, prefab.transform.position.z);
            ((GameObject)Instantiate(prefab, brickVector, Quaternion.identity)).transform.parent = gameObject.transform;
        }

        private Vector3 getBrickVector(int lineNumber, int brickPosition, float z)
        {
            return new Vector3(getBrickX(lineNumber, brickPosition), getBrickY(lineNumber), z);
        }

        private float getBrickX(int lineNumber, int brickPosition)
        {
            return getLineStartX(lineNumber) + brickPosition * 6;
        }

        private float getBrickY(int lineNumber)
        {
            return lineNumber * 4;
        }

        public ColorPalette getCurrentPalette()
        {
            return currentPalette;
        }

        private void generateStartLines()
        {
            LineConfig startLine = new LineConfig();
            startLine.bricks = new int[4]
            {
                GameModel.BRICK_NONE,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NONE,
                GameModel.BRICK_NONE
            };
            lines.Add(startLine);
            lines.Add(generateLine(1, new int[4]
            {
                GameModel.BRICK_NONE,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NONE
            }));
            lines.Add(generateLine(2, new int[4]
            {
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NORMAL
            }));
            lines.Add(generateLine(3, new int[4]
            {
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NORMAL,
                GameModel.BRICK_NONE
            }));
            lines.Add(generateLine(4, null));
            lines.Add(generateLine(5, null));
            lines.Add(generateLine(6, null));
        }

        private LineConfig generateLine(int lineNumber, int[] line)
        {
            int lineY = lines.Count * 4;
            int lineLevelNumber = getLineLevelNumber(lineNumber);
            LevelConfig lineLevel = levels[lineLevelNumber];
            if (line == null)
            {
                line = buildLine(lineNumber, lineLevelNumber);
            }

            bool evenLine = lineNumber % 2 == 0;
            float startX = evenLine ? -6 : -9;
            int firstBrick = 3;
            int lastBrick = 0;
            GameObject brick;
            for (int x = 0; x < 4; x++)
            {
                if (line[x] == GameModel.BRICK_NORMAL || line[x] == GameModel.BRICK_SPIKE ||
                    line[x] == GameModel.BRICK_MOVING_SPIKE)
                {
                    if (firstBrick > x)
                    {
                        firstBrick = x;
                    }

                    lastBrick = x;
                    GameObject brickPrefab = brickSets[lineLevel.brickSetIndex]
                        .bricks[AutoRandom.Range(0, brickSets[lineLevel.brickSetIndex].bricks.Length)];
                    brick = (GameObject)Instantiate(brickPrefab,
                        new Vector3(startX + x * 6, lineY, brickPrefab.transform.position.z), Quaternion.identity);
                    brick.transform.parent = gameObject.transform;
                    tintPlatform(brick, lineNumber, x);
                }

                if (line[x] == GameModel.BRICK_SPIKE)
                {
                    ((GameObject)Instantiate(spikesPrefab,
                            new Vector3(startX + x * 6, lineY, spikesPrefab.transform.position.z), Quaternion.identity))
                        .transform.parent = gameObject.transform;
                }

                if (line[x] == GameModel.BRICK_MOVING_SPIKE)
                {
                    GameObject movingSpike = (GameObject)Instantiate(movingSpikesPrefab,
                        new Vector3(startX + x * 6, lineY, movingSpikesPrefab.transform.position.z),
                        Quaternion.identity);
                    movingSpike.GetComponent<MovingSpikes>().setLineNumber(lineNumber);
                    movingSpike.transform.parent = gameObject.transform;
                    tintMovingObstacle(movingSpike);
                }
            }

            GameObject border_left = borderSets[lineLevel.borderSetIndex]
                .borders[AutoRandom.Range(0, borderSets[lineLevel.borderSetIndex].borders.Length)];
            GameObject border_right = borderSets[lineLevel.borderSetIndex]
                .borders[AutoRandom.Range(0, borderSets[lineLevel.borderSetIndex].borders.Length)];
            float borderLeftX = Mathf.Max(-23.6f, startX - 20 + firstBrick * 6);
            float borderRightX = Mathf.Min(24.2f, startX + 20 + lastBrick * 6);
            GameObject leftWall = (GameObject)Instantiate(border_left,
                new Vector3(borderLeftX, lineY, border_left.transform.position.z), Quaternion.identity);
            leftWall.transform.parent = gameObject.transform;
            tintSideWall(leftWall);
            GameObject rightWall = (GameObject)Instantiate(border_right,
                new Vector3(borderRightX, lineY, border_right.transform.position.z), Quaternion.identity);
            rightWall.transform.parent = gameObject.transform;
            tintSideWall(rightWall);
            bool isNarrowPassage = firstBrick == lastBrick;
            if (lineNumber > NoOfSafeTilesNumberAtStart)
            {
                if (rollFloaterChance(lineLevelNumber, isNarrowPassage))
                {
                    GameObject prefab = lineLevel.floaterPrefab[AutoRandom.Range(0, lineLevel.floaterPrefab.Length)];
                    float floaterX = AutoRandom.Range(startX + firstBrick * 6 + 1, startX + lastBrick * 6 - 1);
                    GameObject floater = (GameObject)Instantiate(prefab,
                        new Vector3(floaterX, lineY + 1.5f, prefab.transform.position.z), Quaternion.identity);
                    floater.transform.parent = gameObject.transform;
                    tintMovingObstacle(floater);
                }
                else if (lineNumber > 1 && rollBatChance(lineLevelNumber, isNarrowPassage))
                {
                    float x = (startX + firstBrick * 6) + ((startX + lastBrick * 6) - (startX + firstBrick * 6)) / 2;
                    float t = AutoRandom.Range(0, Mathf.PI);
                    for (int i = 0; i < lineLevel.batsCount; i++)
                    {
                        GameObject floater = (GameObject)Instantiate(lineLevel.batPrefab,
                            new Vector3(x, lineY - .5f, lineLevel.batPrefab.transform.position.z), Quaternion.identity);
                        floater.transform.parent = gameObject.transform;
                        Bat bat = floater.GetComponent<Bat>();
                        tintMovingObstacle(floater);
                        bat.setRangeX(((startX + lastBrick * 6f) - (startX + firstBrick * 6f)) / 2f + 2f, t + .3f * i);
                    }
                }
                else if (lineNumber > 1 && rollCrusherBlockChance(lineLevelNumber, isNarrowPassage))
                {
                    GameObject crusherBlock = (GameObject)Instantiate(lineLevel.crusherBlockPrefab,
                        new Vector3(0, lineY + 1f, lineLevel.crusherBlockPrefab.transform.position.z),
                        Quaternion.identity);
                    crusherBlock.transform.parent = gameObject.transform;
                    crusherBlock.GetComponent<CrusherBlock>().setBorders(borderLeftX, borderRightX);
                    tintMovingObstacle(crusherBlock);
                }
                else if (lineNumber > 1 && rollCannonChance(lineLevelNumber, isNarrowPassage))
                {
                    int direction = AutoRandom.Range(0, 2) == 0 ? -1 : 1;
                    float cannonX;
                    if (direction == 1)
                    {
                        cannonX = borderLeftX + 10f;
                    }
                    else
                    {
                        cannonX = borderRightX - 10f;
                    }

                    GameObject cannon = (GameObject)Instantiate(lineLevel.cannonPrefab,
                        new Vector3(cannonX, lineY + 1f, lineLevel.cannonPrefab.transform.position.z),
                        Quaternion.identity);
                    cannon.transform.localScale = new Vector3(direction, 1f, 1f);
                    cannon.transform.parent = gameObject.transform;
                    cannon.GetComponent<Cannon>().setDirection(direction,
                        AutoRandom.Range(lineLevel.cannonSleepMin, lineLevel.cannonSleepMax));
                }
                else if (lineNumber > 1 && rollVolcanoChance(lineLevelNumber, isNarrowPassage))
                {
                    int direction = AutoRandom.Range(0, 2) == 0 ? -1 : 1;
                    float volcanoX;
                    if (direction == 1)
                    {
                        volcanoX = borderLeftX + 11f;
                    }
                    else
                    {
                        volcanoX = borderRightX - 11f;
                    }

                    GameObject volcano = (GameObject)Instantiate(lineLevel.volcanoPrefab,
                        new Vector3(volcanoX, lineY + 0.7f, lineLevel.volcanoPrefab.transform.position.z),
                        Quaternion.identity);
                    volcano.transform.localScale = new Vector3(direction, 1f, 1f);
                    volcano.transform.parent = gameObject.transform;
                    float sleepTime = AutoRandom.Range(lineLevel.volcanoSleepMin, lineLevel.volcanoSleepMax);
                    volcano.GetComponent<Volcano>().setSleepTime(sleepTime);
                }
            }

            if (isScoreLine(lineNumber))
            {
                if (lineNumber % GameModel.LINES_PER_SCORE == 0)
                {
                    float y = lineY + 1.5f;
                    float x = startX + firstBrick * 6;
                    x = x + (startX + lastBrick * 6 - x) / 2;
                    GameObject scoreMarkGameObject = (GameObject)Instantiate(scoreMark,
                        new Vector3(x, y, scoreMark.transform.position.z), Quaternion.identity);
                    scoreMarkGameObject.transform.parent = gameObject.transform;
                    scoreMarkGameObject.GetComponentInChildren<TextMesh>().text = (lineNumber).ToString();
                }

                if (lineNumber == scoreModel.getHighscore())
                {
                    float x = Mathf.Max(startX + firstBrick * 6 - 5);
                    if (x <= startX)
                    {
                        x = startX + 5;
                    }

                    Instantiate(highscoreLine, new Vector3(x, lineY - 0.1f, highscoreLine.transform.position.z),
                        Quaternion.identity);
                }
            }

            LineConfig lineConfig = new LineConfig();
            lineConfig.lineNumber = lineNumber;
            lineConfig.bricks = line;
            lineConfig.pickups = generatePickupsForLine(line, lineNumber);
            return lineConfig;
        }

        private Pickups[] generatePickupsForLine(int[] line, int lineNumber)
        {
            bool pickupGenerated = false;
            int[] bricksPositions = DiamondRushModel.i.isEffectActive()
                ? getBrickPositions(line)
                : getNormalBrickPositions(line);
            GameModel.shuffleArray<int>(bricksPositions);
            Pickups[] pickups = new Pickups[4];
            foreach (int position in bricksPositions)
            {
                pickups[position] = tryGeneratePickup(lineNumber, position, pickupGenerated);
                if (pickups[position] == Pickups.bomb)
                {
                    if (currentLevelIndex < 4)
                    {
                        pickups[position] = Pickups.none;
                    }
                    else
                    {
                        pickupGenerated = true;
                    }
                }

                if (!pickupGenerated && pickups[position] != Pickups.none && pickups[position] != Pickups.diamond)
                {
                    pickupGenerated = true;
                }
            }

            return pickups;
        }

        private bool CheckSurroundingObstacles(int[] line, int position)
        {
            int left = position - 1;
            int right = position + 1;
            bool hasLeftObstacle = (left >= 0) && (line[left] == GameModel.BRICK_NORMAL ||
                                                   line[left] == GameModel.BRICK_SPIKE ||
                                                   line[left] == GameModel.BRICK_MOVING_SPIKE);
            bool hasRightObstacle = (right < line.Length) && (line[right] == GameModel.BRICK_NORMAL ||
                                                              line[right] == GameModel.BRICK_SPIKE ||
                                                              line[right] == GameModel.BRICK_MOVING_SPIKE);
            return hasLeftObstacle && hasRightObstacle;
        }

        private int getLineLevelNumber(int lineNumber)
        {
            if (GameModel.isTournamentGame())
            {
                // Floored here as well, so a value persisted by an older build (which rotated
                // from 0) cannot open a run on the easy ramp.
                return Mathf.Clamp(randomInt, MIN_START_LEVEL_INDEX, levels.Length - 1);
            }

            // Walk forward from this run's drawn difficulty rather than 0, consuming the durations
            // of the entries actually being played, so a run opens at the level it drew and still
            // ramps from there. Falls back to startLevelIndex if the draw has not run yet.
            int openingLevel = runStartLevelIndex < 0 ? startLevelIndex : runStartLevelIndex;
            int level = Mathf.Clamp(openingLevel, MIN_START_LEVEL_INDEX, levels.Length - 1);
            int levelEndLineNumber = 0;
            do
            {
                levelEndLineNumber += levels[level].duration;
                level++;
            } while (levelEndLineNumber <= lineNumber && level < levels.Length);

            return level - 1;
        }

        private int[] buildLine(int lineNumber, int lineLevelNumber)
        {
            if (lineNumber < NoOfSafeTilesNumberAtStart)
            {
                int[] safeLine = new int[4]
                {
                    GameModel.BRICK_NORMAL, GameModel.BRICK_NORMAL,
                    GameModel.BRICK_NORMAL, GameModel.BRICK_NORMAL
                };
                return safeLine;
            }

            bool evenLine = lineNumber % 2 == 0;
            int[] lastLine = lines[lineNumber - 1].bricks;
            int[] line = new int[4]
                { GameModel.BRICK_NONE, GameModel.BRICK_NONE, GameModel.BRICK_NONE, GameModel.BRICK_NONE };
            for (int x = 0; x < 4; x++)
            {
                if (lastLine[x] == GameModel.BRICK_NORMAL || lastLine[x] == GameModel.BRICK_MOVING_SPIKE)
                {
                    if (evenLine)
                    {
                        if (x > 1 && rollSpikeChance(lineLevelNumber))
                        {
                            line[x - 1] = GameModel.BRICK_SPIKE;
                        }

                        if (x < 3 && rollSpikeChance(lineLevelNumber))
                        {
                            line[x] = GameModel.BRICK_SPIKE;
                        }
                    }
                    else
                    {
                        if (rollSpikeChance(lineLevelNumber))
                        {
                            line[x] = GameModel.BRICK_SPIKE;
                        }

                        if (x < 3 && rollSpikeChance(lineLevelNumber))
                        {
                            line[x + 1] = GameModel.BRICK_SPIKE;
                        }
                    }
                }
            }

            for (int x = 0; x < 4; x++)
            {
                if (lastLine[x] == GameModel.BRICK_NORMAL || lastLine[x] == GameModel.BRICK_MOVING_SPIKE)
                {
                    bool fork = AutoRandom.Range(0f, 1f) < GameModel.FORK_CHANCE;
                    if (fork)
                    {
                        if (evenLine)
                        {
                            if (x > 1)
                            {
                                line[x - 1] = GameModel.BRICK_NORMAL;
                            }

                            if (x < 3)
                            {
                                line[x] = GameModel.BRICK_NORMAL;
                            }
                        }
                        else
                        {
                            line[x] = GameModel.BRICK_NORMAL;
                            if (x < 3)
                            {
                                line[x + 1] = GameModel.BRICK_NORMAL;
                            }
                        }
                    }
                    else
                    {
                        if (evenLine)
                        {
                            int newX = Mathf.Clamp(AutoRandom.Range(x - 1, x + 1), 0, 2);
                            line[newX] = GameModel.BRICK_NORMAL;
                        }
                        else
                        {
                            int newX = Mathf.Clamp(AutoRandom.Range(x, x + 2), 0, 2);
                            line[newX] = GameModel.BRICK_NORMAL;
                        }
                    }
                }
            }

            if (clearLinesCounter == 0 && !square.isBoosting() && levels[lineLevelNumber].movingSpikesProbability > 0)
            {
                for (int x = 0; x < 4; x++)
                {
                    if (line[x] == GameModel.BRICK_NORMAL &&
                        AutoRandom.Range(0f, 1f) < levels[lineLevelNumber].movingSpikesProbability)
                    {
                        line[x] = GameModel.BRICK_MOVING_SPIKE;
                    }
                }
            }

            return line;
        }

        private bool rollSpikeChance(int lineLevelNumber)
        {
            return clearLinesCounter == 0 && !square.isBoosting() && levels[lineLevelNumber].spikesProbability > 0
                   && AutoRandom.Range(0f, 1f) <= levels[lineLevelNumber].spikesProbability;
        }

        private bool rollFloaterChance(int lineLevelNumber, bool isNarrowPassage)
        {
            bool result = clearLinesCounter == 0
                          && !square.isBoosting()
                          && (!isNarrowPassage || !lastLineNarrow)
                          && levels[lineLevelNumber].floaterPrefab.Length > 0
                          && AutoRandom.Range(0f, 1f) <= levels[lineLevelNumber].floaterProbability;
            if (result && isNarrowPassage)
            {
                lastLineNarrow = true;
            }
            else
            {
                lastLineNarrow = false;
            }

            return result;
        }

        private bool rollBatChance(int lineLevelNumber, bool isNarrowPassage)
        {
            bool result = clearLinesCounter == 0
                          && !square.isBoosting()
                          && (!isNarrowPassage)
                          && levels[lineLevelNumber].batPrefab != null
                          && AutoRandom.Range(0f, 1f) <= levels[lineLevelNumber].batProbability;
            lastLineNarrow = false;
            return result;
        }

        private bool rollCrusherBlockChance(int lineLevelNumber, bool isNarrowPassage)
        {
            bool result = clearLinesCounter == 0
                          && !square.isBoosting()
                          && (!isNarrowPassage || !lastLineNarrow)
                          && levels[lineLevelNumber].crusherBlockPrefab != null
                          && AutoRandom.Range(0f, 1f) <= levels[lineLevelNumber].crusherBlockProbability;
            if (result && isNarrowPassage)
            {
                lastLineNarrow = true;
            }
            else
            {
                lastLineNarrow = false;
            }

            return result;
        }

        private bool rollCannonChance(int lineLevelNumber, bool isNarrowPassage)
        {
            bool result = clearLinesCounter == 0
                          && !square.isBoosting()
                          && (!isNarrowPassage || !lastLineNarrow)
                          && levels[lineLevelNumber].cannonPrefab != null
                          && AutoRandom.Range(0f, 1f) <= levels[lineLevelNumber].cannonProbability;
            if (result && isNarrowPassage)
            {
                lastLineNarrow = true;
            }
            else
            {
                lastLineNarrow = false;
            }

            return result;
        }

        private bool rollVolcanoChance(int lineLevelNumber, bool isNarrowPassage)
        {
            bool result = clearLinesCounter == 0
                          && !square.isBoosting()
                          && (!isNarrowPassage || !lastLineNarrow)
                          && levels[lineLevelNumber].volcanoPrefab != null
                          && AutoRandom.Range(0f, 1f) <= levels[lineLevelNumber].volcanoProbability;
            if (result && isNarrowPassage)
            {
                lastLineNarrow = true;
            }
            else
            {
                lastLineNarrow = false;
            }

            return result;
        }

        private bool canCreateSpike(int x, bool evenLine)
        {
            return evenLine ? x > 1 && x < 3 : x < 4;
        }

        public bool isZoomEnabled()
        {
            return cameraController.ZoomEnabled;
        }

        public void pickupEye(GameObject eye)
        {
            cameraController.ZoomEnabled = true;
            cameraFollowTimer = 0;
            eye.GetComponent<Animation>().Play("cloud-away");
            eye.GetComponent<BoxCollider2D>().enabled = false;
            GameStats.i.runPickupZoom++;
            indicatorsController.ShowIndicator(IndicatorsController.IndicatorType.Zoom);
        }

        public void pickupDiamondAndDestroy(GameObject diamond)
        {
            int diamondsReward = currentLevel.diamondValue;
            showDiamondFloatingText("+" + diamondsReward, diamond.transform.position);
            Destroy(diamond.transform.parent.gameObject);
            diamondsModel.addDiamonds(diamondsReward);
            GameStats.i.runPickupDiamond += diamondsReward;
            if (MagnetModel.i.isActive() == true)
            {
                collectDiamondUsingMagnet++;
            }
        }

        public void pickupTimerAndDestroy()
        {
            showTimeFloatingText("+" + GameModel.TIME_ADDED_VALUE + " Sec", square.transform.position);
        }

        public void deathAndDestroy()
        {
            showDeathFloatingText("-5", square.transform.position);
        }

        private void showTimeFloatingText(string text, Vector3 position)
        {
            GameObject floatingText = (GameObject)Instantiate(timeFloatingTextPrefab, position, Quaternion.identity);
            floatingText.GetComponentInChildren<TextMesh>().text = text;
            floatingText.transform.parent = gameObject.transform;
            Destroy(floatingText, 2);
        }

        private void showDiamondFloatingText(string text, Vector3 position)
        {
            GameObject floatingText = (GameObject)Instantiate(diamondFloatingTextPrefab, position, Quaternion.identity);
            floatingText.GetComponentInChildren<TextMesh>().text = text;
            floatingText.transform.parent = gameObject.transform;
            Destroy(floatingText, 2);
        }

        private void showDeathFloatingText(string text, Vector3 position)
        {
            GameObject floatingText = (GameObject)Instantiate(deathFloatingTextPrefab, position, Quaternion.identity);
            floatingText.GetComponentInChildren<TextMesh>().text = text;
            floatingText.transform.parent = gameObject.transform;
            Destroy(floatingText, 2);
        }

        public void pickupHat(GameObject hat)
        {
            hat.GetComponent<Animation>().Play();
            AudioManager.i.PlayOneShot("woosh");
            hat.GetComponent<BoxCollider2D>().enabled = false;
            SkillsModel.shieldDurability =
                Math.Min(skillsModel.getShieldDurability() + 1, (SkillsModel.shieldDurability + 1));
            if (square.isWearingShield() == false)
            {
                square.wearShield(helmetPrefab, shieldVisualModel.getCurrentItem());
            }

            helmetsCounter.updateHudView();
        }

        public void pickupBomb(GameObject bomb)
        {
            GameStats.i.runPickupBomb++;
            Hand.i.takeItem(Hand.Items.Bomb);
            bomb.GetComponent<Animation>().Play();
            AudioManager.i.PlayOneShot("woosh");
        }

        public void useBomb()
        {
            GameStats.i.runUseBomb++;
            flashBang.flash();
            square.playBombSound();
            Vector3 explosionPosition = squareGameObject.transform.position;
            explosionPosition.y += 0.5f;
            explosionPosition.z = -9f;
            showBombExplosion(explosionPosition);
            destroyAllObstacles();
            clearLinesCounter = skillsModel.getBombRange() - linesAhead;
            useBombCountInSingleGame++;
        }

        public void useMagnet()
        {
            useMagnetInSingleGame++;
        }

        public void explodeSquare()
        {
            StartCoroutine(explodeSquareCoroutine());
        }

        public IEnumerator explodeSquareCoroutine()
        {
            yield return 0;
            GameObject squareSprite = squareGameObject.transform.GetChild(0).gameObject;
            squareSprite.GetComponent<SquareSprite>().TrailController.endEmiting();
            showExplosion(squareSprite.transform.position);
            squareSprite.GetComponentInChildren<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0f);
            square.hideShield();
            square.playExplodeSound();
            gameOver();
        }

        private void showExplosion(Vector3 position)
        {
            GameObject explosion = Instantiate(explosionParticlesPrefab, position, Quaternion.identity);
            explosion.transform.parent = gameObject.transform;
            Destroy(explosion, 1);
        }

        private void showBombExplosion(Vector3 position)
        {
            Instantiate(bombExplosionPrefab, position, Quaternion.identity);
        }

        public void gameOver()
        {
            CurrentPlayerState = PlayerState.Waiting;

            if (!isGameOver())
            {
                boostButton.hide();
                InputController.i.isInputReceiver = false;
                gameOverState = true;
                cameraController.ZoomEnabled = false;
                indicatorsController.HideIndicator(IndicatorsController.IndicatorType.Zoom);
                cameraController.target = null;
                AudioManager.i.PauseMusic();
                muteInGameSound = true;
                if (GameModel.gameMode == GameModel.GameMode.Tournament)
                {
                    if (Timer.instance.timeRemaining <= 0)
                        return;
                    Timer.instance.numberofDeaths++;
                    scoreModel.MinusScore(5);
                    if (square.squareSprite.isWearingHelmet())
                        square.squareSprite.destroyHelmet();
                    deathAndDestroy();
                    Invoke("continueGame", 1f);
                    int magnetScore = Mathf.RoundToInt(GameStats.i.runPickupMagnet * 2f);
                    int diamondScore = Mathf.RoundToInt(GameStats.i.runPickupDiamond * 2f);
                    int bombScore = Mathf.RoundToInt(GameStats.i.runPickupBomb * 5f);
                    int boostScore = 0;
                    if (GameStats.i.runUseBoost)
                    {
                        boostScore = (int)(200 * 2);
                    }

                    int deathScore = 0;
                    if (Timer.instance != null)
                    {
                        deathScore = Mathf.RoundToInt(Timer.instance.numberofDeaths * -5f);
                    }

                    ScoreModel.i.JumpingJoePlayerScore = ScoreModel.i.score + magnetScore + diamondScore + bombScore +
                                                         deathScore + boostScore;
                }
            }
        }

        public void restartGame(GameModel.GameMode gameMode)
        {
            GameModel.gameMode = gameMode;
            StartCoroutine(fadeOutAndRestartScene());
        }

        private IEnumerator fadeOutAndRestartScene()
        {
            float fadeTime = GetComponent<Fading>().BeginFade(1, 3f);
            yield return new WaitForSeconds(1 / fadeTime);
            SceneManager.LoadScene("GameScene_JumpingJoe");
        }

        public void startGame(GameModel.GameMode gameMode)
        {
            GameModel.gameMode = gameMode;
            diamondsController.showScoreCounter();
            generateStartLines();
            cameraController.setTarget(squareGameObject.transform, true);
            menuController.hideMainMenu();
            muteInGameSound = false;
            StartCoroutine(waitAndGiveInput(0.5F));
            gameOverController.setGameStarted();
            square.setSquarePrefab(charactersModel.getCurrentItem().getId(), true);
            skillsModel.setupParameters();
            helmetsCounter.updateHudView();

            if (_sdk.IsArcade)
            {
                PlayerInactivityDetector.instance.StopInactivityTracking();
            }

            if (SkillsModel.shieldDurability > 0)
            {
                wearShield();
            }

            square.setTrailPrefab(trailsModel.getCurrentItem().getPrefab());
            if (skillsModel.getBoostDistance() > 0)
            {
                boostButton.run();
            }

            Hand.i.initBackpack();
            nextLine();
            AudioManager.i.PlayMusicWithDelay(gameMode, 0.1f);

            if (_sdk.IsArcade)
            {
                Invoke(nameof(ShowKioskControlMethod), 1f);
            }
            else
            {
                if (!i.isGamePaused())
                    Select_control_Method.SetActive(true);
            }
        }

        private void ShowKioskControlMethod()
        {
            if (!_sdk.IsArcade) return;
            if (KioskInstructionsGameObject == null) return;
            ImageSlideAnimator.OnGameResumed += ImageSlideAnimator_OnGameResumed;
            KioskInstructionsGameObject.SetActive(true);
        }

        private void OnDisable()
        {
            if (_sdk.IsArcade)
            {
                ImageSlideAnimator.OnGameResumed -= ImageSlideAnimator_OnGameResumed;
            }
        }

        private void ImageSlideAnimator_OnGameResumed()
        {
            showJoystickInstructions();
            updateInstructionsColor();
        }

        public void showJoystickInstructions()
        {
            tapInstructionsGameObject.SetActive(InputController.i.isTapMode());
            swipeInstructionsGameObject.SetActive(InputController.i.isSwipeMode());
            joystickInstructionsGameObject.SetActive(InputController.i.isJoystickMode());
        }

        public void updateControlInstructions()
        {
            if (tapInstructionsGameObject == null || swipeInstructionsGameObject == null ||
                joystickInstructionsGameObject == null) return;

            tapInstructionsGameObject.SetActive(InputController.i.isTapMode());
            swipeInstructionsGameObject.SetActive(InputController.i.isSwipeMode());
            joystickInstructionsGameObject.SetActive(InputController.i.isJoystickMode());
            updateInstructionsColor();
        }

        private IEnumerator waitAndGiveInput(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            InputController.i.isInputReceiver = true;
            menuController.gameObject.SetActive(false);
        }

        public void continueGameForVideo()
        {
        }

        public void continueGame()
        {
            muteInGameSound = false;
            diamondsController.ScoreText.text = scoreModel.getScore().ToString();
            StartCoroutine(waitAndContinueGame(0.5f));
        }

        private IEnumerator waitAndContinueGame(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            if (isGameOver())
            {
                destroyNearbyObstacles(square.getLastPosition(), 2f);
                gameOverState = false;
                InputController.i.isInputReceiver = true;
                cameraController.setTarget(squareGameObject.transform, true);
                currentX = lastX;
                currentColorLine = lastColorLine;
                currentLine = lastLineNumber;
                square.reanimate();
                if (SkillsModel.shieldDurability > 0)
                {
                    wearShield();
                }

                AudioManager.i.StopAllSounds();
                AudioManager.i.UnPauseMusic();
            }
        }

        public bool canContinueForDiamonds()
        {
            return diamondsModel.haveDiamonds(getContinueCost());
        }

        public void continueGameForDiamonds()
        {
            if (canContinueForDiamonds())
            {
                int cost = getContinueCost();
                diamondsModel.removeDiamonds(cost);
                continueGame();
            }
        }

        private void destroyAllObstacles()
        {
            destroyAll("Dragon");
            destroyAll("Floater");
            destroyAll("Spikes");
            destroyAll("Crusher Block");
            destroyAll("Bat");
            destroyAll("Cannon");
            destroyAll("Cannonball");
            destroyAll("Volcano");
        }

        private void destroyAll(string nameSubstring)
        {
            GameObject[] allToDestroy = FindObjectsOfType<GameObject>();
            foreach (GameObject toDestroy in allToDestroy)
            {
                if (toDestroy != null && toDestroy.name.Contains(nameSubstring))
                {
                    destroyObstacle(toDestroy);
                }
            }
        }

        private void destroyNearbyObstacles(Vector3 position, float range)
        {
            destroyNearby("Dragon", position, range);
            destroyNearby("Floater", position, range);
            destroyNearby("Spikes", position, range);
            destroyNearby("Crusher Block", position, range);
            destroyNearby("Bat", position, range);
            destroyNearby("Cannon", position, range);
            destroyNearby("Cannonball", position, range);
            destroyNearby("Volcano", position, range);
        }

        private void destroyNearby(string nameSubstring, Vector3 position, float range)
        {
            GameObject[] allToDestroy = FindObjectsOfType<GameObject>();
            foreach (GameObject toDestroy in allToDestroy)
            {
                if (toDestroy.name.Contains(nameSubstring) &&
                    Mathf.Abs(toDestroy.transform.position.y - position.y) < range)
                {
                    destroyObstacle(toDestroy);
                }
            }
        }

        private void destroyObstacle(GameObject obstacle)
        {
            switch (obstacle.name)
            {
                case string n when n.Contains("Spikes"):
                    Spikes spikes = obstacle.GetComponentInParent<Spikes>();
                    if (spikes == null)
                    {
                        obstacle.GetComponentInParent<MovingSpikes>();
                    }

                    if (spikes != null)
                    {
                        spikes.explode();
                    }

                    break;
                case string n when n.Contains("Floater"):
                    explodeObstacle<Floater>(obstacle);
                    break;
                case string n when n.Contains("Dragon"):
                    explodeObstacle<Dragon>(obstacle);
                    break;
                case string n when n.Contains("Bat"):
                    explodeObstacle<Bat>(obstacle);
                    break;
                case string n when n.Contains("Crusher Block"):
                    explodeObstacle<CrusherBlock>(obstacle);
                    break;
                case string n when n.Contains("Cannon"):
                    explodeObstacle<Cannon>(obstacle);
                    break;
                case string n when n.Contains("Cannonball"):
                    explodeObstacle<CannonBall>(obstacle);
                    break;
                case string n when n.Contains("Volcano"):
                    explodeObstacle<Volcano>(obstacle);
                    break;
                default:
                    Destroy(obstacle.transform);
                    break;
            }
        }

        private void explodeObstacle<T>(GameObject obstacle) where T : Explodable
        {
            T ctrl = obstacle.GetComponentInParent<T>();
            if (ctrl != null)
            {
                ctrl.explode();
            }
        }

        public int getContinueCost()
        {
            return Mathf.RoundToInt(scoreModel.getScore() * GameModel.CONTINUE_COST_MULTIPLIER);
        }

        public bool isGameStarted()
        {
            return gameStarted;
        }

        public void SetGameStarted(bool value)
        {
            gameStarted = value;
        }

        public bool isPlaying()
        {
            return isGameStarted() && !isGameOver() && !isGamePaused();
        }

        public void showPause()
        {
            pauseBtn.interactable = true;
        }

        public LevelConfig getCurrentLevel()
        {
            return currentLevel;
        }

        public bool isGameOver()
        {
            return gameOverState;
        }

        public bool isGamePaused()
        {
            return pauseGameState;
        }

        public bool isInGameSoundMuted()
        {
            return muteInGameSound;
        }

        public void pauseGame()
        {
            Timer.instance.timerIsRunning = false;
            pauseGameState = true;
            AudioManager.i.PauseMusic();
        }

        public void unpauseGame()
        {
            if (isGamePaused())
            {
                AudioManager.i.UnPauseMusic();
                pauseGameState = false;
                if (!isFirstGame)
                {
                    Timer.instance.timerIsRunning = true;
                }
            }
        }

        void Awake()
        {
            if (deletePrefs)
            {
                JsonPrefs.DeleteAll();
            }

            if (!i)
            {
                i = this;
            }

            Screen.sleepTimeout = (int)SleepTimeout.NeverSleep;
            GetComponent<Fading>().BeginFade(-1, 1f);
        }

        public void onDestroyHelmet()
        {
            flashBang.flash();
            helmetsCounter.updateHudView();
        }

        private float destinationPositionX;

        public void startBoost()
        {
            pauseBtn.interactable = false;
            if (currentLine % 2 == 0)
            {
                destinationPositionX = square.transform.position.x;
            }
            else
            {
                if (square.transform.position.x <= 0)
                {
                    destinationPositionX = square.transform.position.x + 3;
                }
                else
                {
                    destinationPositionX = square.transform.position.x - 3;
                    currentX--;
                }
            }

            int boostDistance = skillsModel.getBoostDistance();
            InputController.i.isInputReceiver = false;
            boostToLine = boostDistance;
            square.startBoost(boostDistance, destinationPositionX);
            speedParticles.Play();
            flashBang.flash();
            cameraGameObject.GetComponent<Animation>().Play("boost_camera");
            cameraController.boostOn();
            AudioManager.i.PlaySoundWithDelay("boost", 0.2f, true);
        }

        public void endBoost()
        {
            pauseBtn.interactable = true;
            InputController.i.isInputReceiver = true;
            AudioManager.i.StopSound("boost");
            square.endBoost();
            speedParticles.Stop();
            flashBang.flash();
            cameraGameObject.GetComponent<Animation>().Stop();
            cameraController.boostOff();
            updateSafePosition();
        }

        public void wearShield()
        {
            square.wearShield(helmetPrefab, shieldVisualModel.getCurrentItem());
        }

        public void diamondRushPickedUp()
        {
            indicatorsController.ShowIndicator(IndicatorsController.IndicatorType.GoldRush);
            square.playMainCheckpointSound();
            DiamondRushModel.i.startEffect();
            generateDiamondsOnEveryEmptyBrick();
        }

        private void generateDiamondsOnEveryEmptyBrick()
        {
            for (int lineNumber = currentLine; lineNumber <= currentLine + linesAhead; lineNumber++)
            {
                Pickups[] pickups = lines[lineNumber].pickups;
                for (int brickPosition = 0; brickPosition < 4; brickPosition++)
                {
                    if (isBrick(lineNumber, brickPosition) && pickups[brickPosition] == Pickups.none)
                    {
                        lines[lineNumber].pickups[brickPosition] = tryGeneratePickup(lineNumber, brickPosition, true);
                        showDiamondFloatingText("",
                            getBrickVector(lineNumber, brickPosition, diamondFloatingTextPrefab.transform.position.z));
                    }
                }
            }
        }

        public void showBuyDiamondsPopup(int neededDiamonds, QuickBuy.Reason reason)
        {
            quickBuyGameObject.SetActive(true);
            quickBuyGameObject.GetComponent<QuickBuy>().show(neededDiamonds, reason);
            AudioManager.i.PlayOneShot("woosh");
        }

        public int getCurrentLine()
        {
            return currentLine;
        }

        void OnApplicationQuit()
        {
            currentPalette = colorSets[levels[0].colorSetIndex].colors[0];
            updateMaterialsColors();
        }
    }
}