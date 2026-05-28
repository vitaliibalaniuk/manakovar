using ManagementKovare.Game.Core;
using ManagementKovare.Game.NPC;
using ManagementKovare.Game.Tasks;
using ManagementKovare.Game.Minigames;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace manakovar;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont _defaultFont;
    private bool _awaitingHonestyConfirmation = false;
    private bool _awaitingOrderConfirmation = false;
    private bool _orderCompleted = false;
    private enum GameScreen { Shop, Forge, GuessNumber, Quests, TicTacToe }

    private GameScreen _currentScreen = GameScreen.Shop;

    private Blacksmith _blacksmith;
    private NPCCharacter _npc;
    private int _currentNpcIndex = 0;
    private Rectangle _btnToForge, _btnToShop, _btnToQuests;


    private Rectangle _leftOptionRect;
    private Rectangle _rightOptionRect;
    private bool _showingTwoAnswers = false;
    private bool _wasPlayerKilled = false;
    private Rectangle _deathMessageRect;
    private bool _finalQuestStarted = false;
    private bool _finalQuestCompleted = false;
    private bool _showingVictory = false;
    private bool _secondNpcAppeared = false;
    private bool _thirdNpcAppeared = false;
    private string _victoryText = "Vítězství!";
    private Rectangle _victoryRect;

    private int _wood = 50;
    private int _iron = 0;
    private int _arrows = 0;
    private int _weapons = 0;
    private bool _resourcesDelivered = false;

    private Texture2D _shopBackground, _forgeBackground, _buttonTexture, _dialogBoxTexture;
    private Texture2D[] _npcTextures;
    private Rectangle _toggleScreenButton, _toggleShopButton, _questsButton;
    private bool _wasMousePressedLastFrame = false;

    private Rectangle _craftWeaponButton, _craftArrowButton;
    private Rectangle _dialogBoxRect, _answer2Rect, _farewellButtonRect;

    private string _npcRequestText = "Zdravím tě, kováři! \nDnes nic nekupuji, ale nemáš pro mě nějaký úkol?";
    private bool _dialogActive = true;
    private string _answer2Text = "Zdravím tě, bojovnice! \nPrávě potřebuji suroviny pro svou práci!";
    private bool _npcVisible = true;
    private bool _npcAnswered = false;
    private string _npcFinalText = "Bb paren";
    private string _farewellButtonText = "Šťastnou cestu!";

    private GuessNumberGame _guessNumberGame = new();
    private TicTacToeGame _ticTacToeGame = new();
    private string _guessInput = "";
    private List<Rectangle> _digitButtons = new();
    private Rectangle _okButton, _backButton, _clearButton;
    private List<Rectangle> _ticTacToeButtons = new();
    private Rectangle _ticTacToeBackButton;
    private List<Quest> _quests = new();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        int sw = GraphicsDevice.Viewport.Width;
        int sh = GraphicsDevice.Viewport.Height;

        _craftWeaponButton = new Rectangle(50, 100, 200, 50);
        _craftArrowButton = new Rectangle(50, 160, 200, 50);

        _dialogBoxRect = new Rectangle(20, 20, sw - 180, 80);
        _answer2Rect = new Rectangle(20, sh - 130, sw - 160 - 40, 100);

        _farewellButtonRect = new Rectangle((sw - 200) / 2, sh - 70, 200, 50);
        _backButton = new Rectangle(20, sh - 80, 100, 50);

        _leftOptionRect = new Rectangle(20, sh - 70, 260, 50);
        _rightOptionRect = new Rectangle(300, sh - 70, 260, 50);
        _victoryRect = new Rectangle((sw - 200) / 2, (sh - 50) / 2, 200, 50);


        int btnSize = 60, startX = 300, startY = 200, padding = 10;
        _digitButtons.Clear();
        for (int i = 1; i <= 9; i++)
        {
            int col = (i - 1) % 3;
            int row = (i - 1) / 3;
            _digitButtons.Add(new Rectangle(startX + col * (btnSize + padding), startY + row * (btnSize + padding), btnSize, btnSize));
        }
        _digitButtons.Add(new Rectangle(startX + (btnSize + padding), startY + 3 * (btnSize + padding), btnSize, btnSize));
        _clearButton = new Rectangle(startX, startY + 3 * (btnSize + padding), btnSize, btnSize);
        _okButton = new Rectangle(startX + 2 * (btnSize + padding), startY + 3 * (btnSize + padding), btnSize, btnSize);


        int tttSize = 100, tttStartX = (sw - tttSize * 3) / 2, tttStartY = 150;
        _ticTacToeButtons.Clear();
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                _ticTacToeButtons.Add(new Rectangle(tttStartX + x * tttSize, tttStartY + y * tttSize, tttSize, tttSize));
            }
        }
        _ticTacToeBackButton = new Rectangle(20, sh - 80, 100, 50);

        int navBtnWidth = 120, navBtnHeight = 40;
        int navBtnX = sw - navBtnWidth - 20;
        int navStartY = sh - 3 * (navBtnHeight + 10);

        _btnToForge = new Rectangle(navBtnX, navStartY, navBtnWidth, navBtnHeight);
        _btnToShop = new Rectangle(navBtnX, navStartY + navBtnHeight + 10, navBtnWidth, navBtnHeight);
        _btnToQuests = new Rectangle(navBtnX, navStartY + 2 * (navBtnHeight + 10), navBtnWidth, navBtnHeight);
        _deathMessageRect = new Rectangle(
            (GraphicsDevice.Viewport.Width - 400) / 2,
            (GraphicsDevice.Viewport.Height - 100) / 2, 400, 100);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _defaultFont = Content.Load<SpriteFont>("spritefont1");

        _shopBackground = Content.Load<Texture2D>("background_2");
        _forgeBackground = Content.Load<Texture2D>("background_1");

        _buttonTexture = new Texture2D(GraphicsDevice, 1, 1);
        _buttonTexture.SetData(new[] { Color.DarkSlateGray });

        _dialogBoxTexture = new Texture2D(GraphicsDevice, 1, 1);
        _dialogBoxTexture.SetData(new[] { Color.Black });

        _npcTextures = new Texture2D[4];
        for (int i = 0; i < 4; i++)
            _npcTextures[i] = Content.Load<Texture2D>($"character_{i + 1}");

        _blacksmith = new Blacksmith("Ty");
    }

    protected override void Update(GameTime gameTime)
    {
        var mouse = Mouse.GetState();
        var isPressed = mouse.LeftButton == ButtonState.Pressed;
        var mousePos = mouse.Position;

        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

        if (_wasPlayerKilled && isPressed && !_wasMousePressedLastFrame)
        {
            if (_deathMessageRect.Contains(mousePos)) Exit();
        }

        if (_showingVictory && isPressed && !_wasMousePressedLastFrame)
        {
            if (_victoryRect.Contains(mousePos)) Exit();
        }


        if (!_orderCompleted && _weapons >= 2 && !_npcVisible)
        {
            _npcVisible = true;
            _currentNpcIndex = 2;
            _npcRequestText = "Zdravím tě, kováři! \nNeviděl jsi tu nedávno Bojovnici? Už dlouho se neozvala";
            _answer2Text = "Zdravím tě, válečníku! \nNedávno si u mě objednala zbraně, ale místo ní se vrátil \nnějaký Čaroděj, který mě teď chce okrást! A brzy se má vrátit";
            _dialogActive = true;
            _npcAnswered = false;
        }


        if (_finalQuestStarted && _weapons >= 3 && !_npcVisible && !_finalQuestCompleted)
        {
            _npcVisible = true;
            _currentNpcIndex = 1;
            _npcRequestText = "Kováři! Přišel jsem si pro své peníze!";
            _answer2Text = "Obávám se, že místo peněz pro tebe mám něco jiného!";
            _dialogActive = true;
            _npcAnswered = false;
        }

        if (isPressed && !_wasMousePressedLastFrame)
        {
            if (_btnToForge.Contains(mousePos))
                _currentScreen = GameScreen.Forge;
            else if (_btnToShop.Contains(mousePos))
                _currentScreen = GameScreen.Shop;
            else if (_btnToQuests.Contains(mousePos))
                _currentScreen = GameScreen.Quests;
        }

        if (_currentScreen == GameScreen.Forge && isPressed)
        {
            if (_craftWeaponButton.Contains(mousePos) && _iron >= 100 && _wood >= 50)
            {
                _ticTacToeGame.Reset();
                _currentScreen = GameScreen.TicTacToe;
            }
            if (_craftArrowButton.Contains(mousePos) && _wood >= 1)
            {
                _guessInput = "";
                _guessNumberGame.Start();
                _currentScreen = GameScreen.GuessNumber;
            }
            if (!_resourcesDelivered && _arrows >= 1)
            {
                _iron += 1000;
                _wood += 500;
                _resourcesDelivered = true;

                _npcVisible = true;
                _currentNpcIndex = 1;
                _npcRequestText = "Zdravím tě, kováři! \nPřinesl jsem suroviny od bojovnice, čekám na zaplacení";
                _answer2Text = "Zdravím tě, cizinče! \nAle já už za ty suroviny zaplatil. A kde je ona sama?";
                _dialogActive = true;
                _npcAnswered = false;
            }
        }
        else if (_currentScreen == GameScreen.Shop && isPressed && !_wasMousePressedLastFrame)
        {
            if (_dialogActive)
            {
                if (!_showingTwoAnswers && _answer2Rect.Contains(mousePos))
                {
                    if (_currentNpcIndex == 1 && _npcRequestText.Contains("jsem suroviny od bojovnice"))
                    {
                        _npcRequestText = "Nevím, kdo z vás se mě snaží podvést, \nale bez peněz odsud neodejdu!";
                        _farewellButtonRect = new Rectangle((GraphicsDevice.Viewport.Width - 400) / 2, GraphicsDevice.Viewport.Height / 2 - 40, 400, 80);
                        _showingTwoAnswers = true;
                    }
                    else if (_currentNpcIndex == 2 && _npcRequestText.Contains("Neviděl jsi tu nedávno"))
                    {
                        if (_answer2Text == "Zdravím tě, válečníku! \nNedávno si u mě objednala zbraně, ale místo ní se vrátil \nnějaký Čaroděj, který mě teď chce okrást! A brzy se má vrátit")
                        {
                            _npcRequestText = "Tak tedy počkejme na toho Čaroděje spolu";
                            _answer2Text = "To je skvělý nápad!";
                            _awaitingOrderConfirmation = true;
                        }
                    }
                    else if (_npcRequestText == "Kováři! Přišel jsem si pro své peníze!" && _answer2Text == "Obávám se, že místo peněz pro tebe mám něco jiného!")
                    {
                        _secondNpcAppeared = true;
                        _npcRequestText = "Ani hnout, Čaroději! Budeš se zodpovídat před zákonem!";
                        _answer2Text = "Je dobře, že všechno dobře dopadlo!";
                        _thirdNpcAppeared = true;
                    }

                    else if (_npcRequestText == "Ani hnout, Čaroději! Budeš se zodpovídat před zákonem!" && _answer2Text == "Je dobře, že všechno dobře dopadlo!")
                    {
                        _showingVictory = true;
                        _finalQuestCompleted = true;
                        _npcVisible = false;
                    }

                    else if (_npcRequestText == "Co mi můžeš nabídnout?")
                    {
                        _npcRequestText = "Ani tě nenapadne mě podvést, nebo toho budeš litovat!";
                        _answer2Text = "Dávám ti své slovo!";
                        _awaitingHonestyConfirmation = true;
                    }
                    else if (_awaitingHonestyConfirmation && _npcRequestText == "Ani tě nenapadne mě podvést, nebo toho budeš litovat!")
                    {
                        _npcVisible = false;
                        _npcAnswered = false;
                        _dialogActive = false;
                        _npcFinalText = "";
                        _awaitingHonestyConfirmation = false;

                        AddQuestOnce("Vyrobit zbraně", "Musíš vyrábět zbraně, abys splatil dluh Čaroději");
                    }
                    else
                    {
                        _npcRequestText = "Kvest prinyat. Vernus s dobychej!";
                        _npcFinalText = "Platba předem, jako vždy!";
                        _dialogActive = false;
                        _npcAnswered = true;

                        if (_blacksmith.PayGold(50))
                        {
                            _npc = new NPCCharacter("Bob");
                            _npc.CurrentTask = new QuestGatherIronAndWood();
                            _npc.CurrentTask.Execute(_npc);
                            _blacksmith.AddMaterial(new Material("Železo", 1000, 1));
                            _blacksmith.AddMaterial(new Material("Dřevo", 500, 1));
                            AddQuestOnce("Vyrobit šípy", "Musíš doplnit zásoby kovárny.");
                        }
                    }
                }
                else if (_showingTwoAnswers)
                {
                    if (_leftOptionRect.Contains(mousePos))
                    {
                        _wasPlayerKilled = true;
                    }
                    else if (_rightOptionRect.Contains(mousePos))
                    {
                        _npcRequestText = "Co mi můžeš nabídnout?";
                        _answer2Text = "Když už mám suroviny, vyrobím zbraně, prodám je a zaplatím ti!";
                        _showingTwoAnswers = false;
                    }
                }
            }
            else if (_npcAnswered && _farewellButtonRect.Contains(mousePos))
            {
                _npcVisible = false;
                _npcAnswered = false;
                _npcFinalText = "";
            }
        }
        else if (_currentScreen == GameScreen.GuessNumber && isPressed && !_wasMousePressedLastFrame)
        {
            for (int i = 0; i < _digitButtons.Count; i++)
            {
                if (_digitButtons[i].Contains(mousePos) && _guessInput.Length < 3)
                    _guessInput += (i == 9 ? "0" : (i + 1).ToString());
            }

            if (_okButton.Contains(mousePos) && int.TryParse(_guessInput, out int guess))
            {
                _guessNumberGame.Guess(guess);
                _guessInput = "";

                if (!_guessNumberGame.IsGameActive)
                {
                    if (_guessNumberGame.Attempts <= 7)
                    {
                        _arrows++;
                        _wood = Math.Max(0, _wood - 1);
                    }
                    else if (_guessNumberGame.Attempts >= 9)
                    {
                        _wood = Math.Max(0, _wood - 1);
                    }
                }
            }
            else if (_backButton.Contains(mousePos))
            {
                _currentScreen = GameScreen.Forge;
            }
            else if (_clearButton.Contains(mousePos))
            {
                if (_guessInput.Length > 0)
                    _guessInput = _guessInput[..^1];
            }
        }
        else if (_currentScreen == GameScreen.TicTacToe && isPressed && !_wasMousePressedLastFrame)
        {
            if (!_ticTacToeGame.GameOver)
            {
                for (int i = 0; i < _ticTacToeButtons.Count; i++)
                {
                    if (_ticTacToeButtons[i].Contains(mousePos))
                    {
                        int x = i % 3;
                        int y = i / 3;
                        _ticTacToeGame.MakeMove(x, y);
                        break;
                    }
                }
            }

            if (_ticTacToeBackButton.Contains(mousePos))
            {
                _currentScreen = GameScreen.Forge;
                if (_ticTacToeGame.ResultMessage.Contains("You win"))
                {
                    _weapons++;
                    _iron -= 100;
                    _wood -= 50;
                }
            }
        }

        _wasMousePressedLastFrame = isPressed;

        foreach (var quest in _quests)
        {
            if (!quest.IsCompleted && quest.Title == "Сделать десять стрел" && _arrows >= 1)
            {
                quest.IsCompleted = true;
            }
            else if (!quest.IsCompleted && quest.Title == "Vyrobit další zbraně" && _weapons >= 2)
            {
                quest.IsCompleted = true;
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();

        if (_currentScreen == GameScreen.Forge)
        {
            _spriteBatch.Draw(_forgeBackground, Vector2.Zero, Color.White);
            string resourceText = $"Zlato: {_blacksmith.Gold}\nDřevo: {_wood}\nŽelezo: {_iron}\nŠípy: {_arrows}\nZbraně: {_weapons}";
            _spriteBatch.DrawString(_defaultFont, resourceText, new Vector2(600, 10), Color.White);

            _spriteBatch.Draw(_buttonTexture, _craftWeaponButton, Color.DarkSlateGray);
            _spriteBatch.DrawString(_defaultFont, "Vyrobit zbraň", new Vector2(_craftWeaponButton.X + 10, _craftWeaponButton.Y + 10), Color.White);
            _spriteBatch.DrawString(_defaultFont, "(100 železa, 50 dřeva)", new Vector2(_craftWeaponButton.X + 10, _craftWeaponButton.Y + 30), Color.LightGray);

            _spriteBatch.Draw(_buttonTexture, _craftArrowButton, Color.DarkSlateGray);
            _spriteBatch.DrawString(_defaultFont, "Vyrobit šíp", new Vector2(_craftArrowButton.X + 10, _craftArrowButton.Y + 10), Color.White);
            _spriteBatch.DrawString(_defaultFont, "(1 dřevo)", new Vector2(_craftArrowButton.X + 10, _craftArrowButton.Y + 30), Color.LightGray);
        }
        else if (_currentScreen == GameScreen.Shop)
        {
            _spriteBatch.Draw(_shopBackground, Vector2.Zero, Color.White);
            string goldText = $"Zlato: {_blacksmith.Gold}";
            Vector2 goldSize = _defaultFont.MeasureString(goldText);
            _spriteBatch.DrawString(_defaultFont, goldText, new Vector2(GraphicsDevice.Viewport.Width - goldSize.X - 20, 10), Color.Gold);

            if (_npcVisible)
            {

                _spriteBatch.Draw(_npcTextures[_currentNpcIndex], new Vector2(100, 100), Color.White);

  
                if (_thirdNpcAppeared)
                {
                    _spriteBatch.Draw(_npcTextures[2], new Vector2(300, 100), Color.White);
                }

                if (_dialogActive)
                {
                    _spriteBatch.Draw(_dialogBoxTexture, _dialogBoxRect, Color.Black * 0.8f);
                    _spriteBatch.DrawString(_defaultFont, _npcRequestText, new Vector2(_dialogBoxRect.X + 10, _dialogBoxRect.Y + 10), Color.White);

                    if (!_showingTwoAnswers)
                    {
                        _spriteBatch.Draw(_buttonTexture, _answer2Rect, Color.DarkSlateGray);
                        _spriteBatch.DrawString(_defaultFont, _answer2Text, new Vector2(_answer2Rect.X + 10, _answer2Rect.Y + 10), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(_buttonTexture, _leftOptionRect, Color.DarkSlateGray);
                        _spriteBatch.DrawString(_defaultFont, "Dvakrát platit nebudu!", new Vector2(_leftOptionRect.X + 10, _leftOptionRect.Y + 10), Color.White);

                        _spriteBatch.Draw(_buttonTexture, _rightOptionRect, Color.DarkSlateGray);
                        _spriteBatch.DrawString(_defaultFont, "Můžeme se domluvit!", new Vector2(_rightOptionRect.X + 10, _rightOptionRect.Y + 10), Color.White);
                    }
                }
                else if (_awaitingOrderConfirmation && _answer2Text == "To je skvělý nápad!")
                {
                    _npcVisible = false;
                    _dialogActive = false;
                    _npcAnswered = false;
                    _awaitingOrderConfirmation = false;
                    _weapons -= 2;
                    _orderCompleted = true;

                    AddQuestOnce("Vyrobit další zbraně", "Musíš vyrábět zbraně, abys splatil dluh Čaroději");
                    _finalQuestStarted = true;
                }
                else if (_npcAnswered)
                {
                    _spriteBatch.Draw(_dialogBoxTexture, _dialogBoxRect, Color.Black * 0.8f);
                    _spriteBatch.DrawString(_defaultFont, _npcFinalText, new Vector2(_dialogBoxRect.X + 10, _dialogBoxRect.Y + 10), Color.White);
                    _spriteBatch.Draw(_buttonTexture, _farewellButtonRect, Color.DarkSlateGray);
                    Vector2 farewellSize = _defaultFont.MeasureString(_farewellButtonText);
                    Vector2 farewellPos = new Vector2(_farewellButtonRect.X + (_farewellButtonRect.Width - farewellSize.X) / 2,
                                                    _farewellButtonRect.Y + (_farewellButtonRect.Height - farewellSize.Y) / 2);
                    _spriteBatch.DrawString(_defaultFont, _farewellButtonText, farewellPos, Color.White);
                }
            }
        }
        else if (_currentScreen == GameScreen.GuessNumber)
        {
            _spriteBatch.DrawString(_defaultFont, _guessNumberGame.StatusMessage, new Vector2(100, 100), Color.White);
            _spriteBatch.DrawString(_defaultFont, $"Vas tip: {_guessInput}", new Vector2(100, 140), Color.LightBlue);

            for (int i = 0; i < _digitButtons.Count; i++)
            {
                _spriteBatch.Draw(_buttonTexture, _digitButtons[i], Color.DarkSlateGray);
                string text = i == 9 ? "0" : (i + 1).ToString();
                Vector2 size = _defaultFont.MeasureString(text);
                Vector2 pos = new Vector2(_digitButtons[i].X + (_digitButtons[i].Width - size.X) / 2,
                                        _digitButtons[i].Y + (_digitButtons[i].Height - size.Y) / 2);
                _spriteBatch.DrawString(_defaultFont, text, pos, Color.White);
            }

            _spriteBatch.Draw(_buttonTexture, _okButton, Color.DarkOliveGreen);
            _spriteBatch.DrawString(_defaultFont, "Enter", new Vector2(_okButton.X + 5, _okButton.Y + 10), Color.White);

            _spriteBatch.Draw(_buttonTexture, _backButton, Color.Maroon);
            _spriteBatch.DrawString(_defaultFont, "Zpět", new Vector2(_backButton.X + 10, _backButton.Y + 10), Color.White);

            _spriteBatch.Draw(_buttonTexture, _clearButton, Color.DarkBlue);
            _spriteBatch.DrawString(_defaultFont, "<-", new Vector2(_clearButton.X + 20, _clearButton.Y + 10), Color.White);
        }
        else if (_currentScreen == GameScreen.TicTacToe)
        {
            _spriteBatch.DrawString(_defaultFont, "Krestiki-Noliki", new Vector2(300, 50), Color.White);
            _spriteBatch.DrawString(_defaultFont, _ticTacToeGame.ResultMessage, new Vector2(300, 100), Color.Yellow);


            for (int i = 0; i < _ticTacToeButtons.Count; i++)
            {
                _spriteBatch.Draw(_buttonTexture, _ticTacToeButtons[i], Color.DarkSlateGray);

                int x = i % 3;
                int y = i / 3;
                string symbol = "";
                switch (_ticTacToeGame.Board[x, y])
                {
                    case TicTacToeGame.Cell.X: symbol = "X"; break;
                    case TicTacToeGame.Cell.O: symbol = "O"; break;
                }

                if (!string.IsNullOrEmpty(symbol))
                {
                    Vector2 size = _defaultFont.MeasureString(symbol);
                    Vector2 pos = new Vector2(
                        _ticTacToeButtons[i].X + (_ticTacToeButtons[i].Width - size.X) / 2,
                        _ticTacToeButtons[i].Y + (_ticTacToeButtons[i].Height - size.Y) / 2);
                    _spriteBatch.DrawString(_defaultFont, symbol, pos, Color.White);
                }
            }

            _spriteBatch.Draw(_buttonTexture, _ticTacToeBackButton, Color.Maroon);
            _spriteBatch.DrawString(_defaultFont, "Zpět", new Vector2(_ticTacToeBackButton.X + 10, _ticTacToeBackButton.Y + 10), Color.White);
        }
        else if (_currentScreen == GameScreen.Quests)
        {
            _spriteBatch.DrawString(_defaultFont, "Aktivní úkoly:", new Vector2(100, 50), Color.White);

            int y = 90;
            foreach (var quest in _quests)
            {
                string status = quest.IsCompleted ? "[X]" : "[ ]";
                _spriteBatch.DrawString(_defaultFont, $"{status} {quest.Title}", new Vector2(100, y), Color.LightGoldenrodYellow);
                y += 30;
                _spriteBatch.DrawString(_defaultFont, quest.Description, new Vector2(120, y), Color.Gray);
                y += 50;
            }
        }

        if (_wasPlayerKilled)
        {
            string deathText = "PROHRA";
            Vector2 size = _defaultFont.MeasureString(deathText);
            Vector2 pos = new Vector2((GraphicsDevice.Viewport.Width - size.X) / 2,
                                    (GraphicsDevice.Viewport.Height - size.Y) / 2);
            _spriteBatch.DrawString(_defaultFont, deathText, pos, Color.Red);
        }

        if (_showingVictory)
        {
            _spriteBatch.Draw(_buttonTexture, _victoryRect, Color.Gold);
            Vector2 size = _defaultFont.MeasureString(_victoryText);
            Vector2 pos = new Vector2(_victoryRect.X + (_victoryRect.Width - size.X) / 2,
                                  _victoryRect.Y + (_victoryRect.Height - size.Y) / 2);
            _spriteBatch.DrawString(_defaultFont, _victoryText, pos, Color.Black);
        }

        DrawNavButton(_btnToForge, "Kovárna");
        DrawNavButton(_btnToShop, "Obchod");
        DrawNavButton(_btnToQuests, "Úkoly");

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void DrawNavButton(Rectangle rect, string text)
    {
        _spriteBatch.Draw(_buttonTexture, rect, Color.Gray);
        Vector2 size = _defaultFont.MeasureString(text);
        Vector2 pos = new Vector2(rect.X + (rect.Width - size.X) / 2, rect.Y + (rect.Height - size.Y) / 2);
        _spriteBatch.DrawString(_defaultFont, text, pos, Color.White);
    }

    private void AddQuestOnce(string title, string description)
    {
        if (!_quests.Any(q => q.Title == title))
        {
            _quests.Add(new Quest(title, description));
        }
    }
}