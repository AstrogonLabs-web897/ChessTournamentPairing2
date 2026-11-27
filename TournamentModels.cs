using System;
using System.Collections.Generic;

namespace ChessTournamentPairing2
{       // Класс участника турнира 
        public class Player
        {
            public int Id { get; set; }
            public string Name { get; set; } = "Без имени";
            public double Rating { get; set; }
            public double Points { get; set; } = 0.0; // Текущие очки турнира
            public List<int> PlayedAgainstIds { get; set; } = new List<int>(); // История соперников
            public int ColorBalance { get; set; } = 0; // >0 если чаще играл белыми, <0 если черными
            public bool ReceivedBye { get; set; } = false; // Получал ли уже технический выходной
            public bool IsWhite { get; set; } = false;
            public bool IsBlack { get; set; } = false;
        }

        // Класс шахматной пары 
        public class Matchup
        {
            public Player White { get; set; } = new Player();
            public Player Black { get; set; } = new Player();
            public bool IsByeMatch { get; set; } = false;
        }
}
