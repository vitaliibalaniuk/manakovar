using System;

namespace ManagementKovare.Game.Minigames
{
    public class GuessNumberGame
    {
        private Random _random = new Random();
        private int _numberToGuess;
        private int _attempts;
        private bool _isGameActive;
        private string _statusMessage;

        public bool IsGameActive => _isGameActive;
        public string StatusMessage => _statusMessage;

        public void Start()
        {
            _numberToGuess = _random.Next(0, 101);
            _attempts = 0;
            _statusMessage = "Uhadnete cislo mezi 0 a 100!";
            _isGameActive = true;
        }

        public void Guess(int guess)
        {
            if (!_isGameActive) return;

            _attempts++;

            if (guess < _numberToGuess)
                _statusMessage = "Cislo je vetsi.";
            else if (guess > _numberToGuess)
                _statusMessage = "Cislo je mensi.";
            else
            {
                if (_attempts <= 7)
                    _statusMessage = $"Vyhra za {_attempts} pokusu! Ziskavate sip.";
                else if (_attempts <= 9)
                    _statusMessage = $"Uhodli jste za {_attempts} pokusů. Bez odměny.";
                else
                    _statusMessage = $"Uhodli jste za {_attempts} pokusu. Skoda, je pozde.";

                _isGameActive = false;
            }

            if (_attempts >= 10 && guess != _numberToGuess)
            {
                _statusMessage = $"Prohra! Cislo bylo: {_numberToGuess}. Ztracite drevo.";
                _isGameActive = false;
            }
        }

        public int Attempts => _attempts;
        public int TargetNumber => _numberToGuess;
    }
}
